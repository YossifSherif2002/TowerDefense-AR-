using UnityEngine;

public class MiddleMan : MonoBehaviour
{
    #region singleton
    public static MiddleMan Instance;
    private void Awake()
    {
        if (Instance == null)
            Instance = this;
    }
    #endregion

    public ScoreHandler ScoreHandler;
    public SaveandLoad saveandLoad;
    public WaveManager waveManager;
    public Aiming Aiming;
    public TowerSpawn TowerSpawn;
    public GameState GameState;
}
