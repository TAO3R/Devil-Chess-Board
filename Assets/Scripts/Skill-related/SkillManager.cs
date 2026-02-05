using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

//技能类型（天使、恶魔）
public enum SkillType
{
    angel,
    demon
}
//技能生效时间
public enum TakeEffectTime
{
    immediate,
    angelDiceResult,
    demonDiceResult,
    bothDiceResult,
    beforeMove,
    afterMove,
}

public class SkillManager : MonoBehaviour
{
    //单例
    public static SkillManager _instance;

    public List<SkillBase> angleSkillList = new List<SkillBase>();
    public List<SkillBase> demonSkillList = new List<SkillBase>();

    public List<SkillBase> angleSkillInEditPeriodList = new List<SkillBase>();
    public List<SkillBase> angleSkillInMovePeriodList = new List<SkillBase>();

    public SkillBase curAngelSkill = null;
    public SkillBase curDemonSkill = null;
    public bool angelSkillWasUsed = false;
    public bool demonSkillWasUsed = false;

    public bool angelSkill2WasUsed = false;

    private void Awake()
    {
        _instance = this;
    }

    public void SureSkill()
    {
        angelSkillWasUsed = true;
    }

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        //测试
        if (Input.GetKeyDown(KeyCode.Space))
        {
            curAngelSkill.UpdateCD();
            EditDiceStatePeriod();
        }
        if (Input.GetKeyDown(KeyCode.Q))
        {
            JudgeSkill3Period();
        }
        if (Input.GetKeyDown(KeyCode.Z))
        {
            curDemonSkill.TakeEffect();
        }
    }
    //恶魔AI选择技能
    public void AISelectDemonSkill()
    {
        foreach(SkillBase skill in demonSkillList)
        {
            skill.BeUsed();
            if (curDemonSkill)
            {
                break;
            }
        }
    }
    //编辑骰面阶段，将天使3技能禁用
    public void EditDiceStatePeriod()
    {
        foreach(SkillBase skill in angleSkillInEditPeriodList)
        {
            skill.Enable();
        }
        foreach (SkillBase skill in angleSkillInMovePeriodList)
        {
            skill.Disable();
        }
    }
    //判断技能3阶段，将天使1、2技能禁用
    public void JudgeSkill3Period()
    {    
        foreach (SkillBase skill in angleSkillInEditPeriodList)
        {
            skill.Disable();
        }
        foreach (SkillBase skill in angleSkillInMovePeriodList)
        {
            skill.Enable();
        }
        if (angelSkillWasUsed)
            return;
        Debug.Log("是否选择三技能？");
        StartCoroutine("Sleep5s");
    }

    IEnumerator Sleep5s()
    {
        float startTime = Time.time;
        float waitTime = 5f;
        //等待5秒或者三技能被选择
        while (!angelSkillWasUsed || Time.time - startTime < waitTime)
        {
            yield return null;
        }
        yield break;
    }

    //回合结束
    public void EndTurnTime()
    {
        //更新冷却
        foreach(SkillBase skill in angleSkillList)
        {
            skill.UpdateCD();
        }
        foreach(SkillBase skill in demonSkillList)
        {
            skill.UpdateCD();
        }
        //将恶魔选择的技能图标销毁
        if (curDemonSkill)
        {
            Destroy(curDemonSkill.demonSkillGO);
            curDemonSkill.bubble.SetActive(false);
        }
        //重置各个字段
        curAngelSkill = null;
        curDemonSkill = null;
        angelSkillWasUsed = false;
        demonSkillWasUsed = false;
        angelSkill2WasUsed = false;
    }
    //天使骰子出结果后技能生效
    public void TakeEffectInAngelDiceResult()
    {
        if(curAngelSkill.TAkeEffectTime == TakeEffectTime.angelDiceResult)
        {
            curAngelSkill.TakeEffect();
        }
        if (curDemonSkill.TAkeEffectTime == TakeEffectTime.angelDiceResult)
        {
            curDemonSkill.TakeEffect();
        }
    }
    //恶魔骰子出结果后技能生效
    public void TakeEffectInDemonDiceResult()
    {
        if (curAngelSkill.TAkeEffectTime == TakeEffectTime.demonDiceResult)
        {
            curAngelSkill.TakeEffect();
        }
        if (curDemonSkill.TAkeEffectTime == TakeEffectTime.demonDiceResult)
        {
            curDemonSkill.TakeEffect();
        }
    }
    //双方骰子都出结果后技能生效
    public void TakeEffectInBothDiceResult()
    {
        if (curAngelSkill.TAkeEffectTime == TakeEffectTime.bothDiceResult)
        {
            curAngelSkill.TakeEffect();
        }
        if (curDemonSkill.TAkeEffectTime == TakeEffectTime.bothDiceResult)
        {
            curDemonSkill.TakeEffect();
        }
    }
    //移动之前生效
    public void TakeEffectInBeforeMove()
    {
        if (curAngelSkill.TAkeEffectTime == TakeEffectTime.beforeMove)
        {
            curAngelSkill.TakeEffect();
        }
        if (curDemonSkill.TAkeEffectTime == TakeEffectTime.beforeMove)
        {
            curDemonSkill.TakeEffect();
        }
    }
    //移动之后生效
    public void TakeEffectInAfterMove()
    {
        if (curAngelSkill.TAkeEffectTime == TakeEffectTime.afterMove)
        {
            curAngelSkill.TakeEffect();
        }
        if (curDemonSkill.TAkeEffectTime == TakeEffectTime.afterMove)
        {
            curDemonSkill.TakeEffect();
        }
    }
}
