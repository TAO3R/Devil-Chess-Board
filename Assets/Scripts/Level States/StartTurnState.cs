using UnityEngine;

public class StartTurnState : IGameState
{
    public void Enter()
    {
        Debug.Log("进入“回合开始”阶段");
    }

    public void Execute()
    {
        if (true)
        {
            NextState();
        }
    }

    public void Exit()
    {
        Debug.Log("退出“回合开始”阶段");
    }

    public void NextState()
    {
        GameStateManager._instance.SetState(new EditDiceState());
    }
}
