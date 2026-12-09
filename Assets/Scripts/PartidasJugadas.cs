using TMPro;
using UnityEngine;

public class Partidasjugadas : MonoBehaviour
{
    public TextMeshProUGUI partidas;
    public TextMeshProUGUI victorias;
    public int partidasTotales;
    public int victoriasTotales;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        partidasTotales = PlayerPrefs.GetInt("Partidas");
        partidas.text = ("partidas jugadas: " + partidasTotales.ToString());

        victoriasTotales = PlayerPrefs.GetInt("Victorias");
        victorias.text = ("Victorias: " + victoriasTotales.ToString());

    }

    // Update is called once per frame
    void Update()
    {

    }
}
