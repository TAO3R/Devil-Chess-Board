using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;

public class EditDiceState : IGameState
{
    public void Enter()
    {
        Debug.Log("进入“骰面编辑”阶段");

        // 展开编程区、编辑区、以及确认按钮
        GameStateManager._instance.ProgrammingAreaUI.SetActive(true);
        GameStateManager._instance.DiceEditingAreaUI.SetActive(true);
        GameStateManager._instance.ConfirmDiceEditBtn.SetActive(true);
        //三技能无法选中
        SkillManager._instance.EditDiceStatePeriod();

        // 展示恶魔行为
        DemonBehave();
    }

    public void Execute()
    {
        // throw new System.NotImplementedException();
    }

    public void Exit()
    {
        Debug.Log("退出“骰面编辑”阶段");

        // 隐藏编程区、编辑区、以及确认按钮
        GameStateManager._instance.ProgrammingAreaUI.SetActive(false);
        GameStateManager._instance.DiceEditingAreaUI.SetActive(false);
        GameStateManager._instance.ConfirmDiceEditBtn.SetActive(false);
    }

    public void NextState()
    {
        GameStateManager._instance.SetState(new ThrowDiceState());
    }

    private void DemonBehave()
    {
        FillDemonDice();
        SelectDemonSkill();
        DisplayDemonAction();
        DisplayDemonTalk();
    }
    private void FillDemonDice()    // 根据所有人物到最近恶魔终点的距离和最短 来 填充恶魔骰面
    {
        // 取得每个移动指令后所有人到距离最近的恶魔终点的距离的和 -> 比较&排序
        // 创建长度为5的int[][]来储存每个有效移动指令后所有小人到最近恶魔终点的距离和，初始距离为0
        int[][] stepSumAfterMove = { 
            new int[] { (int)(moves)0, 0 }, 
            new int[] { (int)(moves)1, 0 }, 
            new int[] { (int)(moves)2, 0 }, 
            new int[] { (int)(moves)3, 0 }, 
            new int[] { (int)(moves)4, 0 } 
        };

        // 五种移动类型
        for (int i = 0; i < 5; i++)
        {
            // 每个小人做出对应移动后搜寻最近的恶魔终点并计入int[]
            for (int j = 0; j < GameStateManager._instance.People.childCount; j++)
            {
                // 移动
                Transform gridAferMove = GetGridAfterMove(GameStateManager._instance.People.GetChild(j).GetComponent<Person>().CurrentGrid, (moves)i);

                // 搜寻到最近终点的距离
                int minDistance = 999;

                foreach (int step in gridAferMove.GetComponent<Grid>().StepsToDemonDestinations)
                {
                    minDistance = step < minDistance ? step : minDistance;
                }

                // 记录距离
                stepSumAfterMove[i][1] += minDistance;
            }
        }
        Debug.Log("Up:" + stepSumAfterMove[0][1].ToString() + " Down:" + stepSumAfterMove[1][1].ToString() + " Left:" + stepSumAfterMove[2][1].ToString() + " Right:" + stepSumAfterMove[3][1].ToString() + " Idle:" + stepSumAfterMove[4][1].ToString());

        // 比较int[][]内的距离和，排出5个移动的优先级，并存入二维列表，列表同一行为相同优先级
        int[][] priorityMoveByStep = stepSumAfterMove.OrderBy(row => row[1]).ToArray();

        List<List<moves>> priorityMoveType = GetMoveFromStep(priorityMoveByStep);

        FillAccordingToPMove(priorityMoveType);
    }

