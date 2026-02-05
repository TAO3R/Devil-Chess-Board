using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JudgeSkill3State : IGameState
{
    public void Enter()
    {
        Debug.Log("进入“判断技能三”阶段");
    }

    public void Execute()
    {
        SkillManager._instance.JudgeSkill3Period();
        if (true)
        {
            NextState();
        }
    }

    public void Exit()
    {
        Debug.Log("退出“判断技能三”阶段");
    }

    public void NextState()
    {
        GameStateManager._instance.SetState(new MoveState());
    }
}
