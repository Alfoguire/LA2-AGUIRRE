using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float lifeTime = 3f;

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            Enemy enemy = other.GetComponent<Enemy>();
            if (enemy != null)
            {
                GameManager.Instance.AddScore(enemy.points);
            }

            Destroy(other.gameObject); // destroy enemy
            Destroy(gameObject);       // destroy bullet
        }
    }
}
