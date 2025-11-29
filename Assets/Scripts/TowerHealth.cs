using UnityEngine.UI;
using UnityEngine;
using System;
using TMPro;

public class TowerHealth : MonoBehaviour
{
    [SerializeField] private EnemyBehaviour enemyBehaviour;
    [SerializeField] private Slider health_bar;
    [SerializeField] private TextMeshProUGUI health_percentage_txt;
    [SerializeField] private PopUpController PopUpController;

    
    private Action OnTowerDestroy;
    private int health;
    private float max_health;
    private float health_percentage;
    private Vector3 offset = new Vector3(0, 1 ,0);
    private void Start()
    {
        health = 800;
        max_health = health;
        health_bar.value = health;
        max_health = health;

        health_percentage = (health / max_health) * 100;
        health_bar.value = health_percentage;
        health_percentage_txt.text = health_percentage + "%";

        OnTowerDestroy += MiddleMan.Instance.GameState.Loss;
    }

    public void TowerTakeDamage(int damage)
    {
        health -= damage;

        health_percentage = (health / max_health) * 100;
        health_bar.value = health_percentage;
        health_percentage_txt.text = health_percentage + "%";

        PopUpController.ShowPopUp((transform.position + offset), damage);

        if (health <= 0)
        {
            health = 0;
            OnTowerDestroy.Invoke();
            Destroy(gameObject);
        }
    }

    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Sword"))
        {
            TowerTakeDamage(enemyBehaviour.enemy_damage);
        }
    }

       
}
