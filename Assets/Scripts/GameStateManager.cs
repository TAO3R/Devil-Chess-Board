using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEditor.Tilemaps;
using UnityEngine;
using UnityEngine.UI;

public class GameStateManager : MonoBehaviour
{
    #region Properties

    // The property is not serializable, cannot be seen from the inspector
    private IGameState currentState;
    public IGameState CurrentState
    {
        get { return this.currentState; }
        set { Debug.LogError("Can only change game state through SetState()."); return; }
    }

    // 单例
    public static GameStateManager _instance;



    [Header("骰子相关")]

    [SerializeField] private GameObject programmingAreaUI;  // 编程区UI
    public GameObject ProgrammingAreaUI
    {
        get { return this.programmingAreaUI; }
        set { this.programmingAreaUI = value; }
    }

    [SerializeField] private GameObject diceEditingAreaUI;  // 编辑区UI
    public GameObject DiceEditingAreaUI
    {
        get { return this.diceEditingAreaUI; }
        set { this.diceEditingAreaUI = value; }
    }

    [SerializeField] private GameObject angelAvatarUI, demonAvatarUI;   // 天使形象UI & 恶魔形象UI
    public GameObject AngelAvatarUI
    {
        get { return this.angelAvatarUI; }
        set { this.angelAvatarUI = value; }
    }
    public GameObject DemonAvatarUI
    {
        get { return this.demonAvatarUI; }
        set { this.demonAvatarUI = value; }
    }

    [SerializeField] private GameObject confirmDiceEditBtn; // 确认骰面编辑按钮
    public GameObject ConfirmDiceEditBtn
    {
        get { return this.confirmDiceEditBtn; }
        set { this.confirmDiceEditBtn = value; }
    }

    [SerializeField] private Transform diceManager; // 天使骰子和恶魔骰子的共同父物体
    public Transform DiceManager
    {
        get { return this.diceManager; }
        set { this.diceManager = value; }
    }

    [SerializeField] private GameObject diceF, diceS;   // 四面骰和六面骰的Prefab，在inspector中assign
    public GameObject FourSidedDice
    {
        get { return this.diceF; }
        set { Debug.LogError("Cannot modify four sided dice prefab through code!"); return; }
    }
    public GameObject SixSidedDice
    {
        get { return this.diceS; }
        set { Debug.LogError("Cannot modify six sided dice prefab through code!"); return; }
    }

    [SerializeField] private Material angelDiceMat, demonDiceMat;   // 天使骰子和恶魔骰子的材质，在inspector中assign
    public Material AngelDiceMat
    {
        get { return this.angelDiceMat; }
        set { Debug.LogError("Cannot modify material of angel dice through code!"); return; }
    }
    public Material DemonDiceMat
    {
        get { return this.demonDiceMat; }
        set { Debug.LogError("Cannot modify material of demon dice through code!"); return; }
    }

    [SerializeField] private Sprite[] moveTypeSprites;  // 用于骰面贴图
    public Sprite[] MoveTypeSprites
    {
        get { return this.moveTypeSprites; }
        set { Debug.LogError("Cannot modify move type sprites through code!"); return; }
    }

    [SerializeField] private Vector3 angelDiceSpawnPos, demonDiceSpawnPos;  // 天使、恶魔骰子出生位置
    public Vector3 AngelDiceSpawnPos
    {
        get { return this.angelDiceSpawnPos; }
        set { Debug.LogError("Cannot modify angel dice spawn position through scripts!"); return; }
    }
    public Vector3 DemonDiceSpawnPos
    {
        get { return this.demonDiceSpawnPos; }
        set { Debug.LogError("Cannot modify demon dice spawn position through scripts!"); return; }
    }




    [Header("移动相关")]

    [SerializeField] private Transform grids;   // 每行棋盘格的parent
    public Transform Grids
    {
        get { return this.grids; }
        set { this.grids = value; }
    }

    [SerializeField] private Transform people;  // 棋盘内所有小人的parent
    public Transform People
    {
        get { return this.people; }
        set { this.people = value; }
    }

