using UnityEngine;

public class EnemyBehaviour : MonoBehaviour
{

    private float distance_to_target;

    public float enemy_speed;
    public int enemy_damage;
    public int enemy_power;
    private void Start()
    {
        if (MiddleMan.Instance.TowerSpawn.tower != null)
        {
            this.transform.LookAt(MiddleMan.Instance.TowerSpawn.tower.transform);
        }
    }
    private void Update()
    {

        if (MiddleMan.Instance.TowerSpawn.tower != null)
        {
            distance_to_target = Vector3.Distance(MiddleMan.Instance.TowerSpawn.tower.transform.position, this.transform.position);
            if (distance_to_target >= 0.4f )
            {
                this.transform.position = Vector3.MoveTowards(this.transform.position, MiddleMan.Instance.TowerSpawn.tower.transform.position, enemy_speed * Time.deltaTime);
            }
            else
            if (distance_to_target <= 0.4f)
            {
                this.GetComponent<Animator>().SetBool("IsAttacking", true);
                this.transform.position = MiddleMan.Instance.TowerSpawn.tower.transform.position + (this.transform.position - MiddleMan.Instance.TowerSpawn.tower.transform.position).normalized * 0.4f;
            }
        }
    }


}
