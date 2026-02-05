using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SkillBase:MonoBehaviour
{
    public virtual int ColdTime{ get; set;} = 10;
    public virtual int ColdTimer{ get; set;} = 0;

    public virtual bool IsOver { get; set; } = false;

    public virtual List<string> Dialogs { get; set; } = new List<string>();
    public GameObject bubble = null;
    public TextMeshProUGUI dialog = null;

    public virtual Image MaskSprite { get; set; } = null;
    public virtual Button SkillButton { get; set; } = null;
    public virtual TextMeshProUGUI CDText { get; set; } = null;
    public virtual GameObject DescriptionBox { get; set; } = null;

    public Transform demonSkillTran = null;
    public GameObject demonSkillGO = null;

    public virtual SkillType SKillType { get; set; } = SkillType.angel;
    public virtual TakeEffectTime TAkeEffectTime { get; set; } = TakeEffectTime.immediate;

    protected Dice angelDice;// = GameObject.Find("Dice Manager/Angel Dice").transform.GetComponent<Dice>();
    protected Dice demonDice;// = GameObject.Find("Dice Manager/Demon Dice").transform.GetComponent<Dice>();

    protected Sprite[] dirSprite;

    private void Awake()
    {
        angelDice = GameObject.Find("Dice Manager/Angel Dice").transform.GetComponent<Dice>();
        demonDice = GameObject.Find("Dice Manager/Demon Dice").transform.GetComponent<Dice>();
        Sprite sp1 = Resources.Load<Sprite>("Sprite/up");
        dirSprite[0] = sp1;
        Sprite sp2 = Resources.Load<Sprite>("Sprite/down");
        dirSprite[1] = sp2;
        Sprite sp3 = Resources.Load<Sprite>("Sprite/left");
        dirSprite[2] = sp3;
        Sprite sp4 = Resources.Load<Sprite>("Sprite/right");
        dirSprite[4] = sp4;
    }

    public virtual void Update()
    {
        if (DescriptionBox)
        {
            if (IsOver)
            {
                DescriptionBox.SetActive(true);
            }
            else
            {
                DescriptionBox.SetActive(false);
            }
        }     
    }
    public virtual void OnMouseEnter()
    {
        IsOver = true;
    }
    public virtual void OnMouseExit()
    {
        IsOver = false;
    }

    public virtual void Start()
    {
        if (transform.Find("Mask"))
        {
            MaskSprite = transform.Find("Mask").transform.GetComponent<Image>();
        }
        if (transform.GetComponent<Button>())
        {
            SkillButton = transform.GetComponent<Button>();
            SkillButton.onClick.AddListener(BeUsed);
        }
        if (transform.Find("ColdTimer"))
        {
            CDText = transform.Find("ColdTimer").transform.GetComponent<TextMeshProUGUI>();
            Debug.Log(CDText);
            CDText.text = ColdTimer == 0 ? "" : ColdTimer.ToString();
        }
        if (transform.Find("DescriptionBox"))
        {
            DescriptionBox = transform.Find("DescriptionBox").gameObject;
        }
        if(GameObject.Find("Gameplay UI/Demon/Skill"))
        {
            demonSkillTran = GameObject.Find("Gameplay UI/Demon/Skill").transform;
        }
        if (transform.parent.parent.transform.Find("Bubble/Dialog"))
        {
            bubble = transform.parent.parent.transform.Find("Bubble").gameObject;
            dialog = bubble.transform.Find("Dialog").GetComponent<TextMeshProUGUI>();
            bubble.SetActive(false);
        }
    }

    public virtual void BeUsed()
    {
        if(SKillType == SkillType.angel)
        {
            if (!SkillManager._instance.angelSkillWasUsed)
            {
                if (ColdTimer == 0)
                {
                    ColdTimer = ColdTime;
                    SkillManager._instance.curAngelSkill = this;
                    SkillManager._instance.angelSkillWasUsed = true;
                    //显示对话
                    if (bubble && dialog)
                    {
                        dialog.text = Dialogs[Random.Range(0, Dialogs.Count)];
                        bubble.SetActive(true);
                    }            
                    if(TAkeEffectTime == TakeEffectTime.immediate)
                    {
                        TakeEffect();
                    }
                }
                else
                {
                    //该技能还在冷却中
                    Debug.Log("技能正在冷却");
                }
            }
            else
            {
                //本轮已经使用过技能
                Debug.Log("本轮已经使用过技能");
            }
        }
        else
        {
            if (SkillManager._instance.curDemonSkill == null)
            {
                if (ColdTimer == 0)
                {
                    ColdTimer = ColdTime;
                    SkillManager._instance.curDemonSkill = this;
                    //克隆技能图标
                    GameObject go = Resources.Load(name) as GameObject;
                    demonSkillGO = Instantiate(go,demonSkillTran.position, demonSkillTran.rotation, demonSkillTran.parent);
                    //显示对话
                    if (bubble && dialog)
                    {
                        dialog.text = Dialogs[Random.Range(0, Dialogs.Count)];
                        bubble.SetActive(true);
                    }
                    if (TAkeEffectTime == TakeEffectTime.immediate)
                    {
                        TakeEffect();
                    }
                }
                else
                {
                    //该技能还在冷却中
                    Debug.Log("技能正在冷却");
                }
            }
            else
            {
                //本轮已经使用过技能
                Debug.Log("本轮已经使用过技能");
            }
        }
    }

    public virtual void TakeEffect()
    {
        SoundManager.PlayTakeEffect();
    }
    public virtual void UpdateCD()
    {
        if (ColdTimer > 0)
        {
            ColdTimer--;
            if (MaskSprite)
            {
                //更新冷却图标
                MaskSprite.fillAmount = ColdTimer / (float)ColdTime;
            }
            if (CDText)
            {
                //更新文字
                CDText.text = ColdTimer == 0 ? "" : ColdTimer.ToString();
            }
        }
        if (ColdTimer == 0)
        {
            Enable();
        }
    }

    public virtual void Enable()
    {
        if (SkillButton)
        {
            SkillButton.interactable = true;
        }
    }

    public virtual void Disable()
    {
        if (SkillButton)
        {
            SkillButton.interactable = false;
        }
    }
}
