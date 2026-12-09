using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Audio;

public class EnemyNavigation : MonoBehaviour
{
    public NavMeshAgent agent;
    public Transform target;
    public Animator enemyAnimator;

    public bool isDead = false;
    public GameObject enemyHealth;
    public bool isBoss = false;
    public GameObject enemy;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        target = GameObject.FindGameObjectWithTag("Player").transform;
        InvokeRepeating("UpdateTarget",1f, 0.2f);
        enemyAnimator = GetComponentInChildren<Animator>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void UpdateTarget()
    {
        agent.destination = target.position;
    } 

    public void Die()
    {
        if (!isDead)
        {
            enemyAnimator.SetTrigger("Die");
            agent.isStopped = true;
            isDead = true;
            Destroy(enemyHealth);
            GetComponent<CapsuleCollider>().enabled = false;
            StartCoroutine(EnemyDespawn());

        }
    }
    IEnumerator EnemyDespawn()
    {
        yield return new WaitForSeconds(4);
        Destroy(enemy);
    }

    public IEnumerator Knockback(Vector3 direccion)
    {
        if (isDead) yield break;
        if (!isBoss)
        {
            float duracion = 0.2f;
            float fuerza = 40f;
            float tiempo = 0f;

            direccion.y = 0;
            direccion.Normalize();

            while (tiempo < duracion && !isDead)
            {
                agent.Move(direccion * fuerza * Time.deltaTime);

                tiempo += Time.deltaTime;

                yield return null;
            }
        }

        if (isBoss)
        {
            float duracion = 0.2f;
            float fuerza = 10f;
            float tiempo = 0f;

            direccion.y = 0;
            direccion.Normalize();

            while (tiempo < duracion && !isDead)
            {
                agent.Move(direccion * fuerza * Time.deltaTime);

                tiempo += Time.deltaTime;

                yield return null;
            }
        }
    }
}
