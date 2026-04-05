using System.Collections;
using System.Collections.Generic;
using System.Xml.Serialization;
using UnityEngine;
using UnityEngine.UI;

public class BossEnemy : MonoBehaviour
{
    public enum BossBulletType
    {
        Homing = 0,
        NotHoming = 1,
        Boss = 2,
    }

    private BossBulletType _currentBullet;

    GameObject target;
    public GameObject Bossparticle;
    public GameObject BossBullet; // 총알 적용공간
    public GameObject NormalBullet; // 총알 적용공간
    public Transform firePoint; // 총알 발사 위치
    //public GameObject particle;

    public Image hpBar;

    public float health = 0f;
    public float maxHealth = 250f;

    public float nextFireTime = 2;
    public float Timer = 0;

    //public float spinskillcooltime = 10f;

    public float fireRate = 2f;
    public float rotatespeed;
    public float speed;

    public float spiralSpeed = 150f; // 회전 속도 (높을수록 빨리 돎)
    private float currentSpiralAngle = 0f;
    public int attackCounter;

    void Awake() // 오브젝트가 생성이 되었을 때 딱 한 번 실행된다. (적이 소환되자마자 한번 실행되는 메서드)
    {
        target = GameObject.FindGameObjectWithTag("Player"); // 이 태그 소유자 잡으러 간다
        health = maxHealth;
    }

    private void Update()
    {
        if (target == null) return;
        
        Timer += Time.deltaTime;

        Vector2 direction = target.transform.position - transform.position; // 타겟과 나의 위치 차이
        transform.right = Vector3.Slerp(transform.right, direction, rotatespeed * Time.deltaTime);

        if (Timer >= nextFireTime)
        {
            DetermineAttack();
            Timer = 0;
        }

     }

    private void DetermineAttack()
    {
        attackCounter++; // 공격 횟수 증가

        if (attackCounter < 5)
        {
            // 1~4번째 공격: 유도(Homing)와 일반(NotHoming) 중 랜덤
            int range = Random.Range(0, 2); // 0 또는 1
            _currentBullet = (BossBulletType)range;

            if (_currentBullet == BossBulletType.Homing)
                HomingShoot();
            else
                NotHomingShoot();

            Debug.Log($"공격 {attackCounter}회차: 일반 패턴 ({_currentBullet})");
        }
        else
        {
            // 5번째 공격: 무조건 특수 공격
            _currentBullet = BossBulletType.Boss;
            Shoot();

            Debug.Log("공격 5회차: !!!특수 패턴 실행!!!");

            attackCounter = 0; // 5회 종료 후 0으로 초기화하여 사이클 반복
        }
    }

    void HomingShoot() // Enemy
    {
        if (BossBullet != null && firePoint != null) // 총알이 있고 발사 위치가 있다면
        {
            GameObject bullet = Instantiate(NormalBullet, firePoint.position, firePoint.rotation);
            EnemyBullet script = bullet.GetComponent<EnemyBullet>();

            if (script != null)
            {
                script.isHoming = true;
                script.speed = 3f;
            }
        }
    }

    void NotHomingShoot() // Enemy2
    {
        float spacing = 1f;

        // -2, -1, 0, 1, 2 순서대로 돌면서 총 5개의 총알 생성
        for (int i = -2; i <= 2; i++)
        {
            // [핵심] 적의 위쪽 방향(transform.up)으로 간격을 계산합니다.
            // i가 -2이면 아래로 1만큼, 0이면 정중앙, 2이면 위로 1만큼 위치가 잡힙니다.
            Vector3 verticalOffset = transform.up * (i * spacing);
            Vector3 spawnPosition = firePoint.position + verticalOffset;

            // 회전값은 적이 바라보는 방향(transform.rotation) 그대로 설정해서 평행하게 날아가게 합니다.
            GameObject bullet = Instantiate(NormalBullet, spawnPosition, transform.rotation);
            EnemyBullet script = bullet.GetComponent<EnemyBullet>();
            if (script != null)
            {
                script.isHoming = false;      // 유도 기능을 켭니다.
                script.speed = 4.0f;         // 발사 속도
                script.rotationspeed = 15f;  // 유도 회전 속도 (낮을수록 천천히 꺾임)

            }
        } 
    }

    void Shoot()
    {
        if (target == null) return;
        // 총알 사이의 세로 간격 (원하는 만큼 숫자를 조절하세요)

        Vector2 fireDir = target.transform.position - transform.position;
        float angle = Mathf.Atan2(fireDir.y, fireDir.x) * Mathf.Rad2Deg;

        Quaternion fixedRotation = Quaternion.Euler(0, 0, angle);

        float spacing = 2f;

        // -2, -1, 0, 1, 2 순서대로 돌면서 총 5개의 총알 생성
        for (int i = -2; i <= 2; i++)
        {

               Vector3 verticalOffset = transform.up * (i * spacing);
               Vector3 spawnPosition = firePoint.position + verticalOffset;

            ///Vector3 rightDir = Quaternion.Euler(0, 0, angle) * Vector3.down;
            ///Vector3 spawnPosition = firePoint.position + (rightDir * (i * spacing));
            // [핵심] 적의 위쪽 방향(transform.up)으로 간격을 계산합니다.
            // i가 -2이면 아래로 1만큼, 0이면 정중앙, 2이면 위로 1만큼 위치가 잡힙니다.


            // 회전값은 적이 바라보는 방향(transform.rotation) 그대로 설정해서 평행하게 날아가게 합니다.

            GameObject bullet = Instantiate(BossBullet, spawnPosition, transform.rotation);

            EnemyBullet script = bullet.GetComponent<EnemyBullet>();
            if (script != null)
            {
                script.isHoming = false;      // 유도 기능을 켭니다.
                script.speed = 2.0f;         // 발사 속도
                script.rotationspeed = 15f;  // 유도 회전 속도 (낮을수록 천천히 꺾임)

            }
        }
    }



    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            Instantiate(Bossparticle, transform.position,transform.rotation);
            TakeDamage(50f);

        }
    }


    public void TakeDamage(float damage)
    {
        health -= damage;
        hpBar.fillAmount = health / maxHealth;
        
        if (health <= 0)
        {
                Destroy(gameObject);
                GameManager.instance.money += 20000;
                GameManager.instance.BossDied();

            //GameManager.instance.AddKillCount(); 
        }
    }


    //transform.Translate(Vector3.right * speed * Time.deltaTime); // 이동한다
    // 프리팹 총알을 현재 적 위치에서 복사하며 발사하것다! 으잉?

} // Class //
