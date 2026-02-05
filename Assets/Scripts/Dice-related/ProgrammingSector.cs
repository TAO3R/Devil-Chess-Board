using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ProgrammingSector : MonoBehaviour, IDropHandler
{
    public void OnDrop(PointerEventData eventData)
    {
        DiceFaceGrid diceFaceGridScript = eventData.pointerDrag.GetComponent<DiceFaceGrid>();

        if (diceFaceGridScript != null)
        {
            diceFaceGridScript.SuccessfulDrop = true;

            transform.GetChild((int)diceFaceGridScript.MoveType).GetComponent<ProgrammingGrid>().OpRemaining++;
            transform.GetChild((int)diceFaceGridScript.MoveType).GetComponent<ProgrammingGrid>().UpdateOpRemainingText();
            diceFaceGridScript.MoveType = moves.idle;
        }
    }
}
