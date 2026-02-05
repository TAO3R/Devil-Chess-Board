using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEditor.XR;
using UnityEngine;

#region Definition for different type of grids

[System.Serializable]
public class Obstacle   // 障碍物
{
    [SerializeField] private int row, col;
    public int Row
    {
        get { return this.row; }
        set { Debug.LogError("Can only modify the row of an obstacle through the inspector."); return; }
    }
    public int Col
    {
        get { return this.col; }
        set { Debug.LogError("Can only modify the col of an obstacle through the inspector."); return; }
    }
}

[System.Serializable]
public class Portal     // 传送门
{
    [SerializeField] private int row, col;
    public int Row
    {
        get { return this.row; }
        set { Debug.LogError("Can only modify the row of a portal through the inspector."); return; }
    }
    public int Col
    {
        get { return this.col; }
        set { Debug.LogError("Can only modify the col of a portal through the inspector."); return; }
    }

    [SerializeField] private int terminalRow, terminalCol;
    public int TerminalRow
    {
        get { return this.terminalRow; }
        set { Debug.LogError("Can only modify the row of the portal's terminal through the inspector."); return; }
    }
    public int TerminalCol
    {
        get { return this.terminalCol; }
        set { Debug.LogError("Can only modify the col of the portal's terminal through the inspector."); return; }
    }
}

[System.Serializable]
public class AngelDestination   // 天使终点
{
    [SerializeField] private int row, col;
    public int Row
    {
        get { return this.row; }
        set { Debug.LogError("Can only modify the row of an angel destination through the inspector."); return; }
    }
    public int Col
    {
        get { return this.col; }
        set { Debug.LogError("Can only modify the col of an angel destination through the inspector."); return; }
    }
}

[System.Serializable]
public class DemonDestination   // 恶魔终点
{
    [SerializeField] private int row, col;
    public int Row
    {
        get { return this.row; }
        set { Debug.LogError("Can only modify the row of a demon destination through the inspector."); return; }
    }
    public int Col
    {
        get { return this.col; }
        set { Debug.LogError("Can only modify the col of a demon destination through the inspector."); return; }
    }
}

#endregion

public class Grid : MonoBehaviour
{
    [SerializeField] private bool isObstacle, isAngelDestination, isDemonDestination; // 格点类型
    public bool IsObstacle
    {
        get { return this.isObstacle; }
        set { this.isObstacle = value; }
    }
    public bool IsAngelDestination
    {
        get { return this.isAngelDestination; }
        set { this.isAngelDestination = value; }
    }
    public bool IsDemonDestination
    {
        get { return this.isDemonDestination; }
        set { this.isDemonDestination = value; }
    }

    [SerializeField] private bool hasPerson;    // 用于判断自身格点是否有人
    public bool HasPerson
    {
        get { return this.hasPerson; }
        set { this.hasPerson = value; }
    }

    [SerializeField] private Transform portalTerminal;  // 传送门（如有）的目的地
    public Transform PortalTerminal
    {
        get { return this.portalTerminal; }
        set { this.portalTerminal = value; }
    }

    [SerializeField] private List<int> stepsToDemonDestinations;    // 当前格点到各个恶魔终点的移动距离
    public List<int> StepsToDemonDestinations
    {
        get { return this.stepsToDemonDestinations; }
        set { this.stepsToDemonDestinations = value; }
    }

    [SerializeField] private bool visited;  // 用于判断当前格点在一次bfs中是否被访问
    public bool Visited
    {
        get { return this.visited; }
        set { this.visited = value; }
    }

    private void Awake()
    {
        stepsToDemonDestinations = new List<int>();
        visited = false;
    }
}
