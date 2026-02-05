using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class DiceFace : MonoBehaviour
{
    [SerializeField] private moves moveTpye;
    public moves MoveType
    {
        get { return this.moveTpye; }
        set { this.moveTpye = value; }
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Board")
        {
            int faceDown = transform.parent.GetSiblingIndex();
            int faceUpward = -1;

            if (faceDown == 0)
            {
                faceUpward = 5;
            }
            else if (faceDown == 1)
            {
                faceUpward = 3;
            }
            else if (faceDown == 2)
            {
                faceUpward = 4;
            }
            else if (faceDown == 3)
            {
                faceUpward = 1;
            }
            else if (faceDown == 4)
            {
                faceUpward = 2;
            }
            else if (faceDown == 5)
            {
                faceUpward = 0;
            }

            transform.parent.parent.GetComponent<Dice3D>().upwardFaceWhenOnBoard = faceUpward;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.tag == "Board")
        {
            transform.parent.parent.GetComponent<Dice3D>().upwardFaceWhenOnBoard = -1;
        }
    }
}
