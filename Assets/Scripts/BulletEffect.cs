using UnityEngine;


public class BulletEffect : MonoBehaviour
{
    [SerializeField] private int bullet_damage;
    [SerializeField] private ParticleSystem bullet_effect;

    private void Start()
    {
        Destroy(this.gameObject, 2.5f);
    }

    private void OnCollisionEnter(Collision collision)
    {
        Debug.Log(collision.gameObject.name);
        if (collision.gameObject.CompareTag("Enemy"))
        {
            collision.gameObject.GetComponent<EnemyHealth>().TakeDamage(bullet_damage);
            Destroy(this.gameObject);
        }
        else if (collision.gameObject.CompareTag("Floor"))
        {
            Instantiate(bullet_effect, collision.contacts[0].point, Quaternion.identity);
            Destroy(this.gameObject);
        }
        else if (collision.gameObject.CompareTag("Head"))
        {
            collision.gameObject.GetComponent<EnemyHealth>().TakeDamage(bullet_damage * 10);
        }

        else
            Destroy(this.gameObject);
    }
}
