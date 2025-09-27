using UnityEngine;

public class RunTimer : MonoBehaviour
{
    public static RunTimer Instance;

    private float timeElapsed = 0f;
    private bool isTiming = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Update()
    {
        if (isTiming)
            timeElapsed += Time.deltaTime;
    }

    public void StartTimer() => isTiming = true;
    public void StopTimer() => isTiming = false;
    public void ResetTimer() => timeElapsed = 0f;
    public float GetFinalTime() => timeElapsed;
}