    // 以下为棋盘内特殊地块的位置信息
    [SerializeField] private Obstacle[] obstacles;
    [SerializeField] private Portal[] portals;
    [SerializeField] private AngelDestination[] angelDestinations;
    [SerializeField] private DemonDestination[] demonDestinations;
    public DemonDestination[] DemonDestinations
    {
        get { return this.demonDestinations; }
        set { Debug.LogError("Cannot modify demon destinations from scripts."); return; }
    }



    [Header("对局相关")]

    [SerializeField] private int peopleOnBoard;
    public int PeopleOnBoard    // 棋盘内剩余人数
    {
        get { return this.peopleOnBoard; }
        set { this.peopleOnBoard = value; }
    }
    [SerializeField] private int angelScore, demonScore;    // 天使、恶魔得分
    public int AngelScore
    {
        get { return this.angelScore; }
        set { this.angelScore = value; }
    }
    public int DemonScore
    {
        get { return this.demonScore; }
        set { this.demonScore = value; }
    }



    [Header("测时用")]

    public GameObject textPref;
    public Transform textParent;

    #endregion

    #region MonoBehavior Lifecycle

    private void Awake()
    {
        // 创建单例
        _instance = this;
    }

    // Start is called before the first frame update
    void Start()
    {
        // 初始化得分信息
        peopleOnBoard = people.childCount;
        angelScore = 0;
        demonScore = 0;

        // 初始化棋盘
        BoardInitialization();

        // 使用bfs存入棋盘格到各个恶魔终点的位置
        DemonDestinationBFS(demonDestinations);

        // 显示距离，测试用
        // DisplayDistanceStored();

        // 加载技能区

        // 进入第一个回合的“回合开始”阶段
        SetState(new StartTurnState());

        // 隐藏编程区以及编辑区
        programmingAreaUI.SetActive(false);
        diceEditingAreaUI.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        currentState?.Execute();
    }

    #endregion
    
    public void SetState(IGameState _newState)  // 在回合脚本（的Execute()中）满足回合转换条件时（或按钮中）被调用
    {
        this.currentState?.Exit();
        
        this.currentState = _newState;

        this.currentState.Enter();
    }

    private void BoardInitialization()  // 初始化棋盘各个格点的属性
    {
        // 初始化障碍
        foreach (Obstacle ob in obstacles)
        {
            grids.GetChild(ob.Row).GetChild(ob.Col).GetComponent<Grid>().IsObstacle = true;
        }

        // 初始化传送门
        foreach (Portal pt in portals)
        {   // 双向
            grids.GetChild(pt.Row).GetChild(pt.Col).GetComponent<Grid>().PortalTerminal = grids.GetChild(pt.TerminalRow).GetChild(pt.TerminalCol);
            grids.GetChild(pt.TerminalRow).GetChild(pt.TerminalCol).GetComponent<Grid>().PortalTerminal = grids.GetChild(pt.Row).GetChild(pt.Col);
        }

        // 初始化天使终点
        foreach (AngelDestination ad in angelDestinations)
        {
            grids.GetChild(ad.Row).GetChild(ad.Col).GetComponent<Grid>().IsAngelDestination = true;
        }

        // 初始化恶魔终点
        foreach (DemonDestination dd in demonDestinations)
        {
            grids.GetChild(dd.Row).GetChild(dd.Col).GetComponent<Grid>().IsDemonDestination = true;
        }
    }

