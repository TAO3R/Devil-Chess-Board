using System.Collections;
using System.Collections.Generic;
using TMPro.EditorUtilities;
using Unity.VisualScripting;
using UnityEditor.EditorTools;
using UnityEditor.SceneTemplate;
using UnityEngine;

public class Person : MonoBehaviour
{
    [SerializeField] private int spawnRow, spawnCol;    // 最初的位置：行和列
    public int SpawnRow
    {
        get { return this.spawnRow; }
        set { Debug.LogError("Can only modify the spawn row of a person via the inspector."); return; }
    }
    public int SpawnCol
    {
        get { return this.spawnCol; }
        set { Debug.LogError("Can only modify the spawn column of a person via the inspector."); return; }
    }

    [SerializeField] private Transform currentGrid; // 当前所在格点的索引
    public Transform CurrentGrid
    {
        get { return this.currentGrid; }
        set { this.currentGrid = value; }
    }

    private void Start()
    {
        this.currentGrid = GameStateManager._instance.Grids.GetChild(spawnRow).GetChild(spawnCol);
        transform.position = currentGrid.position;
        currentGrid.GetComponent<Grid>().HasPerson = true;
    }

    public Transform AttemptSynchronousMove(Transform _currentGrid, moves _mv)  // 根据当前 人物currentGird 和 提出的移动操作_mv 得出移动后的格点的Transform
    {
        int _currentRow = _currentGrid.parent.GetSiblingIndex(),
            _currentCol = _currentGrid.GetSiblingIndex();

        switch (_mv)
        {
            case moves.up:
                if (_currentRow == 0) { return _currentGrid; }    // 已经位于棋盘最上行，不能再往上移动

                Transform tempUp = GameStateManager._instance.Grids.GetChild(_currentRow - 1).GetChild(_currentCol);
                if (tempUp.GetComponent<Grid>().IsObstacle) { return _currentGrid; }  // 遇到障碍，返回当前所在格点
                if (tempUp.GetComponent<Grid>().HasPerson)  // 目标格点已经有人
                {
                    if (AttemptSynchronousMove(tempUp, _mv) == tempUp) { return _currentGrid; }    // 目标格点上的人执行相同移动命令后会待在原地，返回当前所在格点
                }
                return tempUp;

            case moves.down:
                if (_currentRow == GameStateManager._instance.Grids.childCount - 1) { return _currentGrid; }  // 已经位于棋盘最下行，不能再往下移动

                Transform tempDown = GameStateManager._instance.Grids.GetChild(_currentRow + 1).GetChild(_currentCol);
                if (tempDown.GetComponent<Grid>().IsObstacle) { return _currentGrid; }  // 遇到障碍，返回当前所在格点
                if (tempDown.GetComponent<Grid>().HasPerson)  // 目标格点已经有人
                {
                    if (AttemptSynchronousMove(tempDown, _mv) == tempDown) { return _currentGrid; }    // 目标格点上的人执行相同移动命令后会待在原地，返回当前所在格点
                }
                return tempDown;

            case moves.left:
                if (_currentCol == 0) { return _currentGrid; }    // 已经位于棋盘最左列，不能再往左移动；返回当前所在格点

                Transform tempLeft = GameStateManager._instance.Grids.GetChild(_currentRow).GetChild(_currentCol - 1);
                if (tempLeft.GetComponent<Grid>().IsObstacle) { return _currentGrid; }  // 遇到障碍，返回当前所在格点
                if (tempLeft.GetComponent<Grid>().HasPerson)  // 目标格点已经有人
                {
                    if (AttemptSynchronousMove(tempLeft, _mv) == tempLeft) { return _currentGrid; }    // 目标格点上的人执行相同移动命令后会待在原地，返回当前所在格点
                }
                return tempLeft;

            case moves.right:
                if (_currentCol == GameStateManager._instance.Grids.GetChild(_currentRow).childCount - 1) { return _currentGrid; }    // 已经位于棋盘最右列，不能再往右移动

                Transform tempRight = GameStateManager._instance.Grids.GetChild(_currentRow).GetChild(_currentCol + 1);
                if (tempRight.GetComponent<Grid>().IsObstacle) { return _currentGrid; }  // 遇到障碍，返回当前所在格点
                if (tempRight.GetComponent<Grid>().HasPerson)  // 目标格点已经有人
                {
                    if (AttemptSynchronousMove(tempRight, _mv) == tempRight) { return _currentGrid; }    // 目标格点上的人执行相同移动命令后会待在原地，返回当前所在格点
                }
                return tempRight;

            case moves.idle:
                return _currentGrid;
        }

        return _currentGrid;
    }

