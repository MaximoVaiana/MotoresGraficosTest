using UnityEngine;
using System.Collections;

public class NewEnemySpawn : MonoBehaviour
{
    public GameObject spawnPrefab;
    public Vector3 spawnPosition;

    public float tiempoMinimo = 5f;
    public float tiempoMaximo = 10f;
    public Transform player;
    public float distanceMin = 5;
    public float distanceMax = 20;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spawnPosition = transform.position;
        StartCoroutine(SpawnEnemigos());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator SpawnEnemigos()
    {
        while (true)
        {
            CrearEnemigo();

            float tiempoSpawn = Random.Range(tiempoMinimo, tiempoMaximo);

            yield return new WaitForSeconds(tiempoSpawn);
        }
    }

    void CrearEnemigo()
    {
        float Distance = Vector3.Distance(transform.position, player.position);

        if (Distance >= distanceMin && Distance <= distanceMax)
        {
            Instantiate(spawnPrefab, spawnPosition, Quaternion.identity);
        }
    }
}
