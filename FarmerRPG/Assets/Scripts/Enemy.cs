using UnityEngine;

public class Enemy : MonoBehaviour
{
    public int health = 100;
    public int damage = 10;
    public float range = 1f;
    public float cooldown = 1f;

    public Transform player;

    private float lastAttackTime;

    void Update()
    {
        if (player == null) return;

        float distance = Vector3.Distance(transform.position, player.position);

        if (distance <= range)
        {
            if (Time.time >= lastAttackTime + cooldown)
            {
                PlayerManager pm = player.GetComponent<PlayerManager>();

                if (pm != null)
                {
                    pm.TakeDamage(damage);
                }

                lastAttackTime = Time.time;
            }
        }
    }

    public void TakeDamage(int amount)
    {
        health -= amount;
        Debug.Log("Enemy HP: " + health);

        if (health <= 0)
        {
            Destroy(gameObject);
        }
    }
}