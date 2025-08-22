using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClearScripts : MonoBehaviour
{
    public string showObjectName;
    public string targetObjectName;

    GameObject showObject;

    // Start is called before the first frame update
    void Start()
    {
        showObject = GameObject.Find(showObjectName);
        showObject.SetActive(false);
    }

    // Update is called once per frame

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.name == targetObjectName)
        {
            showObject.SetActive(true);
        }
    }


}