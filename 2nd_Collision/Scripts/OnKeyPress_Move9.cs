using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OnKeyPress_Move9 : MonoBehaviour
{
    public float speed = 20;

    float vx = 0;

    void Update()
    {
        vx = 0;

        if (Input.GetKey("right"))
        {
            vx = speed;
        }

        if (Input.GetKey("left"))
        {
            vx = -speed;
        }
    }


    void FixedUpdate()
    {
        // 이동한다
        this.transform.Translate(vx / 50, 0, 0);
    }
}
