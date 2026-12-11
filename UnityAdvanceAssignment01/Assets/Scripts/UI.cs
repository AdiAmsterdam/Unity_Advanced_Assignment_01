using TMPro;
using UnityEngine;

public class UI : MonoBehaviour
{
    [SerializeField] private Companion companion;
    [SerializeField] private TextMeshProUGUI popUpText;
    
    void Start()
    {
        popUpText.enabled = false;
        companion.hasArrived += ShowMessage;
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1))
            popUpText.enabled = false;
    }

    private void OnDestroy()
    {
        if (companion)
            companion.hasArrived -= ShowMessage;
    }
    
    private void ShowMessage()
    {
        popUpText.enabled = true;
    }
}
