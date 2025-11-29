using System.Collections.Generic;
using UnityEngine.Events;
using UnityEngine;
using TMPro;

public class WaveManager : MonoBehaviour
{
    [SerializeField] private List<GameObject> enemy_prefabs = new List<GameObject>();
    [SerializeField] private TextMeshProUGUI wave_no_txt;
    [SerializeField] private UnityEvent OnReachHighWave;
    [SerializeField] private UnityEvent Winning;

    private List<GameObject> spawned_enemy = new List<GameObject>();
    private GameObject bestfit;
    private int wave_no;
    private int max_wave = 16;
    private int wave_power;
    private int enemy_power;
    private float spawn_radius = 8;

    private void Start()
    {
        wave_no = 1;
        wave_power = wave_no * 10;
    }

    private void Update()
    {
        if (MiddleMan.Instance.TowerSpawn.tower != null && spawned_enemy.Count <= 0)
        {
            SpawnWave(wave_no);
            wave_no++;
            wave_power = wave_no * 10;
        }

        RemoveTheDead();
        wave_no_txt.text = "Wave no: " + (wave_no - 1).ToString();
    }

    void SpawnWave(int wave_number)
    {
        if (wave_number <= 0) return;

        int remainingPower = wave_number * 10; 



        for (int i = 0; i < wave_number; i++)
        {
            GameObject selectedEnemy = SelectEnemy(remainingPower, wave_number - i);
            if (selectedEnemy != null)
            {
                SpawnEnemy(selectedEnemy);
                remainingPower -= selectedEnemy.GetComponent<EnemyBehaviour>().enemy_power;
            }
        }
        if (wave_number == 3)
        {
            OnReachHighWave.Invoke();
        }

        else if(wave_number >= 16)
        {
            Winning.Invoke();
        }

    }

    void SpawnEnemy(GameObject selectedEnemy)
    {
        float angle = Random.Range(0f, Mathf.PI * 2);
        float distance = Random.Range(0.3f, 1) * spawn_radius;

        Vector3 spawn_pos = MiddleMan.Instance.TowerSpawn.tower.transform.position +
                            new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle)) * distance;

        GameObject enemy = Instantiate(selectedEnemy, spawn_pos, Quaternion.identity);
        spawned_enemy.Add(enemy);
    }

    void RemoveTheDead()
    {
        for (int i = spawned_enemy.Count - 1; i >= 0; i--)
        {
            if (spawned_enemy[i].GetComponent<EnemyHealth>().isdead)
            {
                spawned_enemy.RemoveAt(i);
            }
        }
    }

    GameObject SelectEnemy(int remainingPower, int enemiesLeft)
    {
        bestfit = null;

        foreach (var enemy in enemy_prefabs)
        {
            enemy_power = enemy.GetComponent<EnemyBehaviour>().enemy_power;

            if (enemy_power <= remainingPower &&
                (remainingPower - enemy_power) >= (enemiesLeft - 1) * enemy_prefabs[0].GetComponent<EnemyBehaviour>().enemy_power)
            {
                bestfit = enemy;
            }
        }

        return bestfit;
    }
}
