using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ForeverMoving : MonoBehaviour
{
    public float speed = 1;

    Rigidbody2D rbody;


    void Start()
    {
        rbody = GetComponent<Rigidbody2D>();
        rbody.gravityScale = 0;   // 중력 0, 충돌 회전 X
        rbody.constraints = RigidbodyConstraints2D.FreezeRotation;
    }

    void FixedUpdate()
    {
        rbody.velocity = new Vector2(speed, 1);   // 수평 이동
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        speed = -speed;  // 방향 반전

        this.GetComponent<SpriteRenderer>().flipX = (speed < 0);
    }
}