    private Transform GetGridAfterMove(Transform _trans, moves _mv)  // 根据当前 人物所在格点的_trans 和 提出的移动操作_mv 得出移动后的格点的Transform
    {
        int _currentRow = _trans.parent.GetSiblingIndex(), 
            _currentCol = _trans.GetSiblingIndex();

        switch (_mv)
        {
            case moves.up:
                if (_currentRow == 0) { return _trans; }    // 已经位于棋盘最上行，不能再往上移动

                Transform tempUp = GameStateManager._instance.Grids.GetChild(_currentRow - 1).GetChild(_currentCol);
                if (tempUp.GetComponent<Grid>().IsObstacle) { return _trans; }  // 遇到障碍，返回当前所在格点
                if (tempUp.GetComponent<Grid>().HasPerson) { return _trans; }   // 目标格点已经有人，返回当前所在格点
                if (tempUp.GetComponent<Grid>().PortalTerminal != null) { return tempUp.GetComponent<Grid>().PortalTerminal; }  // 遇到传送门，返回传送门另一端的格点
                return tempUp;

            case moves.down:
                if (_currentRow == GameStateManager._instance.Grids.childCount - 1) { return _trans; }  // 已经位于棋盘最下行，不能再往下移动

                Transform tempDown = GameStateManager._instance.Grids.GetChild(_currentRow + 1).GetChild(_currentCol);
                if (tempDown.GetComponent<Grid>().IsObstacle) { return _trans; }  // 遇到障碍，返回当前所在格点
                if (tempDown.GetComponent<Grid>().HasPerson) { return _trans; }   // 目标格点已经有人，返回当前所在格点
                if (tempDown.GetComponent<Grid>().PortalTerminal != null) { return tempDown.GetComponent<Grid>().PortalTerminal; }  // 遇到传送门，返回传送门另一端的格点
                return tempDown;

            case moves.left:
                if (_currentCol == 0) { return _trans; }    // 已经位于棋盘最左列，不能再往左移动；返回当前所在格点

                Transform tempLeft = GameStateManager._instance.Grids.GetChild(_currentRow).GetChild(_currentCol - 1);
                if (tempLeft.GetComponent<Grid>().IsObstacle) { return _trans; }  // 遇到障碍，返回当前所在格点
                if (tempLeft.GetComponent<Grid>().HasPerson) { return _trans; }   // 目标格点已经有人，返回当前所在格点
                if (tempLeft.GetComponent<Grid>().PortalTerminal != null) { return tempLeft.GetComponent<Grid>().PortalTerminal; }  // 遇到传送门，返回传送门另一端的格点
                return tempLeft;

            case moves.right:
                if (_currentCol == GameStateManager._instance.Grids.GetChild(_currentRow).childCount - 1) { return _trans; }    // 已经位于棋盘最右列，不能再往右移动

                Transform tempRight = GameStateManager._instance.Grids.GetChild(_currentRow).GetChild(_currentCol + 1);
                if (tempRight.GetComponent<Grid>().IsObstacle) { return _trans; }  // 遇到障碍，返回当前所在格点
                if (tempRight.GetComponent<Grid>().HasPerson) { return _trans; }   // 目标格点已经有人，返回当前所在格点
                if (tempRight.GetComponent<Grid>().PortalTerminal != null) { return tempRight.GetComponent<Grid>().PortalTerminal; }  // 遇到传送门，返回传送门另一端的格点
                return tempRight;

            case moves.idle:
                return _trans;
        }

        return null;
    }

    private List<List<moves>> GetMoveFromStep(int[][] _2dPArr) // 通过 根据移动后steps needed从小到大sort后的二维矩阵 得出移动操作的二维列表
    {
        List<List<moves>> pMoveList = new List<List<moves>>();

        pMoveList.Add(new List<moves>());
        pMoveList[0].Add((moves)_2dPArr[0][0]);
        for (int i = 1; i < 5; i++)
        {
            if (_2dPArr[i][1] > _2dPArr[i - 1][1])
            {   // 不同优先级
                pMoveList.Add(new List<moves>());
                pMoveList[pMoveList.Count - 1].Add((moves)_2dPArr[i][0]);
            }
            else
            {   // 相同优先级
                pMoveList[pMoveList.Count - 1].Add((moves)_2dPArr[i][0]);
            }
        }

        return pMoveList;
    }

