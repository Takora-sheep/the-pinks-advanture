using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static AllControl;
using UnityEngine.SceneManagement; // 加這行

public class item_collector : MonoBehaviour
{
    int cherries = GameManager.Instance.score;

    [SerializeField] private Text cherriesText;
    [SerializeField] private AudioSource collectSoundEffect;

    private void Start()
    {
        cherries = GameManager.Instance.score;
        cherriesText.text = "Cherries:" + cherries; 

        // 紀錄這關的起始分數（只記一次）
        string currentScene = SceneManager.GetActiveScene().name;
        if (!GameManager.Instance.levelStartScores.ContainsKey(currentScene))
        {
            GameManager.Instance.levelStartScores[currentScene] = cherries;
        }
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Cherry"))
        {
            collectSoundEffect.Play();
            Destroy(collision.gameObject);
            cherries++;
            cherriesText.text = "Cherries:" + cherries;

            GameManager.Instance.score = cherries;
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created

}
