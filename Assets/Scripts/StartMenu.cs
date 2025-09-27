using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartMenu : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void StartGame()
    {
        RunTimer.Instance.ResetTimer();    // 重設
        RunTimer.Instance.StartTimer();    // 開始計時
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }


}
