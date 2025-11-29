using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.ARFoundation;

public class TowerSpawn : MonoBehaviour
{
    public InputActionReference TouchClick;
   
    [SerializeField] private ParticleSystem magic_circle_prefab;
    [SerializeField] private GameObject tower_prefab;
    [SerializeField] private Aiming aim_manager;
    [SerializeField] private ARPlaneManager planeManager;

    [HideInInspector] public bool isSpwaned = false;
    [HideInInspector] public GameObject tower;

   
    private void Start()
    {
        TouchClick.action.performed += Click;
    }

    void Click(InputAction.CallbackContext ctx)
    {
        if(planeManager.trackables.count > 0 && aim_manager.IsHit())
        {

            if (!isSpwaned && aim_manager != null && aim_manager.rectile != null)
            {
                Vector3 pos = aim_manager.rectile.transform.position;
                tower = Instantiate(tower_prefab, pos, Quaternion.identity);
                Instantiate(magic_circle_prefab, tower.transform.position, Quaternion.identity);
                isSpwaned = true;
                Close();
                foreach (var plane in planeManager.trackables)
                {
                    plane.gameObject.GetComponent<LineRenderer>().enabled = false;
                    plane.gameObject.GetComponent<MeshRenderer>().enabled = false;
                    plane.gameObject.GetComponent<ARPlaneMeshVisualizer>().enabled = false;
                }

            }
        }
    }

    
    private void Close()
    {
        aim_manager.onscreen_rectie.SetActive(false);
        aim_manager.rectile.SetActive(false);
    }

    void PlaneInvisible()
    {
        foreach(var plane in planeManager.trackables)
        {
            plane.gameObject.GetComponent<LineRenderer>().widthMultiplier = 0;
        }
    }
}
