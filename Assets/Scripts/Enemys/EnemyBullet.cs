
using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    public GameObject particle;
    public GameObject target;

    public float rotationspeed;
    public float speed =5f;
    public bool isHoming;

    float activeTimer = 0f;
    public float timeToHarmEnemy = 0.5f;

    float isTop = 4.3f;
    float isBottom = -4.3f;
    float isLeft = -8.6f;
    float isRight = 8.6f;


    public float Homingtimestop = 5f;
 
    private void OnEnable()
    {
        target = GameObject.FindGameObjectWithTag("Player");
        activeTimer = 0;

    }

    private void Update()
    {

        Timer();
        HomingCheck();

        Move();
        CheckOutFBounds();
  
    } // Update //

    void HomingCheck()
    {
       
        if ( activeTimer >= Homingtimestop )
        {
            isHoming = false;
        }

    }

    private void OnTriggerEnter2D(Collider2D other) // 충돌대상
    {
        // 플레이어와 충돌하면
        if (other.gameObject.CompareTag("Enemy")) // 적과 충돌하면
        {

            EnemyHP enemyScript = other.GetComponent<EnemyHP>();
            

            if (enemyScript != null) // 스크립트가 존재할 때
            {

                float damage = 0;

            if (activeTimer >= timeToHarmEnemy) // 적과 충돌했을 때, 일정 시간이 지났다면
                {
                    Instantiate(particle, transform.position, transform.rotation);
                    Destroy(gameObject); // 총알은 사라지고
            
                switch (enemyScript.myType)
                {
                    case EnemyHP.EnemyType.Enemy: damage = 40f; break;

                    case EnemyHP.EnemyType.Enemy1: damage = 40f; break;

                    case EnemyHP.EnemyType.Enemy2: damage = 40f; break;

                    case EnemyHP.EnemyType.Enemy3: damage = 40f; break;

                    case EnemyHP.EnemyType.Enemy4: damage = 40f; break;

                   
                    }

                    enemyScript.TakeDamage(damage);
                }

            }

        }

            if (other.gameObject.CompareTag("Player"))
            {
                Destroy(gameObject);
            }

    } // OnTriggerEnter2D //

    private void Timer()
    {
        activeTimer += Time.deltaTime; // 매 프레임당 시간 저장
    }
    private void Move()
    {

        if (target == null || !GameManager.instance.isPlayerAlive)
        {
            transform.Translate(Vector3.right * speed * Time.deltaTime);
             return;
        }

        if (isHoming)
        {
            Vector2 direction = target.transform.position - transform.position;

            transform.right = Vector3.Slerp(transform.right, direction, rotationspeed * Time.deltaTime);
        } 


        transform.Translate(Vector3.right * speed * Time.deltaTime);

    }

    void CheckOutFBounds()
    {
        Vector3 pos = transform.position;

        if (pos.x < isLeft || pos.x > isRight || pos.y < isBottom || pos.y > isTop)
        {
            Instantiate(particle, transform.position, transform.rotation);
            Destroy(gameObject); // 벽에 총알 닿으면 비활성화(숨김)
        }
    }



}// Class //
