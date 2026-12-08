using System.Collections;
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

    private IEnumerator MessageTimer()
    {
        popUpText.enabled = true;
        yield return new WaitForSeconds(3f);
        popUpText.enabled = false;
    }
    
    private void ShowMessage()
    {
        StartCoroutine(MessageTimer());
    }
}
