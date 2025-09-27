using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Finish : MonoBehaviour
{
    private AudioSource finishSound;

    private bool levelCompleted = false;

    private void Start()
    {
        finishSound = GetComponent<AudioSource>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        
        if (collision.gameObject.name == "Player" && !levelCompleted)
        {
            string currentScene = SceneManager.GetActiveScene().name;
            int startScore = 0;

            // 如果該關卡有記錄起始分數
            if (AllControl.GameManager.Instance.levelStartScores.ContainsKey(currentScene))
            {
                startScore = AllControl.GameManager.Instance.levelStartScores[currentScene];
            }

            int cherriesCollectedThisLevel = AllControl.GameManager.Instance.score - startScore;

            if (cherriesCollectedThisLevel < 3)
            {
                Debug.Log("本關還沒吃滿 3 顆 Cherry，不能通關！");
                return;
            }

            // ✅ 還原跳躍力（刪除 ResetGravity，改為 ResetJumpForce）
            collision.GetComponent<PlayerMovement>()?.ResetJumpForce();

            finishSound.Play();
            levelCompleted = true;
            Invoke("CompleteLevel", 1f);
        }
    }

    private void CompleteLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
}

