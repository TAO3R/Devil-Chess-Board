using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FourSideDiceCld : MonoBehaviour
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
            transform.parent.GetComponent<FourSidedDice>().FaceObtained = transform.GetSiblingIndex();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.tag == "Board")
        {

        }
    }
}
