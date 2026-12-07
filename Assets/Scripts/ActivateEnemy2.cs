using UnityEngine;

public class ActivateEnemy2 : MonoBehaviour
{

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            NewEnemySpawn[] spawners = FindObjectsByType<NewEnemySpawn>(FindObjectsSortMode.None);

            foreach (NewEnemySpawn spawner in spawners)
            {
                spawner.Enemy2 = true;
            }
        }
    }
}
