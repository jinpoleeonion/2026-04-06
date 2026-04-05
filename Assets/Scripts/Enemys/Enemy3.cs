using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class Enemy3 : MonoBehaviour
{
    public GameObject prifabbullet; // 총알 적용공간
    GameObject target;

    public float nextFireTime;
    public float fireRate = 2f;
    public float rotatespeed;
    public float avoidDistance = 4f;
    public float speed;

    public float a;

    public Transform firePoint; // 총알 발사 위치

    void Awake() // 오브젝트가 생성이 되었을 때 딱 한 번 실행된다. (적이 소환되자마자 한번 실행되는 메서드)
    {
        target = GameObject.FindGameObjectWithTag("Player"); // 이 태그 소유자 잡으러 간다
    }
        void Update()
        {


        a += Time.deltaTime;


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
            transform.position = Vector2.MoveTowards(transform.position , target.transform.position , speed * Time.deltaTime);
        }  

        // 이동한다

        if (a >= nextFireTime) // 2초가 넘으면 
            {
                Shoot(); // 발사 !!!!!
                nextFireTime = a + fireRate; // 이후 값은 계속 저장
                                                     // 그래야 2초마다 발사가능 (if 조건에 맞춰서 발사하기 때문)
            }

        }  // Update //

    void Shoot() // 어디서 소환할거지?
    {
        if(firePoint == null || prifabbullet == null) return;

        GameObject bullet = Instantiate(prifabbullet, firePoint.position, firePoint.rotation);
        Vector2 dirToplayer = (target.transform.position - firePoint.position).normalized;

        EnemyBullet script = bullet.GetComponent<EnemyBullet>();

        bullet.transform.right = dirToplayer;
        if (script != null)
        {
            script.isHoming = false; // 직선!
            script.speed = 8f;      // 빠름!



            //if (prifabbullet != null && firePoint != null) // 총알이 있고 발사 위치가 있다면
            //{
            //Instantiate(prifabbullet, firePoint.position, firePoint.rotation);
            //}
        }
        //transform.Translate(Vector3.right * speed * Time.deltaTime); // 이동한다
        // 프리팹 총알을 현재 적 위치에서 복사하며 발사하것다! 으잉?
    }

    void OnDestroy()
    {
        if (GameManager.instance != null)
        {
          
        }
    }



} // Class //
