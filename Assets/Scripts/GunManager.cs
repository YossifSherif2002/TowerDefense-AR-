using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GunManager : MonoBehaviour
{
    [HideInInspector] public GameObject gun;

    [SerializeField] private Image gun_rect;
    [SerializeField] private TowerSpawn towerSpawn;
    [SerializeField] private Aiming aimingManager;
    [SerializeField] private WaveManager waveManager;
    [SerializeField] private List<GameObject> guns_list;

    public Shooting currentGun;

    private int currentGunIndex = -1;

    void Start()
    {
        gun_rect.enabled = false;


        foreach (GameObject g in guns_list)
        {
            g.SetActive(false);
        }
    }
    bool GunAppeared = false;
    void Update()
    {
        if (towerSpawn.isSpwaned)
        {
            gun_rect.enabled = true;
            aimingManager.onscreen_rectie.SetActive(false);
            aimingManager.rectile.SetActive(false);
            if (!GunAppeared)
            {
                SelectGun(0);
                GunAppeared = true;
            }
        }
    }

    void SelectGun(int index)
    {

        if (gun != null)
        {
            gun.SetActive(false);
        }

        gun = guns_list[index];
        gun.SetActive(true);
        currentGun = gun.GetComponent<Shooting>();

        currentGunIndex = index;
    }

    public void ReloadButton()
    {
        currentGun.Reload();
    }

    public void CheckWaves()
    {
        if ((currentGunIndex + 1) > guns_list.Count - 1)
        {
            return;
        }
        else
        {
            Destroy(guns_list[currentGunIndex]);
            SelectGun(currentGunIndex + 1);
        }
    }





}
