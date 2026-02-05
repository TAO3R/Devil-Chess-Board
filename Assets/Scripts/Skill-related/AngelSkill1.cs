using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AngelSkill1 : SkillBase
{
    private Image maskSprite;
    public override Image MaskSprite { get { return maskSprite; } set { maskSprite = value; } }

    private Button skillButton;
    public override Button SkillButton { get => skillButton; set => skillButton = value; }
    private GameObject descriptionBox;
    public override GameObject DescriptionBox { get => descriptionBox; set => descriptionBox = value; }

    [Header("CD相关")]
    [SerializeField] private int coldTime = 4;
    public override int ColdTime { get => coldTime; set => coldTime = value; }
    [SerializeField] private int coldTimer = 0;
    public override int ColdTimer { get => coldTimer; set => coldTimer = value; }
    [SerializeField] private TextMeshProUGUI cdText;
    public override TextMeshProUGUI CDText { get => cdText; set =>cdText = value; }

    private SkillType skillType = SkillType.angel;
    public override SkillType SKillType { get => skillType; set => skillType = value; }

    private TakeEffectTime takeEffectTime = TakeEffectTime.demonDiceResult;
    public override TakeEffectTime TAkeEffectTime { get => takeEffectTime; set => takeEffectTime = value; }

    private List<string> dialogs = new List<string> { "狠话1", "狠话2", "狠话3" };
    public override List<string> Dialogs { get => dialogs; set => dialogs = value; }

    public override void Start()
    {
        base.Start();
        SkillManager._instance.angleSkillInEditPeriodList.Add(this);
    }


    public override void TakeEffect()
    {
        base.TakeEffect();
        //当恶魔骰子的骰面结果是0或者3，则被污染
        if (demonDice.FaceObtained == 0 || demonDice.FaceObtained == 3)
        {
            //TODO 播放被污染的动画
            demonDice.Faces[demonDice.FaceObtained] = moves.invalid;
        }
    }

    //更新冷却
   /* public override void UpdateCD()
    {
        if(coldTimer > 0)
        {
            coldTime--;
            if (maskSprite)
            {
                //更新冷却图标
                maskSprite.fillAmount = (float)coldTimer / coldTime;
            }
            if (cdText)
            {
                //更新文字
                cdText.text = coldTimer == 0 ? "" : coldTimer.ToString();
            }
        }
        if(coldTime == 0)
        {
            Enable();
        }
    }*/

    /*public override void Enable()
    {
        if (button)
        {
            button.interactable = true;
        }         
    }

    public override void Disable()
    {
        if (button)
        {
            button.interactable = false;
        }
       
    }*/
    

}
