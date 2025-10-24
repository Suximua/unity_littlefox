using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using FMOD.Studio;
using UnityEngine.Tilemaps;

public class PlayerController : MonoBehaviour
{
    private Rigidbody2D rb;
    private Animator anim;
    public Collider2D coll;
    public float speed;
    public float jumpforce;
    public LayerMask ground;
    public Tilemap Grass;
    public Tilemap Wood;
    public Tilemap Stone;
    public string groundParamName = "GroundType"; // FMOD参数名

    public int cherry;
    public Text CherryNum;
    private bool isHurt;//默认为false

    private float stepTimer = 0f;
    private float stepInterval = 0.3f; // 每0.3秒允许播放一次脚步声


    //audio
    private EventInstance playerSteps;

    int GetGroundType()
    {
        Vector3 footPos = transform.position + Vector3.down * 1.5f;
        Vector3Int cellPos = Grass.WorldToCell(footPos);

        bool g = Grass.HasTile(cellPos);
        bool w = Wood.HasTile(cellPos);
        bool s = Stone.HasTile(cellPos);

        Debug.Log($"[Tilemap] cell = {cellPos} Grass={g} Wood={w} Stone={s}");
        //todo 这里正常是0，草地也是0，会导致默认是草地
        if (g) return 0;
        if (w) return 1;
        if (s) return 2;

        return 0;
    }

    void Start()
    {   
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        playerSteps = AudioManager.instance.CreateInstance(FMODEvents.instance.PlayerSteps);
    }

    void FixedUpdate()
    {
        if(!isHurt)
        {
            Movement();
            stepTimer += Time.deltaTime;
        }
        SwitchAnim();

        //UpdateSound();
        
    }

    void Movement()
    {
        float horizontalmove  = Input.GetAxis("Horizontal");
        float facedirection = Input.GetAxisRaw("Horizontal");

        //角色移动
        if (horizontalmove != 0)
        {
            rb.velocity = new Vector2(horizontalmove * speed * Time.deltaTime, rb.velocity.y);
            anim.SetFloat("running", Mathf.Abs(facedirection));
            
            if(coll.IsTouchingLayers(ground) && stepTimer >= stepInterval)
            {
                int g = GetGroundType(); // ← 获取类型
                // 播放脚步之前先设置参数
                playerSteps.setParameterByName("GroundType", g); 
                playerSteps.set3DAttributes(FMODUnity.RuntimeUtils.To3DAttributes(transform.position));
                playerSteps.start();

                stepTimer = 0f;
            }
        }
        
        if (facedirection != 0)
        {
            transform.localScale = new Vector3(facedirection, 1, 1);
        }

        //角色跳跃
        if (Input.GetButtonDown("Jump") && coll.IsTouchingLayers(ground))
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpforce *Time.deltaTime);
            anim.SetBool("jumping", true);
        }


    }
    //切换动画效果
    void SwitchAnim()
    {
        anim.SetBool("idle",false);
        if(rb.velocity.y < 0.1f && !coll.IsTouchingLayers(ground))
        {
            anim.SetBool("falling", true);
        }
        
        if(anim.GetBool("jumping"))
        {
            if(rb.velocity.y<0)
            {
                anim.SetBool("jumping",false);
                anim.SetBool("falling",true);
            }
        }
        else if(isHurt)
        {
            anim.SetBool("hurt",true);
            anim.SetFloat("running",0);    
            if(Mathf.Abs(rb.velocity.x)< 0.1f)
            {
                anim.SetBool("hurt",false);
                anim.SetBool("idle",true);
                isHurt = false;
            }
        }
        
        else if(coll.IsTouchingLayers(ground))
        {
            anim.SetBool("falling",false);
            anim.SetBool("idle",true);
        }

    }

//收集物品
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "Collection")
        {
            Destroy(collision.gameObject);
            AudioManager.instance.PlayOneShot(FMODEvents.instance.CherrySound, this.transform.position);
            cherry += 1;
            CherryNum.text = cherry.ToString();
        }
    }

    //消灭敌人
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Enemy")
        {
            frogmove frog = collision.gameObject.GetComponent<frogmove>();
            if (anim.GetBool("falling"))
            {
                frog.JumpOn();
                rb.velocity = new Vector2(rb.velocity.x, jumpforce * Time.deltaTime);
                anim.SetBool("falling", false);
                anim.SetBool("jumping", true);
            }

            else if (transform.position.x < collision.gameObject.transform.position.x)
            {
                rb.velocity = new Vector2(-10, rb.velocity.y);
                isHurt = true;
            }
            else if (transform.position.x > collision.gameObject.transform.position.x)
            {
                rb.velocity = new Vector2(10, rb.velocity.y);
                isHurt = true;
            }
        }
    }
    
    //音频管理
    /*private void UpdateSound()
    {
        if (rb.velocity.x != 0 && coll.IsTouchingLayers(ground))
        {
            PLAYBACK_STATE playbackState;
            playerSteps.getPlaybackState(out playbackState);
            if (playbackState.Equals(PLAYBACK_STATE.STOPPED))
            {
                playerSteps.start();
            }
        }
        else
        {
            playerSteps.stop(STOP_MODE.ALLOWFADEOUT);
        }
    }*/
       
    }

