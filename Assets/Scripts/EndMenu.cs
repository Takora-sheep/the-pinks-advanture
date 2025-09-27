using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static AllControl;

public class EndMenu : MonoBehaviour
{
    [SerializeField] private Text finalTimeText;

    private void Start()
    {
        RunTimer.Instance.StopTimer();
        float finalTime = RunTimer.Instance.GetFinalTime();

        int minutes = Mathf.FloorToInt(finalTime / 60f);
        float seconds = finalTime % 60f;

        finalTimeText.text = $"Total time:\n{minutes:00}:{seconds:00.00}";
    
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void ReloadGame()
    {
        RunTimer.Instance.ResetTimer(); // 若你想從頭再計一次
        
        GameManager.Instance.score = 0;
        GameManager.Instance.deathCount = 3;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex - 4);
    }
}
