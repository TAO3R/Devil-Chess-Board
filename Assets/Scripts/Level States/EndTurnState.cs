using UnityEngine;

public class EndTurnState : IGameState
{
    public void Enter()
    {
        Debug.Log("进入“回合结束”阶段");
    }

    public void Execute()
    {
        if (GameStateManager._instance.PeopleOnBoard == 0)
        {
            if (GameStateManager._instance.AngelScore > GameStateManager._instance.DemonScore)
            {

            }
            else if (GameStateManager._instance.DemonScore > GameStateManager._instance.AngelScore)
            { 
            
            }
            else
            {

            }
        }
        else
        {
            SkillManager._instance.EndTurnTime();
            NextState();
        }
    }

    public void Exit()
    {
        Debug.Log("退出“回合结束”阶段");
    }

    public void NextState()
    {
        GameStateManager._instance.SetState(new StartTurnState());
    }
}
