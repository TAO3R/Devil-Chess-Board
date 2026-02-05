using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Dice3D : MonoBehaviour
{
    public int upwardFaceWhenOnBoard;
    public Vector3 spawnPos;

    [SerializeField] private moves[] moveStored;
    public moves[] MoveStored
    {
        get { return this.moveStored; }
        set { this.moveStored = value; }
    }

    public GameObject logicDice;

    private float timeSinceLastMove = 0f;
    private Vector3 lastPosition;

    // Start is called before the first frame update
    void Start()
    {
        upwardFaceWhenOnBoard = -1;

        lastPosition = transform.position;
        StartCoroutine(CheckIfStationary());
    }

    IEnumerator CheckIfStationary()
    {
        while (true)
        {
            yield return new WaitForSeconds(0.1f);
            if (Vector3.Distance(transform.position, lastPosition) < 0.01f) // Adjust the threshold as needed.
            {
                timeSinceLastMove += 0.1f;
                if (timeSinceLastMove >= 1f)
                {
                    ObjectIsStationary();
                }
            }
            else
            {
                timeSinceLastMove = 0f;
            }
            lastPosition = transform.position;
        }
    }

    void ObjectIsStationary()
    {
        Debug.Log("Object has been stationary for " + 1 + " seconds!");
        // Add other actions or events you'd like to trigger.

        logicDice.GetComponent<Dice>().FaceObtained = upwardFaceWhenOnBoard;

        if (GameStateManager._instance.CurrentState is ThrowDiceState)
        {
            ThrowDiceState temp = (ThrowDiceState)GameStateManager._instance.CurrentState;
            temp.diceMovingCount--;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
