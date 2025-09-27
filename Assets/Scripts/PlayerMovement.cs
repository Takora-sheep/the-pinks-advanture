using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Tilemaps;

public class PlayerMovement : MonoBehaviour
{

    private Rigidbody2D rb;
    private BoxCollider2D coll;
    private SpriteRenderer sprite;
    private Animator anim;

    [SerializeField] private LayerMask jumpableGround;

    private float dirX = 0f;
    [SerializeField] private float moveSpeed = 14f;
    [SerializeField] private float jumpForce = 14f;


    private enum MovementState {idle, running, jumping, falling}

    [SerializeField] private AudioSource jumpSoundEffect;

    private float originalJumpForce;
    private bool jumpBoosted = false;

    private bool isOnTube;
    private GameObject currentTube = null;
    [SerializeField] private float pipeFallDelay = 1f;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {


        rb = GetComponent<Rigidbody2D>();
        coll = GetComponent<BoxCollider2D>();
        sprite = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();

        originalJumpForce = jumpForce;

    }

    // Update is called once per frame
    private void Update()
    {
        dirX = Input.GetAxisRaw("Horizontal");
        rb.linearVelocity = new Vector2(dirX * moveSpeed, rb.linearVelocityY);

        if(Input.GetButtonDown("Jump") && IsGrounded())
        {
            jumpSoundEffect.Play();
            rb.linearVelocity = new Vector2(rb.linearVelocityX, jumpForce);
        }

        // 下鍵進水管（你已說已設定為 Horizontal 的話，這裡我們用 Input.GetAxisRaw）
        if (isOnTube && Input.GetAxisRaw("Vertical") < 0)
        {
            EnterTube();
        }


        UpdateAnimationState();
    }

    
    private void UpdateAnimationState(){

        MovementState state;

        if(dirX > 0f){
            state = MovementState.running;
            sprite.flipX = false; 
        }

        else if(dirX < 0f){
            state = MovementState.running;
            sprite.flipX = true;
        }

        else{
            state = MovementState.idle;
        }

        if(rb.linearVelocityY > .1f){
            state = MovementState.jumping;
        }
        else if(rb.linearVelocityY < -.1f){
            state = MovementState.falling;
        }

        anim.SetInteger("state", (int)state);

    }

    private bool IsGrounded()
    {
        return Physics2D.BoxCast(coll.bounds.center, coll.bounds.size, 0f, Vector2.down, .1f, jumpableGround);
    }

    private void EnterTube()
    {
        if (currentTube == null) return;


        rb.bodyType = RigidbodyType2D.Static;

        // 取得水管碰撞器
        Collider2D tubeCollider = currentTube.GetComponent<Collider2D>();
        if (tubeCollider != null)
            tubeCollider.enabled = false; // 暫時禁用水管碰撞

        // 讓角色掉到水管後方
        sprite.sortingOrder = -1;

        // 等待後復原
        StartCoroutine(DelayedDieAndRecover(tubeCollider));
        
    }


    private IEnumerator DelayedDieAndRecover(Collider2D tubeCollider)
    {
        yield return new WaitForSeconds(0.8f);

        PlayerLife life = GetComponent<PlayerLife>();
        if (life != null)
        {
            life.TriggerDelayedDeath(0f); // 立刻死亡
        }

        yield return new WaitForSeconds(0.8f); // 死亡動畫時間

        if (tubeCollider != null)
            tubeCollider.enabled = true;

        sprite.sortingOrder = 0;

        rb.bodyType = RigidbodyType2D.Dynamic;
    }



    private void OnTriggerEnter2D(Collider2D collision)
    {


        if (collision.gameObject.CompareTag("Tube"))
        {
            isOnTube = true;
            currentTube = collision.gameObject;
        }

        if (collision.gameObject.CompareTag("Fan") && !jumpBoosted)
        {
            BoostJump();

        }

        if (collision.gameObject.CompareTag("GoodFan") && !jumpBoosted)
        {
            BoostJumpNice();

        }

        if (collision.gameObject.CompareTag("SusPlatform"))
        {
            Rigidbody2D trapRb = collision.gameObject.GetComponent<Rigidbody2D>();
            if (trapRb != null && trapRb.bodyType == RigidbodyType2D.Static)
            {
                trapRb.bodyType = RigidbodyType2D.Dynamic;
                trapRb.gravityScale = 1f;  // 確保它會受到重力影響
            }

            PlayerLife life = GetComponent<PlayerLife>();
            if (life != null)
            {
                life.TriggerDelayedDeath(0.5f);  // 延遲 1 秒死亡
            }
        }

    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Tube"))
        {
            isOnTube = false;
            currentTube = null;
        }
    }

    private void BoostJump()
    {
        jumpForce *= 5f;
        jumpBoosted = true;
    }

    private void BoostJumpNice()
    {
        jumpForce *= 1.2f;
        jumpBoosted = true;
    }


    public void ResetJumpForce()
    {
        jumpForce = originalJumpForce;
        jumpBoosted = false;
    }



}


