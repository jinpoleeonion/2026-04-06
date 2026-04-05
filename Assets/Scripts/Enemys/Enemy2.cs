
using UnityEngine;
using UnityEngine.UI;


public class Enemy2 : MonoBehaviour
{
    public GameObject prifabbullet; // 총알 적용공간
    GameObject target;


    public Image HealthBar;
    public float health = 0;
    public float maxhealth = 60;


    public float nextFireTime;
    public float fireRate = 2f;
    public float rotatespeed;
    public float speed;

    public float alivetime = 0;
    public float hostop;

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
        // 총알 사이의 세로 간격 (원하는 만큼 숫자를 조절하세요)
        float spacing =0.8f;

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

    void OnDestroy()
    {
        if (GameManager.instance != null)
        {
           
        }
    }

    //if (prifabbullet != null && firePoint != null) // 총알이 있고 발사 위치가 있다면
    //{
    //Instantiate(prifabbullet, firePoint.position, firePoint.rotation);
    //}

    //transform.Translate(Vector3.right * speed * Time.deltaTime); // 이동한다
    // 프리팹 총알을 현재 적 위치에서 복사하며 발사하것다! 으잉?

} // Class //
