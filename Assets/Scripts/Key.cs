using UnityEngine;

public class Key : MonoBehaviour
{
    public bool hasKey = false;
    public Animator doorL;
    public Animator doorR;
    public AudioSource doorOpening;
    public GameObject keyHud;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        doorOpening = GameObject.Find("AudioDoor").GetComponent<AudioSource>();
        doorL = GameObject.Find("Door1").GetComponent<Animator>();
        doorR = GameObject.Find("Door2").GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (hasKey)
        {
            keyHud.SetActive(true);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Key"))
        {
            Destroy(other.gameObject);
            hasKey = true;
        }

        if (other.gameObject.CompareTag("KeyDetector") && hasKey)
        {
            Destroy(other.gameObject);
            doorL.SetTrigger("MoveDoorL");
            doorR.SetTrigger("MoveDoorR");
            doorOpening.Play();
            doorOpening.Play();
        }
    }


}
