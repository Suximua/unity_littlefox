using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FMODUnity;

[RequireComponent(typeof(StudioEventEmitter))]
public class Enemy_eagle : MonoBehaviour
{
    private Rigidbody2D rb;
    private Collider2D coll;
    public Transform top, buttom;
    public float Speed;
    private float TopY, BottomY;
    private bool isUp;
    private StudioEventEmitter emitter;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        coll = GetComponent<Collider2D>();
        TopY = top.position.y;
        BottomY = buttom.position.y;
        Destroy(top.gameObject);
        Destroy(buttom.gameObject);
        emitter = AudioManager.instance.InitializeEventEmitter(FMODEvents.instance.EagelFly, this.gameObject);
        emitter.Play();
    }


    void Update()
    {
        Movement();
    }

    void Movement()
    {
        if (isUp)
        {
            rb.velocity = new Vector2(rb.velocity.x, Speed);
            if (transform.position.y > TopY)
            {
                isUp = false;
            }
        }
        else
        {
            rb.velocity = new Vector2(rb.velocity.x, -Speed);
            if (transform.position.y < BottomY)
            {
                isUp = true;
            }
        }
    }
}
