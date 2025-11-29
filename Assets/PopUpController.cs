using UnityEngine;
using TMPro;
public class PopUpController : MonoBehaviour
{
    private TextMeshPro popup_txt;
    void Start()
    {
        Destroy(gameObject, 1);
    }

    public void ShowPopUp(Vector3 position, float value)
    {
        GameObject popUpInstance = Instantiate(gameObject, position, Quaternion.identity);
        popup_txt = popUpInstance.GetComponent<TextMeshPro>(); 
        if (popup_txt != null)
        {
            popup_txt.SetText(value.ToString());
        }
    }

    void LateUpdate()
    {
        transform.LookAt(Camera.main.transform.position);   
    }
}
