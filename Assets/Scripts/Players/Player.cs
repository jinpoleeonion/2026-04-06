using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Xml.Serialization;

public class Player : MonoBehaviour
{
    public GameObject particle;
    public GameObject Bossparticle;
    public GameObject Obstacleparticle;
    public GameObject Hppartparticle;

    public Image HealthBar;

    public float speed = 5f;
    public float spin = 150f;

    public float health = 0;
    public float maxhealth = 100;


    public float dmg = 50;

    float isTop = 4.3f;
    float isBottom = -4.3f;
    float isLeft = -8.6f;
    float isRight = 8.6f;

    bool playerLIFE = true;

    private readonly string bullet = "EnemyBullet";
    private readonly string enemy = "Enemy";
    private readonly string boss = "Boss";
    private readonly string bossbullet = "BossBullet";


    public bool isInvincible = false;
    public bool allkill = false;

    public KeyCode f1 = KeyCode.F1;
    public KeyCode f2 = KeyCode.F2;


    //public KeyCode f3 = KeyCode.F3;
   //public KeyCode f4 = KeyCode.F4;


    GameObject player;

    void Start()
    {

        ResetHealth();
        EnemyBullet enemyBulletScript = GetComponent<EnemyBullet>();
    }

    public void ResetHealth()
    {
        health = maxhealth;
        // UI 업데이트 로직 등
    }

    void Update()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        if (Input.GetKeyDown(f1))
        {
            isInvincible = !isInvincible;
        }




        transform.Rotate(0, 0, h * -spin * Time.deltaTime);

        if (v < 0)
            v = 0;

        Vector3 move = new Vector3(0 , v , 0);
        transform.Translate(move * speed * Time.deltaTime);

        // 탈출 방지
        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, isLeft, isRight);
        pos.y = Mathf.Clamp(pos.y, isBottom, isTop);

        transform.position = pos;

        UpdateHPBar();

        

    } // Update //

    void OnTriggerEnter2D(Collider2D other)

    {
        if (isInvincible)
        {
            Debug.Log("조건 충족" + other.tag);
            return;
        }

      
        if ((other.gameObject.CompareTag(enemy)) || (other.gameObject.CompareTag(bullet)))
        {
            
            health -= 20f;
            UpdateHPBar();
            Instantiate(particle, transform.position, transform.rotation);
            if (health <= 0)
            {
                Die();
            }
        }

        else if (other.gameObject.CompareTag("BossBullet"))
        {
            health -= 50f;
            UpdateHPBar();
            Instantiate(Bossparticle, transform.position, transform.rotation);
            if (health <= 0)
            {
                Die();
            }
        }

        else if (other.gameObject.CompareTag("Event"))
        {
            health -= 99999f;
                UpdateHPBar();
            Instantiate(particle, transform.position, transform.rotation);
            if (health <= 0)
            {
                Die();
            }



        else if (other.gameObject.CompareTag("Obstacle"))
            {
                health -= 50f;
                UpdateHPBar();
                Instantiate(Obstacleparticle, transform.position, transform.rotation);
                if (health <= 0)
                {
                    Die();
                }
            }
        }

    }

    public void HPparticle()
    {
       if (Hppartparticle != null)
        {
            Instantiate(Hppartparticle, transform.position, transform.rotation);
           
        }
    }


    void UpdateHPBar()
    {
        if (HealthBar != null)
        {

        HealthBar.fillAmount = health / maxhealth;

        }
        /*if (HealthBar != null && HealthBar.Length > 0)
        {
            float ratio = health / maxhealth;
            foreach (Image bar in HealthBar)
            {
                if( bar != null)

            bar.fillAmount = ratio;
            }

        }*/
    }

    private void Die()
    {
        //GameManager.instance.GameOver();
        GameManager.instance.playerdie();
        //Destroy(gameObject);
        
        // 죽으면 오브젝트 비활성화
    }

 } // Class //
    