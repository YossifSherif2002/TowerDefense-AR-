using UnityEngine;

public class GameState : MonoBehaviour
{
    [SerializeField] private GameObject lose_screen, winning_screen;


    public void Won()
    {
        winning_screen.SetActive(true);
    }


    public void Loss()
    {
        lose_screen.SetActive(true);
    }

}
