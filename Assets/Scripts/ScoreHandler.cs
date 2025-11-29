using UnityEngine;
using TMPro;
public class ScoreHandler : MonoBehaviour
{
    [HideInInspector] public int score;
    [HideInInspector] public int highscore;


    [SerializeField] private TextMeshProUGUI scoretext;
    [SerializeField] private TextMeshProUGUI highscoretext;
    [SerializeField] private SaveandLoad saveManager;
    

    public void AddScore()
    {
        score++;
        scoretext.text = "SCORE : " + score.ToString();

        if (score > highscore)
        {
            highscore = score;
            saveManager.Save();
            highscoretext.text = "High Score: " + score.ToString();
        }
    }


}
