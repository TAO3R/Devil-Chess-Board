using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AngelSkill3 : SkillBase
{
    private Image maskSprite;
    public override Image MaskSprite { get { return maskSprite; } set { maskSprite = value; } }

    private Button skillButton;
    public override Button SkillButton { get => skillButton; set => skillButton = value; }
    private Text des;

    [Header("CD相关")]
    [SerializeField] private int coldTime = 4;
    public override int ColdTime { get => coldTime; set => coldTime = value; }
    [SerializeField] private int coldTimer = 0;
    public override int ColdTimer { get => coldTimer; set => coldTimer = value; }
    [SerializeField] private TextMeshProUGUI cdText;
    public override TextMeshProUGUI CDText { get => cdText; set => cdText = value; }

    private SkillType skillType = SkillType.angel;
    public override SkillType SKillType { get => skillType; set => skillType = value; }

    private TakeEffectTime takeEffectTime = TakeEffectTime.immediate;
    public override TakeEffectTime TAkeEffectTime { get => takeEffectTime; set => takeEffectTime = value; }

    private List<string> dialogs = new List<string> { "狠话1", "狠话2", "狠话3" };
    public override List<string> Dialogs { get => dialogs; set => dialogs = value; }

    public override void Start()
    {
        base.Start();
        SkillManager._instance.angleSkillInMovePeriodList.Add(this);
    }


    public override void TakeEffect()
    {
        base.TakeEffect();
        //天使的移动改为后手
        MoveState.AngelStartFirst = false;
    }
}
