using UnityEngine;
using UnityEngine.SceneManagement;

public class Play : MonoBehaviour
{
    public Partidasjugadas partidasjugadas;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    public void Jugar()
    {

        SceneManager.LoadScene(1);
        PlayerPrefs.SetInt("Partidas", PlayerPrefs.GetInt("Partidas") + 1);
    }

    public void Tutorial()
    {
        SceneManager.LoadScene(2);
    }

    public void Consejos()
    {
        SceneManager.LoadScene(3);
    }
}