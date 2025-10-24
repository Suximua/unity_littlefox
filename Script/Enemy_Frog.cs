using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FMODUnity;

[RequireComponent(typeof(StudioEventEmitter))]
public class frogmove : MonoBehaviour
{
    private Rigidbody2D rb;
    private Animator Anim;
    private Collider2D Coll;
    public LayerMask Ground;
    public Transform leftpoint, rightpoint;
    public float Speed, JumpForce;
    private float leftx, rightx;
    private bool Faceleft = true;
    public float idleDuration = 2f;
    private float idleTimer;
    private bool canJump = true;
    private StudioEventEmitter emitter;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Anim = GetComponent<Animator>();
        Coll = GetComponent<Collider2D>();

        transform.DetachChildren();
        leftx = leftpoint.position.x;
        rightx = rightpoint.position.x;
        Destroy(leftpoint.gameObject);
        Destroy(rightpoint.gameObject);

        idleTimer = idleDuration;

        emitter = AudioManager.instance.InitializeEventEmitter(FMODEvents.instance.FrogJump, this.gameObject);
        emitter.Play();
    }

    void Update()
    {
        if (canJump)
        {
            Movement();
        }
        SwitchAnim();
        UpdateTimer();
    }

    void Movement()
    {
        if (Faceleft)//面向左侧
        {
            if (Coll.IsTouchingLayers(Ground))
            {
                Anim.SetBool("jumping", true);
                rb.velocity = new Vector2(-Speed, JumpForce);
            }

            if (transform.position.x < leftx)
            {
                transform.localScale = new Vector3(-1, 1, 1);
                Faceleft = false;
            }
        }
        else
        {
            if (Coll.IsTouchingLayers(Ground))
            {
                Anim.SetBool("jumping", true);
                rb.velocity = new Vector2(Speed, JumpForce);
                canJump = false;
            }
            if (transform.position.x > rightx)
            {
                transform.localScale = new Vector3(1, 1, 1);
                Faceleft = true;
            }
        }
    }

    void SwitchAnim()
    {
        if (Anim.GetBool("jumping"))
        {
            if (rb.velocity.y < 0f)
            {
                Anim.SetBool("jumping", false);
                Anim.SetBool("falling", true);
            }
        }
        else if (Anim.GetBool("falling"))
        {
            if (Coll.IsTouchingLayers(Ground) && Mathf.Abs(rb.velocity.y) < 0.01f)
            {
                Anim.SetBool("falling", false);
            }
        }
    }

    void UpdateTimer()
    {
        if (!canJump)
        {
            idleTimer -= Time.deltaTime; // 倒计时
            if (idleTimer <= 0f)
            {
                canJump = true;    // 允许下次跳跃
                idleTimer = idleDuration; // 重置计时器
            }
        }
    }

    void Death()
    {
        Anim.SetTrigger("death");
    }

    public void JumpOn()
    {
        Destroy(gameObject);
        emitter.Stop();
    }
}

