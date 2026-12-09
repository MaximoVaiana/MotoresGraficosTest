using UnityEngine;
using TMPro;

public class Timer : MonoBehaviour
{
    private int seconds = 0;
    public TextMeshProUGUI timeText;
    public TextMeshProUGUI finalTime;
    public TextMeshProUGUI nuevoRecord;
    public int bestTime;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InvokeRepeating(nameof(Tiempo), 1f, 1f);
    }

    // Update is called once per frame
    void Update()
    {
        timeText.text = "Tiempo: " + seconds.ToString();
    }

    void Tiempo()
    {
        seconds++;
    }

    public void TiempoFinal()
    {
        bestTime = PlayerPrefs.GetInt("BT");
        finalTime.text = "Tiempo: " + seconds.ToString();

        if (seconds < bestTime || bestTime == 0)
        {
            PlayerPrefs.SetInt("BT", seconds);
            nuevoRecord.text = ("¡NUEVO RÉCORD!");
        }
    }
}
