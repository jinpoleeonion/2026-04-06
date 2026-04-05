using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;


public class Enemy : MonoBehaviour
{
    public GameObject prifabbullet; // 총알 적용공간
    GameObject target;

    public enum EnemyType { Enemy , Enemy1 , Enemy2 , Enemy3 , Enemy4 }

    public EnemyType enemyType;

    public float nextFireTime;
    public float fireRate = 2f;
    public float rotatespeed;
    public float speed;

    public float a;

    public Transform firePoint; // 총알 발사 위치

    public float avoidDistance = 4f;

    void Awake() // 오브젝트가 생성이 되었을 때 딱 한 번 실행된다. (적이 소환되자마자 한번 실행되는 메서드)
    {
        target = GameObject.FindGameObjectWithTag("Player"); // 이 태그 소유자 잡으러 간다

    }
        void Update()
        {

        Study(); // Enemy 모둠 //

        }  // Update //


   void Study()
    {
        switch (enemyType)
        {
            case EnemyType.Enemy:


                if (target == null) return;


                a += Time.deltaTime;


                transform.right = target.transform.position - transform.position;
                transform.Translate(Vector3.right * speed * Time.deltaTime); // 이동한다

                if (a >= nextFireTime) // 2초가 넘으면 
                {
                    ShootEnemy(); // 발사 !!!!!
                    nextFireTime = a + fireRate; // 이후 값은 계속 저장
                                                 // 그래야 2초마다 발사가능 (if 조건에 맞춰서 발사하기 때문)
                }
                    break;

            case EnemyType.Enemy1:

                if (target == null) return;


                a += Time.deltaTime;


                transform.right = target.transform.position - transform.position;
                transform.Translate(Vector3.right * speed * Time.deltaTime); // 이동한다

                if (a >= nextFireTime) // 2초가 넘으면 
                {
                ShootEnemy1();
                     // 발사 !!!!!
                    nextFireTime = a + fireRate; // 이후 값은 계속 저장
                                                 // 그래야 2초마다 발사가능 (if 조건에 맞춰서 발사하기 때문)
                }

                    break;

            case EnemyType.Enemy2:

                if (target == null) return;


                a += Time.deltaTime;


                transform.right = target.transform.position - transform.position;
                transform.Translate(Vector3.right * speed * Time.deltaTime); // 이동한다

                if (a >= nextFireTime) // 2초가 넘으면 
                {
                    ShootEnemy2();
                    // 발사 !!!!!
                    nextFireTime = a + fireRate; // 이후 값은 계속 저장
                                                 // 그래야 2초마다 발사가능 (if 조건에 맞춰서 발사하기 때문)

                }
                    break;

            case EnemyType.Enemy3:

                float distance = Vector2.Distance(transform.position, target.transform.position);
                Vector2 direction = target.transform.position - transform.position; // 타겟과 나의 위치 차이

                transform.right = Vector3.Slerp(transform.right, direction, rotatespeed * Time.deltaTime);

                if (distance < avoidDistance)
                {
                    // 뒤로 후진 (-Vector3.right)
                    Vector2 fleePosition = (Vector2)transform.position - direction.normalized;
                    transform.position = Vector2.MoveTowards(transform.position, fleePosition, speed * Time.deltaTime);
                    //transform.Translate(Vector3.left * speed * Time.deltaTime);
                }
                else
                {
                    // 앞으로 전진
                    //transform.Translate(Vector3.right * speed * Time.deltaTime);
                    transform.position = Vector2.MoveTowards(transform.position, target.transform.position, speed * Time.deltaTime);
                }

                // 이동한다

                if (a >= nextFireTime) // 2초가 넘으면 
                {
                    ShootEnemy3(); // 발사 !!!!!
                    nextFireTime = a + fireRate; // 이후 값은 계속 저장
                                                 // 그래야 2초마다 발사가능 (if 조건에 맞춰서 발사하기 때문)
                }


        
            break;

            case EnemyType.Enemy4:

                if (target == null) return;

                a += Time.deltaTime;

                transform.right = target.transform.position - transform.position;
                transform.Translate(Vector3.right * speed * Time.deltaTime); // 이동한다


                if (a >= nextFireTime) // 2초가 넘으면 
                {
                    ShootEnemy4(); // 발사 !!!!!
                    nextFireTime = a + fireRate; // 이후 값은 계속 저장
                                                 // 그래야 2초마다 발사가능 (if 조건에 맞춰서 발사하기 때문)
                }
                break;
        }
    }
    void ShootEnemy() // 어디서 소환할거지?
    {
        if (prifabbullet != null && firePoint != null) // 총알이 있고 발사 위치가 있다면
        {
            GameObject bullet = Instantiate(prifabbullet, firePoint.position, firePoint.rotation);
            EnemyBullet script = bullet.GetComponent<EnemyBullet>();
            if (script != null)
            {
                script.isHoming = true;
            }
        }
    }


