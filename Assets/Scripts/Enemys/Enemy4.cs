using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.UIElements;
using static UnityEngine.GraphicsBuffer;

public class Enemy4 : MonoBehaviour
{
    public GameObject prifabbullet; // 총알 적용공간
    GameObject target;

    public float nextFireTime;
    public float fireRate = 2f;
    public float rotatespeed;
    public float speed;

    public float a;


    public Transform firePoint; // 총알 발사 위치

    void Awake() // 오브젝트가 생성이 되었을 때 딱 한 번 실행된다. (적이 소환되자마자 한번 실행되는 메서드)
    {
        target = GameObject.FindGameObjectWithTag("Player"); // 이 태그 소유자 잡으러 간다
    }
        void Update()
        {

            

        if (target == null) return;

            a += Time.deltaTime;

        transform.right = target.transform.position - transform.position;
        transform.Translate(Vector3.right * speed * Time.deltaTime); // 이동한다


        if (a >= nextFireTime) // 2초가 넘으면 
            {
                Shoot(); // 발사 !!!!!
                nextFireTime = a + fireRate; // 이후 값은 계속 저장
                                                     // 그래야 2초마다 발사가능 (if 조건에 맞춰서 발사하기 때문)
            }

        }  // Update //

    void Shoot()
    {
        if (prifabbullet != null && firePoint != null && target != null)
        {
            GameObject bomb = Instantiate(prifabbullet, firePoint.position, Quaternion.identity);
            Rigidbody2D rb = bomb.GetComponent<Rigidbody2D>();

            if (rb != null)
            {
                // [수정] 적의 방향과 상관없이, 발사 순간의 '플레이어 위치'를 향하는 방향을 새로 계산합니다.
                Vector2 shootDir = (target.transform.position - firePoint.position).normalized;

                float throwForce = 10f; // 힘을 조금 더 키웠습니다.
                                       // 위쪽 방향(Vector2.up)을 더해 포물선을 만듭니다.
                Vector2 launchVelocity = (shootDir + Vector2.up * 0.5f).normalized * throwForce;

                rb.velocity = launchVelocity;

                Collider2D bulletCollider = bomb.GetComponent<Collider2D>(); // 총알
                Collider2D myCollider = GetComponent<Collider2D>(); // 나
                if (bulletCollider != null && myCollider != null)
                {
                    Physics2D.IgnoreCollision(bulletCollider, myCollider);
                }


            }
        }
    }
    //transform.Translate(Vector3.right * speed * Time.deltaTime); // 이동한다
    // 프리팹 총알을 현재 적 위치에서 복사하며 발사하것다! 으잉?

    void OnDestroy()
    {
        if (GameManager.instance != null)
        {
            
        }
    }



} // Class //
