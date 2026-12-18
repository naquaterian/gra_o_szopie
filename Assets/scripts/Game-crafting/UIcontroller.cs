using UnityEngine;

public class UIController : MonoBehaviour
{
    [SerializeField] private GameObject craftingPanel;

    private void Start()
    {
        craftingPanel.SetActive(false);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            craftingPanel.SetActive(!craftingPanel.activeSelf);
        }
    }
}
