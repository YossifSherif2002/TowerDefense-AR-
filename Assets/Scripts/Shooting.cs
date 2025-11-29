using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class Shooting : MonoBehaviour
{
    public int gun_capacity = 12;

    [HideInInspector] public int shots_fired;

    [SerializeField] private InputActionReference touch_action;
    [SerializeField] private Transform shooting_pos;
    [SerializeField] private GunManager gun_manager;
    [SerializeField] private ParticleSystem muzzle_effect_prefab;
    [SerializeField] private GameObject bullet_prefab;
    [SerializeField] private TextMeshProUGUI bulletstxt;
    [SerializeField] private float fireRate = 0.5f;
    [SerializeField] private Animator gun_anim;
    [SerializeField] private AudioSource sound;
    [SerializeField] private LineRenderer line;
    [SerializeField] private float animation_time;

    [SerializeField] LayerMask layers;
    private Vector3 screen_center;
    private float animClipLength = 0.20f;
    private List<ARRaycastHit> hits = new List<ARRaycastHit>();
    private Vector3 target_point;
    private float lastShotTime = 0f;

    void Start()
    {
        gun_anim = GetComponent<Animator>();
        screen_center = new Vector3(Screen.width / 2, Screen.height / 2, 0);
        touch_action.action.performed += click;
        bulletstxt.text = (gun_capacity - shots_fired).ToString() + "/" + gun_capacity.ToString();

    }

    void click(InputAction.CallbackContext ctx)
    {

        if (Time.time - lastShotTime < fireRate)
        {
            return;
        }

        if (gun_manager != null && gun_manager.gun.activeInHierarchy && shots_fired < gun_capacity)
        {
            lastShotTime = Time.time;

            Instantiate(muzzle_effect_prefab, shooting_pos.position, shooting_pos.rotation);

            gun_anim.SetBool("IsShooting", true);
            sound.Play();



            if (PerformCenterRaycast(out target_point))
            {
                shots_fired++;
                ShootBullet(target_point);
                if (shots_fired == gun_capacity)
                {
                    shots_fired = 0;
                }

            }

            StartCoroutine(ResetShootAnim());
        }
    }

    private IEnumerator ResetShootAnim()
    {
        yield return new WaitForSeconds(animClipLength);
        gun_anim.SetBool("IsShooting", false);
    }

    private bool PerformCenterRaycast(out Vector3 target_point)
    {
        Ray ray = Camera.main.ScreenPointToRay(screen_center);
        RaycastHit hit;
        if (Physics.Raycast(ray,out hit,100,layers))
        {
            target_point = hit.point; // Use the first hit from ARRaycast

            return true;
        }
        else

            // Fallback: set target_point to a default position
            target_point = Camera.main.ScreenPointToRay(screen_center).GetPoint(10f);
        return true;
    }

    private void ShootBullet(Vector3 target_point)
    {
        var bullet = Instantiate(bullet_prefab, shooting_pos.position, shooting_pos.rotation);
        var bullet_rb = bullet.GetComponent<Rigidbody>();

        // Calculate the shooting direction and apply force to the bullet
        Vector3 shooting_direction = (target_point - shooting_pos.position).normalized;
        bullet_rb.AddForce(shooting_direction * 12f, ForceMode.Impulse);
        bulletstxt.text = (gun_capacity - shots_fired).ToString() + "/" + gun_capacity.ToString();

    }

    public void Reload()
    {
        if (gun_anim != null)
        {
            gun_anim.SetBool("IsReloading", true);
        }


        StartCoroutine(ResetAnim());
    }

    IEnumerator ResetAnim()
    {
        yield return new WaitForSeconds(animation_time);

        if (gun_anim != null)
        {
            gun_anim.SetBool("IsReloading", false);
        }

    }

    public void ReloadEvent()
    {
        shots_fired = 0;
        bulletstxt.text = (gun_capacity - shots_fired).ToString() + "/" + gun_capacity.ToString();

    }
}
