using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class DiceFaceGrid : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler
{
    private Image image;    // 自身的Image组件
    [SerializeField] private GameObject beingDragged;   // 拖拽产生的复制
    public GameObject BeingDragged
    {
        get { return this.beingDragged; }
        set { Debug.LogError("The dragged copy should not be modified."); return; }
    }

    [SerializeField] private moves moveType;    // 存储的操作类型
    public moves MoveType
    {
        get { return this.moveType; }
        set { this.moveType = value; }
    }

    [SerializeField] private Transform programmingArea; // 指向编程区游戏物体的Transform组件

    [SerializeField] private bool successfulDrop;
    public bool SuccessfulDrop
    {
        get { return this.successfulDrop; }
        set { this.successfulDrop = value; }
    }

    private void OnEnable()
    {
        // 初始化自身Image组件
        image = GetComponent<Image>();
        if (image == null)
        {
            image = gameObject.AddComponent<Image>();
        }

        // 初始化自身携带的操作类型
        moveType = moves.invalid;

        // 初始化判断丢弃操作的bool
        successfulDrop = false;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (image.sprite == null)
        {
            Debug.LogError("Current component of 'Image' have none 'Sprite'.");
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

        // 更改被拖拽骰面格为空
        HideDiceFaceGrid();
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
        if (!successfulDrop)    // The copy was not dropped to a valid place
        {
            DisplayDiceFaceGrid(beingDragged.GetComponent<Image>().sprite);
        }
        else
        {
            // 拖拽到自身 (现在已经实现这个功能，可能在编辑区内交换的时候需要额外判断if getcomponent<dicefacegrid> != this)

            // 归还到编程区
            /*programmingArea.GetChild(0).GetChild((int)moveType).GetComponent<ProgrammingGrid>().OpRemaining++;
            programmingArea.GetChild(0).GetChild((int)moveType).GetComponent<ProgrammingGrid>().UpdateOpRemainingText();
            moveType = moves.idle;*/

            // 拖拽到其它编辑区

            // 重置判定丢弃操作的bool
            successfulDrop = false;
        }

        Destroy(beingDragged);
        beingDragged = null;
    }

    public void OnDrop(PointerEventData eventData)
    {
        Debug.Log("OnDrop() being called on " + this.name + " by " + eventData.pointerDrag.name);

        Sprite s = GetProgrammingGridSprite(eventData);
        if (s != null)
        {
            if (image.sprite != null)   // 自身已经拥有某种移动，进行替换
            {
                if (s == image.sprite) { return; }  // 来自编程区的同种骰面 -> 返回

                // 将原骰面归还给编程区
                programmingArea.GetChild(0).GetChild((int)moveType).GetComponent<ProgrammingGrid>().OpRemaining++;
                programmingArea.GetChild(0).GetChild((int)moveType).GetComponent<ProgrammingGrid>().UpdateOpRemainingText();
            }

            // 从编程区取得新骰面，存储移动类型，更新编程区操作剩余数量
            DisplayDiceFaceGrid(s);
            moveType = eventData.pointerDrag.GetComponent<ProgrammingGrid>().MoveType;
            eventData.pointerDrag.GetComponent<ProgrammingGrid>().OpRemaining--;
            eventData.pointerDrag.GetComponent<ProgrammingGrid>().UpdateOpRemainingText();

            return;
        }

        s = GetDiceFaceGridSprite(eventData);
        if (s != null)
        {
            eventData.pointerDrag.GetComponent<DiceFaceGrid>().SuccessfulDrop = true;
            
            Sprite tempImg = image.sprite;
            moves tempMv = this.moveType;

            // 接收对象骰面、移动类型
            DisplayDiceFaceGrid(s);
            moveType = eventData.pointerDrag.GetComponent<DiceFaceGrid>().moveType;

            if (tempMv != moves.invalid)   // 自身曾拥有某种移动，进行替换
            {
                if (tempImg == image.sprite) { eventData.pointerDrag.GetComponent<DiceFaceGrid>().SuccessfulDrop = false; return; }  // 来自自身 或 编辑区的同种骰面 -> 返回

                // 将自身骰面传递给对象骰面，更改对象骰面储存的移动类型
                eventData.pointerDrag.GetComponent<DiceFaceGrid>().DisplayDiceFaceGrid(tempImg);
                eventData.pointerDrag.GetComponent<DiceFaceGrid>().moveType = tempMv;
            }
            else
            {
                // 隐藏对象
                eventData.pointerDrag.GetComponent<DiceFaceGrid>().HideDiceFaceGrid();
                eventData.pointerDrag.GetComponent<DiceFaceGrid>().moveType = moves.invalid;
            }
        }
    }

    private Sprite GetProgrammingGridSprite(PointerEventData eventData)
    {
        GameObject goSource = eventData.pointerDrag;
        if (goSource == null)
            return null;

        Image imgSource = eventData.pointerDrag.GetComponent<Image>();
        if (imgSource == null)
            return null;

        ProgrammingGrid DragSource = imgSource.GetComponent<ProgrammingGrid>();
        if (DragSource == null)
            return null;

        return imgSource.sprite;
    }

    private Sprite GetDiceFaceGridSprite(PointerEventData eventData)
    {
        GameObject goSource = eventData.pointerDrag;
        if (goSource == null)
            return null;

        Image imgSource = goSource.GetComponent<Image>();
        if (imgSource == null)
            return null;

        DiceFaceGrid DragSource = goSource.GetComponent<DiceFaceGrid>();
        if (DragSource == null)
            return null;

        return DragSource.BeingDragged.GetComponent<Image>().sprite;
    }

    public void HideDiceFaceGrid()
    {
        Debug.Log("HideDiceFaceGrid() being called on " + this.name);
        image.color = new Color(image.color.r, image.color.g, image.color.b, 0);
        image.sprite = null;
    }

    public void DisplayDiceFaceGrid(Sprite _s)
    {
        Debug.Log("DisplayDiceFaceGrid() being called on " + this.name);
        image.color = new Color(image.color.r, image.color.g, image.color.b, 255);
        image.sprite = _s;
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
