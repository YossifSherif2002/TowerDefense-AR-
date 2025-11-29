using System.IO;
using UnityEngine;
using TMPro;
public class SaveandLoad : MonoBehaviour
{
    [SerializeField] private ScoreHandler scoreHandler; 
    [SerializeField] private TextMeshProUGUI highscoreText;


    private void Start()
    {
        LoadHighScore();
    }



    public void Save()
    {
        SaveObject saveObject = new SaveObject();
        saveObject.highscore = scoreHandler.highscore;
        string json = JsonUtility.ToJson(saveObject);
        File.WriteAllText(Application.persistentDataPath + "/Save", json);
    }

   
    public void LoadHighScore()
    {
        if (File.Exists(Application.persistentDataPath + "/Save"))
        {
            string json = File.ReadAllText(Application.persistentDataPath + "/Save");
            SaveObject loadedSave = JsonUtility.FromJson<SaveObject>(json);
            scoreHandler.highscore = loadedSave.highscore; 

            
            highscoreText.text = "High Score: " + scoreHandler.highscore.ToString();
        }
        else
        {
            highscoreText.text = "High Score: 0"; 
        }
    }

    
    [System.Serializable]
    class SaveObject
    {
        public int highscore;
    }
}
