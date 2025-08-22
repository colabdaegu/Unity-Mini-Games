using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public class ShowDown : MonoBehaviour
{
    public string targetObjectName;
    public string hideObjectName;

    GameObject hideObject;

    // Start is called before the first frame update
    void Start()
    {
        hideObject = GameObject.Find(hideObjectName);
        hideObject.SetActive(true);
    }

    // Update is called once per frame
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.name == targetObjectName)
        {
            hideObject.SetActive(false);
        }
    }
}