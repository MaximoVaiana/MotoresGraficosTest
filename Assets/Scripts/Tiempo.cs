using TMPro;
using UnityEngine;

public class Tiempo : MonoBehaviour
{
    public TextMeshProUGUI btText;
    public int bestTime;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        bestTime = PlayerPrefs.GetInt("BT");
        if (bestTime == 0)
        {
            btText.text = "Mejor tiempo: - ";
        }
        else
        {
            btText.text = "Mejor tiempo: " + bestTime.ToString();
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
