using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DemonSkill1 : SkillBase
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

    private SkillType skillType = SkillType.demon;
    public override SkillType SKillType { get => skillType; set => skillType = value; }

    private TakeEffectTime takeEffectTime = TakeEffectTime.afterMove;
    public override TakeEffectTime TAkeEffectTime { get => takeEffectTime; set => takeEffectTime = value; }

    private float moveDuration;

    private List<string> dialogs = new List<string> { "狠话1", "狠话2", "狠话3" };
    public override List<string> Dialogs { get => dialogs; set => dialogs = value; }

    /*public override void Start()
    {
        if (transform.Find("Mask"))
        {
            maskSprite = transform.Find("Mask").transform.GetComponent<Image>();
        }
        if (transform.GetComponent<Button>())
        {
            skillButton = transform.GetComponent<Button>();
            skillButton.onClick.AddListener(BeUsed);
        }
        if (transform.Find("ColdTimer"))
        {
            cdText = transform.Find("ColdTimer").transform.GetComponent<TextMeshProUGUI>();
            Debug.Log(cdText);
            cdText.text = coldTimer == 0 ? "" : coldTimer.ToString();
        }
    }*/


    public override void TakeEffect()
    {
        base.TakeEffect();
        //每个小人随机移动一步
        Person personScript;
        foreach (GameObject person in GameStateManager._instance.People)
        {
            personScript = person.GetComponent<Person>();
            moves _moveType = (moves)Random.Range(0, 4);
            StartCoroutine(personScript.Move(personScript.AttemptAsynchronousMove(_moveType), moveDuration));
        }
    }
}
