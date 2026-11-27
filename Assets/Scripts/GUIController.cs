using TMPro;
using UnityEngine;

public class GUIController : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI txtScore;
    [SerializeField] TextMeshProUGUI txtLife;
    [SerializeField] TextMeshProUGUI txtHiScore;

    private void OnGUI()
    {
        txtScore.text = string.Format("{0,3:D3}", GameManager.Score);
        txtLife.text = string.Format("{0,2:D2}", GameManager.Life);
        txtHiScore.text = string.Format("{0,3:D3}", GameManager.HiScore);
    }
}