    private void FillAccordingToPMove(List<List<moves>> _priority2DList) // 根据二维移动操作List填充恶魔
    {
        Dice demonDice = GameStateManager._instance.DiceManager.GetChild(1).GetComponent<Dice>();
        int[] movesRemain = Enumerable.Repeat(3, 5).ToArray();

        if (_priority2DList[0].Count == 1)
        {   // 有唯一最高优先级的移动操作
            demonDice.Faces[0] = _priority2DList[0][0];
            demonDice.Faces[1] = _priority2DList[0][0];
            demonDice.Faces[2] = _priority2DList[0][0];

            movesRemain[(int)_priority2DList[0][0]] -= 3;  // 更新剩余技能数

            if (_priority2DList[1].Count == 1)
            {   // 有唯一第二高优先级的移动操作
                demonDice.Faces[3] = _priority2DList[1][0];
                demonDice.Faces[4] = _priority2DList[1][0];
                demonDice.Faces[5] = _priority2DList[1][0];

                movesRemain[(int)_priority2DList[1][0]] -= 3;  // 更新剩余技能数
            }
            else
            {   // 第二优先级操作不唯一
                
                for (int i = 3; i <= 5; i++)
                {
                    int moveTypeIndex = UnityEngine.Random.Range(0, _priority2DList[1].Count);

                    if (movesRemain[(int)_priority2DList[1][moveTypeIndex]] > 0)
                    {
                        demonDice.Faces[i] = _priority2DList[1][moveTypeIndex];
                        movesRemain[(int)_priority2DList[1][moveTypeIndex]]--;
                    }
                    else
                    {
                        i--;
                    }
                }
            }
        }
        else if (_priority2DList[0].Count == 2)
        {
            demonDice.Faces[0] = _priority2DList[0][0];
            demonDice.Faces[1] = _priority2DList[0][0];
            demonDice.Faces[2] = _priority2DList[0][0];
            demonDice.Faces[3] = _priority2DList[0][1];
            demonDice.Faces[4] = _priority2DList[0][1];
            demonDice.Faces[5] = _priority2DList[0][1];
        }
        else
        {
            for (int i = 0; i <= 5; i++)
            {
                int moveTypeIndex = UnityEngine.Random.Range(0, _priority2DList[0].Count);

                if (movesRemain[(int)_priority2DList[0][moveTypeIndex]] > 0)
                {
                    demonDice.Faces[i] = _priority2DList[0][moveTypeIndex];
                    movesRemain[(int)_priority2DList[0][moveTypeIndex]]--;
                }
                else
                {
                    i--;
                }
            }
        }
    }

    private void SelectDemonSkill() // 如果有技能不处于cd -> 按照技能排序选择释放，同时展示恶魔本回合的行动，展示对话
    {
        Debug.Log("AI select demon skill");
        SkillManager._instance.AISelectDemonSkill();
    }
    
    private void DisplayDemonAction()   // 根据恶魔是否使用技能 来 展示恶魔本回合的行动
    {
        throw new NotImplementedException();
    }

    private void DisplayDemonTalk() // 根据恶魔本回合采取的行动（在对应的对话池内随机）选择素材/更改text并展示
    {
        throw new NotImplementedException();
    }

    public void ConfirmDiceEdit()
    {
        // 传入骰面信息
        StoreAngelDiceFace();

        if (GameStateManager._instance.DiceManager.GetChild(0).GetComponent<Dice>().IsValidDice())
        {
            // Next State
            // Debug.LogError("Transfer from edit dice state to throw dice state has not been implemented.");
            NextState();

        }
        else
        {
            Debug.LogError("天使骰面组成不符合规则！");
        }
    }

    private void StoreAngelDiceFace()
    {
        Dice angelDice = GameStateManager._instance.DiceManager.GetChild(0).GetComponent<Dice>();

        for (int i = 0; i < angelDice.Faces.Length; i++)
        {
            angelDice.Faces[i] = GameStateManager._instance.DiceEditingAreaUI.transform.GetChild(1).GetChild(i).GetComponent<DiceFaceGrid>().MoveType;
        }
    }
}
