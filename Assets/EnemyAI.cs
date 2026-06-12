using UnityEngine;
using UnityEngine.UI;

public class EnemyAI : MonoBehaviour
{
    public float maxHealth = 100f;
    private float currentHealth;
    public float speed = 4f;
    public float damage = 20f;
    public float attackRange = 2f;
    public float attackCooldown = 1.5f;
    public int scoreValue = 10;
    public Slider healthBar;

    private Transform player;
    private PlayerMovement playerScript;
    private float lastAttackTime;

    void Start()
    {
        currentHealth = maxHealth;
        GameObject pObj = GameObject.FindGameObjectWithTag("Player");
        if (pObj != null)
        {
            player = pObj.transform;
            playerScript = pObj.GetComponent<PlayerMovement>();
        }

        if (healthBar != null)
        {
            healthBar.maxValue = maxHealth;
            healthBar.value = currentHealth;
        }
    }

    void Update()
    {
        if (player == null) return;

        if (healthBar != null && Camera.main != null)
            healthBar.transform.parent.LookAt(healthBar.transform.parent.position + Camera.main.transform.forward);

        // Obliga sa ramana la inaltimea lui, sa nu zboare spre capul tau!
        Vector3 targetPosition = new Vector3(player.position.x, transform.position.y, player.position.z);
        float distance = Vector3.Distance(transform.position, player.position);

        if (distance > attackRange)
        {
            // Merge spre mine, dar ramane lipit de podea
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);
            transform.LookAt(targetPosition);
        }
        else if (Time.time >= lastAttackTime + attackCooldown)
        {
            lastAttackTime = Time.time;
            if (playerScript != null) playerScript.TakeDamage(damage);
        }
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        

        if (currentHealth <= 0)
        {
            // ADAUGA 10 PUNCTE LA SCOR!
            if (GameManager.instance != null) GameManager.instance.AddScore(10);

            Destroy(gameObject); // Inamicul moare/dispare
        }
    }
}