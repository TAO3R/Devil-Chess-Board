using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ProgrammingGrid : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private Image image;   // 自身的Image组件
    [SerializeField] private GameObject beingDragged;   // 拖拽产生的复制

    [SerializeField] private moves moveType;    // 记录自身所携带的移动操作类型
    public moves MoveType
    {
        get { return this.moveType; }
        set { this.moveType = value; }
    }

    [SerializeField] private int opRemaining;   // 记录编程区内该操作的剩余数量
    [SerializeField] private TextMeshProUGUI opRemainingText;   // 剩余数量的文字组件
    public int OpRemaining
    {
        get { return this.opRemaining; }
        set { this.opRemaining = value; }
    }

    private void OnEnable()
    {
        image = GetComponent<Image>();
        moveType = (moves)transform.GetSiblingIndex();
        opRemaining = 3;

        opRemainingText = transform.GetChild(0).GetComponent<TextMeshProUGUI>();
        UpdateOpRemainingText();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (image.sprite == null)
        {
            Debug.LogError("Current component of 'Image' have none 'Sprite'.");
            return;
        }

        if (opRemaining <= 0)
        {
            Debug.Log("Operation " + this.name + " is used up, now returning");
            return;
        }

        // 创建复制
        beingDragged = new GameObject("Dragging");
        beingDragged.transform.SetParent(eventData.pointerDrag.transform.parent.parent.parent.Find("OnDragParent"));

        // 初始化复制大小、比例
        beingDragged.transform.localPosition = Vector3.zero;
        beingDragged.transform.localScale = Vector3.one;

        // 初始化复制的Image组件
        Image draggedImage = beingDragged.AddComponent<Image>();
        draggedImage.sprite = image.sprite;
        draggedImage.SetNativeSize();
        draggedImage.raycastTarget = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (beingDragged == null)
        {
            return;
        }

        beingDragged.transform.position = Input.mousePosition;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        Destroy(beingDragged);
        beingDragged = null;
    }

    public void UpdateOpRemainingText()
    {
        opRemainingText.text = "x" + opRemaining.ToString();
    }

    private Transform FindOnDragParent()
    {
        foreach (GameObject obj in SceneManager.GetActiveScene().GetRootGameObjects())
        {
            if (obj.name == "OnDragParent")
                return obj.transform;
        }

        return null;
    }
}
