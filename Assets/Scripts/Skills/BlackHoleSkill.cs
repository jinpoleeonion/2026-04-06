
using UnityEngine;

public class BlackHoleSkill : MonoBehaviour
{
    public float pullRadius = 1f;
    public float pullSpeed = 5f;



    void Start()
    {
        Destroy(gameObject, 4f);
    }


    void Update()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, pullRadius);

        foreach (Collider2D col in colliders)
        {

            if (col.CompareTag("Enemy") || col.CompareTag("EnemyBullet"))

                col.transform.position = Vector3.MoveTowards(col.transform.position, transform.position, pullSpeed * Time.deltaTime);

        }
    }
}
