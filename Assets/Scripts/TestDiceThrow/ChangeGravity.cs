using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChangeGravity : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        // Physics.gravity = new Vector3(0f, -0.5f, Mathf.Sqrt(3) / 2) * 9.81f;
        Physics.gravity = new Vector3(0f, 0, 1f) * 9.81f;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.W))
        {
            Physics.gravity = new Vector3(0f, 9.81f, 0f);
        }
        else if (Input.GetKeyDown(KeyCode.A))
        {
            Physics.gravity = new Vector3(-9.81f, 0f, 0f);
        }
        else if (Input.GetKeyDown(KeyCode.S))
        {
            Physics.gravity = new Vector3(0f, -9.81f, 0f);
        }
        else if (Input.GetKeyDown(KeyCode.D))
        {
            Physics.gravity = new Vector3(9.81f, 0f, 0f);
        }
        else if (Input.GetKeyDown(KeyCode.Space))
        {
            // Physics.gravity = new Vector3(0f, -0.5f, Mathf.Sqrt(3) / 2) * 9.81f;
            Physics.gravity = new Vector3(0f, 0, 1f) * 9.81f;
        }
    }
}
