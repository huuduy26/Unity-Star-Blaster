using TMPro;
using UnityEngine;

public class UIGameOver : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI scoreText;

    ScoreKeeper scoreKeeper;

    void Awake()
    {
        scoreKeeper = FindFirstObjectByType<ScoreKeeper>();
        //if (scoreKeeper == null) 
    }

    void Start()
    {
        scoreText.text = "FINAL SCORE:\n" + scoreKeeper.GetCurrentScore().ToString();
    }

}
