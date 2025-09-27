using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static AllControl;

public class PlayerLife : MonoBehaviour
{
    private Rigidbody2D rb;
    private Animator anim;
    [SerializeField] private AudioSource deathSoundEffect;
    [SerializeField] private Text deathText;
    private bool isDead = false;
    private Vector3 respawnPoint;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

        UpdateDeathUI();

        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(!isDead && collision.gameObject.CompareTag("Trap"))
        {
            deathSoundEffect.Play();
            Die();
        }
    }

    public void TriggerDelayedDeath(float delaySeconds)
    {
        if (!isDead)
        {
            Invoke(nameof(DelayedDeath), delaySeconds);
        }
    }

    private void DelayedDeath()
    {
        if (!isDead)
        {
            deathSoundEffect.Play();
            Die();
        }
    }



    private void Die()
    {
        isDead = true;
        rb.bodyType = RigidbodyType2D.Static;
        anim.SetTrigger("death");

        GameManager.Instance.deathCount--;
        UpdateDeathUI();

        // 加這段：死亡時回到該關卡起始分數
        string currentScene = SceneManager.GetActiveScene().name;
        if (GameManager.Instance.levelStartScores.ContainsKey(currentScene))
        {
            GameManager.Instance.score = GameManager.Instance.levelStartScores[currentScene];
        }

        PlayerMovement moveScript = GetComponent<PlayerMovement>();
        if (moveScript != null)
        {
            moveScript.ResetJumpForce();
        }


        // 等動畫播完後重啟關卡
        Invoke("RestartLevel", 1.5f);

    }

    private void UpdateDeathUI()
    {
        if (deathText != null)
        {
            deathText.text = "Life:" + GameManager.Instance.deathCount;
        }
    }


    private void RestartLevel(){
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // Update is called once per frame
}

