using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ThrowDice : MonoBehaviour
{
    public GameObject dicePref;
    
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Throw()
    {
        GameObject dice = Instantiate(dicePref, dicePref.GetComponent<Dice3D>().spawnPos, Quaternion.identity);
        Vector3 forceDir = new Vector3(Random.Range(0.7f, 1f), Random.Range(0.7f, 0.8f), Random.Range(0f, 0.5f));
        dice.GetComponent<Rigidbody>().AddForce(forceDir * Random.Range(5f, 15f), ForceMode.Impulse);
        dice.GetComponent<Rigidbody>().AddTorque(transform.right * Random.Range(-6f, -3f), ForceMode.Impulse);
        dice.GetComponent<Rigidbody>().AddTorque(transform.up * Random.Range(-6f, 6f), ForceMode.Impulse);
    }
}