    public Transform AttemptAsynchronousMove(moves _mv)  // 服务于恶魔一技能
    {
        int _currentRow = currentGrid.parent.GetSiblingIndex(),
            _currentCol = currentGrid.GetSiblingIndex();

        switch (_mv)
        {
            case moves.up:
                if (_currentRow == 0) { return currentGrid; }    // 已经位于棋盘最上行，不能再往上移动

                Transform tempUp = GameStateManager._instance.Grids.GetChild(_currentRow - 1).GetChild(_currentCol);
                if (tempUp.GetComponent<Grid>().IsObstacle) { return currentGrid; }  // 遇到障碍，返回当前所在格点
                if (tempUp.GetComponent<Grid>().HasPerson) { return currentGrid; } // 目标格点已经有人，返回当前格点
                return tempUp;

            case moves.down:
                if (_currentRow == GameStateManager._instance.Grids.childCount - 1) { return currentGrid; }  // 已经位于棋盘最下行，不能再往下移动

                Transform tempDown = GameStateManager._instance.Grids.GetChild(_currentRow + 1).GetChild(_currentCol);
                if (tempDown.GetComponent<Grid>().IsObstacle) { return currentGrid; }  // 遇到障碍，返回当前所在格点
                if (tempDown.GetComponent<Grid>().HasPerson) { return currentGrid; } // 目标格点已经有人，返回当前格点
                return tempDown;

            case moves.left:
                if (_currentCol == 0) { return currentGrid; }    // 已经位于棋盘最左列，不能再往左移动；返回当前所在格点

                Transform tempLeft = GameStateManager._instance.Grids.GetChild(_currentRow).GetChild(_currentCol - 1);
                if (tempLeft.GetComponent<Grid>().IsObstacle) { return currentGrid; }  // 遇到障碍，返回当前所在格点
                if (tempLeft.GetComponent<Grid>().HasPerson) { return currentGrid; } // 目标格点已经有人，返回当前格点
                return tempLeft;

            case moves.right:
                if (_currentCol == GameStateManager._instance.Grids.GetChild(_currentRow).childCount - 1) { return currentGrid; }    // 已经位于棋盘最右列，不能再往右移动

                Transform tempRight = GameStateManager._instance.Grids.GetChild(_currentRow).GetChild(_currentCol + 1);
                if (tempRight.GetComponent<Grid>().IsObstacle) { return currentGrid; }  // 遇到障碍，返回当前所在格点
                if (tempRight.GetComponent<Grid>().HasPerson) { return currentGrid; } // 目标格点已经有人，返回当前格点
                return tempRight;

            case moves.idle:
                return currentGrid;
        }

        return currentGrid;
    }

    public IEnumerator Move(Transform _targetGrid, float _moveDuration) // 在移动阶段被调用
    {
        if (_targetGrid == CurrentGrid) { yield break; }    // 目标格点即当前格点，不进行移动

        // 开始移动
        if (GameStateManager._instance.CurrentState is MoveState)
        {
            MoveState temp = (MoveState)GameStateManager._instance.CurrentState;
            temp.PeopleMoving++;
        }

        // 离开当前格点
        currentGrid.GetComponent<Grid>().HasPerson = false;

        float timeElapsed = 0f, progress = 0f;
        float currentX, currentY;
        while (timeElapsed <= _moveDuration)
        {
            progress = Mathf.Clamp(timeElapsed / _moveDuration, 0f, 1f);
            currentX = Mathf.Lerp(currentGrid.position.x, _targetGrid.position.x, progress);
            currentY = Mathf.Lerp(currentGrid.position.y, _targetGrid.position.y, progress);

            transform.position = new Vector3(currentX, currentY, transform.position.z);

            timeElapsed += Time.deltaTime;
            yield return null;
        }
        transform.position = _targetGrid.position;

        // 更新所在格点以及格点状态
        currentGrid = _targetGrid;
        currentGrid.GetComponent<Grid>().HasPerson = true;

        // 完成移动
        if (GameStateManager._instance.CurrentState is MoveState)
        {
            MoveState temp = (MoveState)GameStateManager._instance.CurrentState;
            temp.PeopleMoving--;
        }
    }

