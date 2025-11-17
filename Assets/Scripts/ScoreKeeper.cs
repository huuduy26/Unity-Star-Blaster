using UnityEngine;

public class ScoreKeeper : MonoBehaviour
{
    //static ScoreKeeper scoreKeeperInstance;

    int currentScore;

    static ScoreKeeper instance;

    void Awake() {
        ManagerSingleton();
    }

    void ManagerSingleton()
    {
        //int instanceCount = FindObjectsByType<AudioManager>(FindObjectsSortMode.None).Length;
        //if (instanceCount > 1)
        if (instance != null)
        {
            gameObject.SetActive(false); // de cho chac, lo chua kip destroy cai co thg khac nhay vao
            Destroy(gameObject);
        }
        else
        {
            instance = this; // this o day la nguyen cai AudioManager.cs
            DontDestroyOnLoad(gameObject);
        }
    }

    public int GetCurrentScore()
    {
        return currentScore;
    }

    public void AddScore(int plusScore)
    {
        currentScore += plusScore;
        currentScore = Mathf.Clamp(currentScore, 0, int.MaxValue);
        //Debug.Log(currentScore);
    }

    public void ResetScore()
    {
        currentScore = 0;
    }
}
