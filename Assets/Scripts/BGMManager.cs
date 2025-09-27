using UnityEngine;
using UnityEngine.SceneManagement;

public class BGMManager : MonoBehaviour
{
    public AudioSource audioSource;

    public AudioClip EndBGM;
    public AudioClip level1BGM;
    public AudioClip level2BGM;
    public AudioClip level3BGM;
    public AudioClip StartBGM;



    private static BGMManager instance;
    private string currentSceneName = "";

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); // 保留自己
            SceneManager.sceneLoaded += OnSceneLoaded; // 訂閱場景載入事件
        }
        else
        {
            Destroy(gameObject); // 避免重複
        }
    }

    void Start()
    {
        // 初始化第一次場景進入時的 BGM
        currentSceneName = SceneManager.GetActiveScene().name;
        PlayBGMForScene(currentSceneName);
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name != currentSceneName)
        {
            currentSceneName = scene.name;
            PlayBGMForScene(currentSceneName);
        }
        // 若是 reload 相同場景（死亡），就什麼都不做
    }

    void PlayBGMForScene(string sceneName)
    {
        AudioClip clipToPlay = StartBGM;

        switch (sceneName)
        {
            case "End":
                clipToPlay = EndBGM;
                break;
            case "Level1":
                clipToPlay = level1BGM;
                break;
            case "Level2":
                clipToPlay = level2BGM;
                break;
            case "Level3":
                clipToPlay = level3BGM;
                break;
            // 可自行加入更多場景
        }

        if (audioSource.clip != clipToPlay)
        {
            audioSource.clip = clipToPlay;
            audioSource.Play();
        }
    }
}
