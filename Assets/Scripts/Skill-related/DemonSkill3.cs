using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DemonSkill3 : SkillBase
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

    private TakeEffectTime takeEffectTime = TakeEffectTime.beforeMove;
    public override TakeEffectTime TAkeEffectTime { get => takeEffectTime; set => takeEffectTime = value; }

    private List<string> dialogs = new List<string> { "狠话1", "狠话2", "狠话3" };
    public override List<string> Dialogs { get => dialogs; set => dialogs = value; }

    public Transform resultTransform;
    public float rotationDuration = 0.6f;
    private Quaternion startRotation;
    private Quaternion targetRotation;
    private float elapsedTime = 0.0f;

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

    public override void Start()
    {
        base.Start();
        resultTransform = transform.parent.parent.Find("Result");
        startRotation = resultTransform.rotation;
        targetRotation = startRotation * Quaternion.Euler(0, 0, 180); // 180 度绕 Z 轴旋转
        StartCoroutine(Rotate());
    }

    public override void TakeEffect()
    {
        base.TakeEffect();
        //天使骰子的结果操作反向
        switch (angelDice.Faces[angelDice.FaceObtained])
        {
            case moves.up:
                resultTransform.GetComponent<Image>().sprite = dirSprite[0];
                angelDice.Faces[angelDice.FaceObtained] = moves.down;
                break;
            case moves.down:
                resultTransform.GetComponent<Image>().sprite = dirSprite[1];
                angelDice.Faces[angelDice.FaceObtained] = moves.up;
                break;
            case moves.left:
                resultTransform.GetComponent<Image>().sprite = dirSprite[2];
                angelDice.Faces[angelDice.FaceObtained] = moves.right;
                break;
            case moves.right:
                resultTransform.GetComponent<Image>().sprite = dirSprite[3];
                angelDice.Faces[angelDice.FaceObtained] = moves.left;
                break;
        }
    }

    IEnumerator Rotate()
    {
        while (elapsedTime < rotationDuration)
        {
            elapsedTime += Time.deltaTime;

            // 使用 Quaternion.Lerp 插值来平滑旋转
            resultTransform.rotation = Quaternion.Lerp(startRotation, targetRotation, elapsedTime / rotationDuration);

            yield return null;
        }

        // 确保旋转到 180 度的最终角度
        resultTransform.rotation = targetRotation;
    }
}
