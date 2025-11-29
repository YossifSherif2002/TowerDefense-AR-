using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;


public class ButtonManager : MonoBehaviour
{

    public void Play(int sceneIndex)
    {
        SceneManager.LoadScene(sceneIndex); 
    }

    public void Exit()
    {
        Application.Quit();
    }

   

}
