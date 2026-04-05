using System.Collections;
using System.Collections.Generic;
//using UnityEditor.Callbacks;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class Enemy1 : MonoBehaviour
{
    public GameObject prifabbullet; // 총알 적용공간
    GameObject target;

    public float nextFireTime;
    public float fireRate = 2f;
    public float rotatespeed;
    public float speed;


    public Transform firePoint; // 총알 발사 위치


    public float a;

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

    void Shoot() // 어디서 소환할거지?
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
            if(script != null)
            {
                script.isHoming = true;
                script.speed =  3f;
                script.rotationspeed = 150f;
            }
            yield return new WaitForSeconds(0.5f);
        }
    }




    //transform.Translate(Vector3.right * speed * Time.deltaTime); // 이동한다
    // 프리팹 총알을 현재 적 위치에서 복사하며 발사하것다! 으잉?

} // Class //
