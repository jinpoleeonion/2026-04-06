using System.Collections;
using System.Collections.Generic;
//using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.Timeline;

public class BossEnemyBullet : MonoBehaviour
{
    GameObject target;
    public float rotationspeed;
    public float speed;
    public bool isHoming;

    float activeTimer = 0f;
    public float timeToHarmEnemy = 0.5f;

    float isTop = 4.3f;
    float isBottom = -4.3f;
    float isLeft = -8.6f;
    float isRight = 8.6f;


    public float Homingtimestop = 5f;
 


    private void Awake()
    {
        target = GameObject.FindGameObjectWithTag("Player");
        activeTimer = 0;

       // 이 태그 소유자 잡으러 간다   
    } // Awake //



    private void OnEnable()
    {


    }


     void Update()
    {

        Move();
        Timer();
        CheckOutFBounds();


    } // Update //


     void Timer()
    {
        activeTimer += Time.deltaTime; // 매 프레임당 시간 저장
    }

    private void OnTriggerEnter2D(Collider2D other) // 충돌대상
    {
        if (other.gameObject.CompareTag("Player"))
        {

            Player player = other.gameObject.GetComponent<Player>();

            if (player != null)
            {
                player.health -= 50;

                Destroy(gameObject);
            }

        }
        /*// 플레이어와 충돌하면
        if (other.gameObject.CompareTag("Enemy")) // 적과 충돌하면
        {
            if (activeTimer >= timeToHarmEnemy) // 적과 충돌했을 때, 일정 시간이 지났다면
            {
                Destroy(gameObject); // 총알은 사라지고
                Destroy(other.gameObject); // 적도 사라진다

                //Destroy(gameObject); // 총알은 사라지고
                //Destroy(other.gameObject); // 적도 사라진다
            }
        }*/

    } // OnTriggerEnter2D //

    private void Move()
    {


        if (target == null || !GameManager.instance.isPlayerAlive)
        {

             return;
        }


        if (isHoming)
        {
            Vector2 direction = target.transform.position - transform.position;

            transform.right = Vector3.Slerp(transform.right, direction, rotationspeed * Time.deltaTime);
        }


        transform.Translate(Vector3.right * speed * Time.deltaTime);
        //Vector2 direction = target.transform.position - transform.position; // 타겟과 나의 위치 차이

        //transform.right = Vector3.Slerp(transform.right, direction, rotationspeed * Time.deltaTime);
        //transform.Translate(Vector3.right * speed * Time.deltaTime); // 이동한다

        //Vector2 direction = (target.transform.position - transform.position).normalized; // 쫒아 이동한다
        //Quaternion lookrotation = Quaternion.LookRotation(direction); // 방향을 바라보게 한다
        //transform.rotation = Quaternion.Slerp(transform.rotation, lookrotation, Time.deltaTime * rotationspeed); // 회전을 부드럽게 



    }

    void CheckOutFBounds()
    {
        Vector3 pos = transform.position;

        if (pos.x < isLeft || pos.x > isRight || pos.y < isBottom || pos.y > isTop)
        {
            Destroy(gameObject); // 벽에 총알 닿으면 비활성화(숨김)
        }
    }



}// Class //
