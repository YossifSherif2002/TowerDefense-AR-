using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class Aiming : MonoBehaviour
{
    public GameObject onscreen_rectie;
    public GameObject rectile;

    [SerializeField] private GameObject rectile_prefab;
    [SerializeField] ARRaycastManager raycastmanager;
    

    private List<ARRaycastHit> hits = new List<ARRaycastHit>();

    private Vector2 screenResolution;

    private void Start()
    {
        screenResolution = new Vector2(Screen.width / 2, Screen.height / 2);
        rectile = Instantiate(rectile_prefab);
        rectile.SetActive(false);
    }

    private void Update()
    {
        if (IsHit())
        {
            if (rectile != null)
                OpenSpecifcReticle(rectile);
            rectile.transform.position = hits[0].pose.position;
            rectile.transform.rotation = Quaternion.Euler(90, 0, 0);

        }
        else
        {
            OpenSpecifcReticle(onscreen_rectie.gameObject);
        }
    }


    public void OpenSpecifcReticle(GameObject ret)
    {

        rectile.SetActive(false);
        onscreen_rectie.SetActive(false);

        ret.SetActive(true);
    }

    public bool IsHit() => raycastmanager.Raycast(screenResolution, hits, TrackableType.Planes);

}
