using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ReciveDamage : MonoBehaviour
{
    public int health = 30;
    public int maxHealth = 30;
    public TextMeshProUGUI healthText;
    public Image healthBar; 
    public EnemyNavigation enemyNavigation;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        enemyNavigation = GetComponent<EnemyNavigation>();
    }

    // Update is called once per frame
    void Update()
    {
        if (health <= 0)
        {
            enemyNavigation.Die();
        }

        healthText.text = health.ToString();
        healthBar.fillAmount = (float)health / maxHealth;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Projectile"))
        {
            Destroy(collision.gameObject);
            health -= 10;

            Vector3 direccion = (transform.position - collision.transform.position).normalized;
            StartCoroutine(enemyNavigation.Knockback(direccion));
        }

        if (collision.gameObject.CompareTag("Projectile2"))
        {
            Destroy(collision.gameObject);
            health -= 50;

        }

        if (collision.gameObject.CompareTag("Player"))
        {
            enemyNavigation.Die();
        }
    }
}