    void ShootEnemy1() // 어디서 소환할거지?
    {
        StartCoroutine(FireBurst());
        // 형식을 반환하는 코루틴 함수를 실행하는 메서드
        // 일반 함수와 다르게 실행을 잠시 멈추고 특정 시간이나 다름 프레임에 코드를 이어 실행가능
        // ep) 시간지연 , 애니메이션 연출 , 비동기 작업
    }

    IEnumerator FireBurst()
    {
        for (int i = 0; i < 3; i++)
        {
            GameObject bullet = Instantiate(prifabbullet, firePoint.position, firePoint.rotation);
            EnemyBullet script = bullet.GetComponent<EnemyBullet>();
            if (script != null)
            {
                script.isHoming = true;
                script.speed = 3f;
                script.rotationspeed = 150f;
            }
            yield return new WaitForSeconds(0.5f);
        }
    }

    void ShootEnemy2()
    {
        // 총알 사이의 세로 간격 (원하는 만큼 숫자를 조절하세요)
        float spacing = 0.8f;

        // -2, -1, 0, 1, 2 순서대로 돌면서 총 5개의 총알 생성
        for (int i = -2; i <= 2; i++)
        {
            // [핵심] 적의 위쪽 방향(transform.up)으로 간격을 계산합니다.
            // i가 -2이면 아래로 1만큼, 0이면 정중앙, 2이면 위로 1만큼 위치가 잡힙니다.
            Vector3 verticalOffset = transform.up * (i * spacing);
            Vector3 spawnPosition = firePoint.position + verticalOffset;

            // 회전값은 적이 바라보는 방향(transform.rotation) 그대로 설정해서 평행하게 날아가게 합니다.
            GameObject bullet = Instantiate(prifabbullet, spawnPosition, transform.rotation);

            EnemyBullet script = bullet.GetComponent<EnemyBullet>();
            if (script != null)
            {

                script.isHoming = true;      // 유도 기능을 켭니다.
                script.speed = 2.0f;        // 발사 속도
                script.rotationspeed = 15f;  // 유도 회전 속도 (낮을수록 천천히 꺾임)

            }

        }
    }

    void ShootEnemy3() // 어디서 소환할거지?
    {
        if (firePoint == null || prifabbullet == null) return;

        GameObject bullet = Instantiate(prifabbullet, firePoint.position, firePoint.rotation);
        Vector2 dirToplayer = (target.transform.position - firePoint.position).normalized;

        EnemyBullet script = bullet.GetComponent<EnemyBullet>();

        bullet.transform.right = dirToplayer;
        if (script != null)
        {
            script.isHoming = false; // 직선!
            script.speed = 8f;      // 빠름!
        }


    }
    //transform.Translate(Vector3.right * speed * Time.deltaTime); // 이동한다
    // 프리팹 총알을 현재 적 위치에서 복사하며 발사하것다! 으잉?
    // 일반 적 스크립트 내부 (예: Enemy.cs)
    void ShootEnemy4()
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

    } // Class //