    private void DemonDestinationBFS(DemonDestination[] _demonDests)
    {
        foreach (DemonDestination des in demonDestinations)
        {
            // 取得恶魔终点所在格点
            Transform destination = grids.GetChild(des.Row).GetChild(des.Col);
            int step = 0;   // 记录到恶魔终点的步数

            // 不遍历自身，到自身的距离为0
            destination.GetComponent<Grid>().Visited = true;
            destination.GetComponent<Grid>().StepsToDemonDestinations.Add(step);

            Queue<Transform> queue = new Queue<Transform>();
            queue.Enqueue(destination);
            
            Grid gridScript = null;
            while (queue.Count > 0)
            {
                step++;
                Debug.Log("step incremented by 1");
                int queueLength = queue.Count;  // Need to be a fixed value since the length changes dynamically during the for loop
                for (int i = 0; i < queueLength; i++)
                {
                    foreach (Transform grid in GetNeighbors(queue.Dequeue()))
                    {
                        gridScript = grid.GetComponent<Grid>();
                        gridScript.Visited = true;   // 格点已被访问
                        if (gridScript.IsObstacle || gridScript.IsAngelDestination)
                        {
                            gridScript.StepsToDemonDestinations.Add(-1); // 障碍，无法到达终点 || 不会控制小人走向天使终点
                        }
                        else
                        {
                            gridScript.StepsToDemonDestinations.Add(step);   // 加入到当前恶魔终点的距离
                            
                        }

                        queue.Enqueue(grid);
                        Debug.Log("queue had " + grid.name + " enqueued.");
                    }
                }
            }

            ClearVisitedFlag();
        }
    }

    private List<Transform> GetNeighbors(Transform _startGrid)  // 取得符合条件的相邻的格点
    {
        Debug.Log("Getting the neighbors of " + _startGrid.name + ".");
        int _currentRow = _startGrid.parent.GetSiblingIndex(),
            _currentCol = _startGrid.GetSiblingIndex();
        Transform temp = null;
        List<Transform> neighbors = new List<Transform>();
        // Up
        if (_currentRow > 0)
        {
            temp = grids.GetChild(_currentRow - 1).GetChild(_currentCol);
            if (!temp.GetComponent<Grid>().Visited)
            {
                neighbors.Add(temp);
            }
        }
        // Down
        if (_currentRow < grids.childCount - 1)
        {
            temp = grids.GetChild(_currentRow + 1).GetChild(_currentCol);
            if (!temp.GetComponent<Grid>().Visited)
            {
                neighbors.Add(temp);
            }
        }
        // Left
        if (_currentCol > 0)
        {
            temp = grids.GetChild(_currentRow).GetChild(_currentCol - 1);
            if (!temp.GetComponent<Grid>().Visited)
            {
                neighbors.Add(temp);
            }
        }
        // Right
        if (_currentCol < grids.GetChild(0).childCount - 1)
        {
            temp = grids.GetChild(_currentRow).GetChild(_currentCol + 1);
            if (!temp.GetComponent<Grid>().Visited)
            {
                neighbors.Add(temp);
            }
        }

        return neighbors;
    }

    private void ClearVisitedFlag() // 将所有格点的visited重置为false
    {
        for (int i = 0; i < grids.childCount; i++)
        {
            for (int j = 0; j < grids.GetChild(i).childCount; j++)
            {
                grids.GetChild(i).GetChild(j).GetComponent<Grid>().Visited = false;
            }
        }
    }

    private void DisplayDistanceStored()
    {
        for (int i = 0; i < grids.childCount; i++)
        {
            for (int j = 0; j < grids.GetChild(i).childCount; j++)
            {
                /*if (grids.GetChild(i).GetChild(j).GetComponent<Grid>().IsObstacle || grids.GetChild(i).GetChild(j).GetComponent<Grid>().IsAngelDestination)
                { continue; }*/

                GameObject text = Instantiate(textPref, textParent);
                float x = (grids.GetChild(i).GetChild(j).position.x) / (10 * 1920 / 1080) * 1920,
                      y = (grids.GetChild(i).GetChild(j).position.y) / 10 * 1080;
                text.GetComponent<RectTransform>().anchoredPosition = new Vector3(x, y, 0);
                text.name = "x:" + x + ", y:" + y;
                text.GetComponent<Text>().text = grids.GetChild(i).GetChild(j).GetComponent<Grid>().StepsToDemonDestinations[0].ToString();
            }
        }
    }

    public void ConfirmDiceEdit()   // 骰面编辑阶段，挂载在确认骰面编辑的按钮上
    {
        if (currentState is EditDiceState)
        {
            EditDiceState temp = (EditDiceState)currentState;
            temp?.ConfirmDiceEdit();
        }
    }
}
