
using UnityEngine;


public class ObstacleDown : MonoBehaviour
{
    public float spinSpeed = 200f;
    public float moveSpeed = 2f;
    public float changeTime = 8f;

   // public float fallSpeed = 5f;

    public float damage = 10f;
    public float knockbackPower = 2f;

    // public float waitTime = 5f;
    private float timer = 0f;
    private float fursttimer = 0f;
    private float fursttimerDelay = 8f;


    private bool isMovingDown = false;


    // Start is called before the first frame update
    void Start()
    {
        
    } // Start //

    // Update is called once per frame
    void Update()
    {
        //if (GameObject = null) return;
        transform.Rotate(0, 0, spinSpeed * Time.deltaTime);
        fursttimer += Time.deltaTime;
        if (fursttimer > fursttimerDelay) // 딜레이 지나면 시작
        {
            timer += Time.deltaTime;


        if (timer > changeTime) // 지정시간 지나면 반전 !
        {
            isMovingDown = !isMovingDown;
            timer = 0;
        }

            //Toppoint();
            Bottompoint();

        }
          /*  if (timer >= waitTime)
            {
                transform.Translate(Vector3.down * moveSpeed * Time.deltaTime, Space.World);

            }*/


    } // Update //

    private void Toppoint()
    {
        if (isMovingDown) // false 일 때
        {
            transform.Translate(Vector3.up * moveSpeed * Time.deltaTime, Space.World); // 올라가
        }
        else // true 일 때
        {
            transform.Translate(Vector3.down * moveSpeed * Time.deltaTime, Space.World); // 내려가 
        }
    }

    private void Bottompoint()
    {
        if (isMovingDown) // false 일 때
        {
            transform.Translate(Vector3.down * moveSpeed * Time.deltaTime, Space.World); // 내려가 
        }
        else // true 일 때
        {
            transform.Translate(Vector3.up * moveSpeed * Time.deltaTime, Space.World); // 올라가
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {

        if (other.CompareTag("Player"))
        {
            Player playerScripts = other.GetComponent<Player>();

            if (playerScripts != null)
            {
                if (playerScripts.isInvincible) return;

                playerScripts.health -= damage;
                GameManager.instance.money -= 1000;
                Debug.Log("장애물 충돌! 플레이어 체력: " + playerScripts.health);

                Vector3 knockbackDir = (other.transform.position - transform.position).normalized;


                //other.transform.position += knockbackDir * knockbackPower;
            }

           
        }

    }

}
