using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private Slider health_bar;
    [SerializeField] private TextMeshProUGUI health_percentage_txt;
    [SerializeField] private PopUpController PopUpController;
      
    [HideInInspector] public bool isdead = false;
    
    
    public int health;

    private Animator enemy_anim;
    private float max_health;
    private float health_percentage;
    private Vector3 offset = new Vector3(0, 0.7f, 0);
    private void Start()
    {
        enemy_anim = GetComponent<Animator>();
        health_bar.value = health;
        max_health = health;
        health_percentage = (health / max_health) * 100;
        health_bar.value = health_percentage;
        health_percentage_txt.text = health_percentage + "%";
    }



    public void TakeDamage(int damage)
    {
        health -= damage;

        health_percentage = (health/ max_health) * 100;
        health_bar.value = health_percentage;
        health_percentage_txt.text = health_bar.value + "%";

        PopUpController.ShowPopUp((transform.position + offset), damage);
        if (health <= 0)
        {
            health = 0;
            isdead = true;
            enemy_anim.SetBool("IsDead", isdead);
            MiddleMan.Instance.ScoreHandler.AddScore();

            Destroy(this.gameObject,3.5f);
        }

    }


}
