using UnityEngine;
using UnityEngine.EventSystems;

public class CreatDescription : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public GameObject description;

    public void OnPointerEnter(PointerEventData eventData)
    {
        Debug.Log("Setting active");
        description.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        Debug.Log("Disabling");
        description.SetActive(false);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