    public IEnumerator Teleport(float _fadeDuration)    // 在移动阶段被调用
    {
        if (currentGrid.GetComponent<Grid>().PortalTerminal == null) { yield break; }

        // 开始传送
        if (GameStateManager._instance.CurrentState is MoveState)
        {
            MoveState temp = (MoveState)GameStateManager._instance.CurrentState;
            temp.PeopleTeleporitng++;
        }

        // 渐隐
        float timeElapsed = 0f;
        float currentAlpha;
        SpriteRenderer rend = transform.GetComponent<SpriteRenderer>();
        Color initColor = rend.color;
        while (timeElapsed <= _fadeDuration)
        {
            currentAlpha = Mathf.Lerp(255f, 0f, Mathf.Clamp(timeElapsed / _fadeDuration, 0f, 1f));

            rend.color = new Color(initColor.r, initColor.g, initColor.b, currentAlpha);

            timeElapsed += Time.deltaTime;
            yield return null;
        }
        rend.color = new Color(initColor.r, initColor.g, initColor.b, 0f);

        // 位置改变
        if (!currentGrid.GetComponent<Grid>().PortalTerminal.GetComponent<Grid>().HasPerson)
        {
            currentGrid = currentGrid.GetComponent<Grid>().PortalTerminal;
            currentGrid.GetComponent<Grid>().HasPerson = true;
            transform.position = currentGrid.position;
        }

        // 渐显
        timeElapsed = 0f;
        while (timeElapsed < _fadeDuration)
        {
            currentAlpha = Mathf.Lerp(0f, 255f, Mathf.Clamp(timeElapsed / _fadeDuration, 0f, 1f));

            rend.color = new Color(initColor.r, initColor.g, initColor.b, currentAlpha);

            timeElapsed += Time.deltaTime;
            yield return null;
        }
        rend.color = new Color(initColor.r, initColor.g, initColor.b, 255f);

        // 结束传送
        if (GameStateManager._instance.CurrentState is MoveState)
        {
            MoveState temp = (MoveState)GameStateManager._instance.CurrentState;
            temp.PeopleTeleporitng--;
        }
    }

    public IEnumerator ArriveAtDestination(float _fadeDuration)
    {
        if (!currentGrid.GetComponent<Grid>().IsAngelDestination && !currentGrid.GetComponent<Grid>().IsDemonDestination) { yield break; }

        // 开始到达
        if (GameStateManager._instance.CurrentState is MoveState)
        {
            MoveState temp = (MoveState)GameStateManager._instance.CurrentState;
            temp.PeopleArriving++;
        }

        // 渐隐
        float timeElapsed = 0f;
        float currentAlpha;
        SpriteRenderer rend = transform.GetComponent<SpriteRenderer>();
        Color initColor = rend.color;
        while (timeElapsed <= _fadeDuration)
        {
            currentAlpha = Mathf.Lerp(255f, 0f, Mathf.Clamp(timeElapsed / _fadeDuration, 0f, 1f));

            rend.color = new Color(initColor.r, initColor.g, initColor.b, currentAlpha);

            timeElapsed += Time.deltaTime;
            yield return null;
        }
        rend.color = new Color(initColor.r, initColor.g, initColor.b, 0f);

        // 完成达到
        if (GameStateManager._instance.CurrentState is MoveState)
        {
            MoveState temp = (MoveState)GameStateManager._instance.CurrentState;
            temp.PeopleArriving--;
        }

        // 逻辑
        Grid gridScript = currentGrid.GetComponent<Grid>();
        gridScript.HasPerson = false;
        if (gridScript.IsAngelDestination)
        {
            GameStateManager._instance.AngelScore++;
        }
        else if (gridScript.IsDemonDestination)
        {
            GameStateManager._instance.DemonScore++;
        }
        GameStateManager._instance.PeopleOnBoard--;
        this.gameObject.SetActive(false);
    }
}
