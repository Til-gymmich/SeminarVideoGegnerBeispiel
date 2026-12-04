using UnityEngine;

public class Weapon : MonoBehaviour
{
    public int damage = 2;
    public float cooldown = 1.0f;
    public float lastAttack = 0.0f;

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (Time.time >= lastAttack + cooldown)
            {
                Playermovement playermovement = collision.gameObject.GetComponent<Playermovement>();
                playermovement.TakeDamage(damage);
                lastAttack = Time.time;
            }
        }
    }
}
