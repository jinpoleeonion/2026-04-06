

using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

[System.Serializable]

public class Stageinfo
{

    public int MonsterCount;
    public GameObject BossPrefab;


}

public class GameManager : MonoBehaviour
{
    public bool enemyDIe;
    public Stageinfo[] stageinfo;

    public static GameManager instance;
    //instance 를 안하면 GameManager 전체가 모든 스크립트에 영향을 주기 때문에
    //인스턴싱을 하여 특정 상황에서만 꺼내 쓸 수 있도록 설정한다.

    public int money = 0;
    public bool isDebugMode = false;


    public bool isPlayerAlive = true;

    public int currentStage = 1;
    public int killCount = 0;


    public bool isBossPhase = false;


    // 적 종류마다 변수를 하나씩 다 만들어야 함
    public GameObject enemyType0;
    public GameObject enemyType1;
    public GameObject enemyType2;
    public GameObject enemyType3;
    public GameObject enemyType4;

    public Transform[] spawnPoints;
    public float spawnDelay = 2f;

    private float nextSpawnTime;

    //public static GameManager instance; // 어디서든 접근 가능하게

    public string currentSceneName;

    public bool isBossSpawnd = false;


    float nextstagetime = 0.3f;
    float wantnextstagetime;


    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); // 씬이 바뀌어도 게임매니저는 살아남아야 합니다.
        }
        else { Destroy(gameObject); }
    }


    // 보스가 죽거나 스테이지 클리어 조건이 달성되었을 때 호출할 함수
    public void StageClear()
    {
        // 씬에 있는 "SceneManager" 태그 오브젝트를 찾습니다.
        GameObject stageObj = GameObject.FindGameObjectWithTag("SceneManager");

        if (stageObj != null)
        {
            StageData data = stageObj.GetComponent<StageData>();
            Debug.Log($"{data.stageIndex} 스테이지 클리어! 다음 스테이지: {data.nextSceneName}");

            // 다음 씬 로드
            SceneManager.LoadScene(data.nextSceneName);
        }
        else
        {
            Debug.LogError("씬에 'SceneManager' 태그를 가진 오브젝트가 없습니다!");
        }
    }

    public void AddKillCount()
    {

        if (isBossSpawnd == true) return;
        killCount++;
        Debug.Log($"현재 킬 수: {killCount}");


        int targetKillcount = stageinfo[currentStage - 1].MonsterCount;

        if (killCount > targetKillcount) 
        {
            SpawnBoss();
        }

    }

    private void SpawnBoss()
    {
        isBossSpawnd = true;
        Debug.Log("보스 등장!");

        GameObject bossPrefab = stageinfo[currentStage - 1].BossPrefab;
        // 해당 스테이지에 지정한 보스 프리팹을 불러오겠다!

        Instantiate(bossPrefab, new Vector3(0, 0, 0), Quaternion.identity);
    }


    /*    void OnTriggerEnter2D(Collider2D other)
        {

            if (isBossSpawnd == true)
            {

                if (other.CompareTag("Enemy"))
                {
                    Destroy(other.gameObject);
                }
                else if (other.CompareTag("EnemyBullet"))
                {
                    Destroy(other.gameObject);
                }
            }

        }*/


    private void Start()
    {
        //StartStage();
        isPlayerAlive = true;
    }

    public void StartStage()
    {
        Time.timeScale = 1f;

        //currentSceneName = SceneManager.GetActiveScene().name; // 현재 스테이지
        isBossSpawnd = false;

        // 플레이어 체력 초기화 호출


        Debug.Log($"스테이지 {currentStage} 시작!");

        GameObject[] points = GameObject.FindGameObjectsWithTag("SpawnPoint");
        spawnPoints = new Transform[points.Length];


        for (int i = 0; i < points.Length; i++)
        {
            spawnPoints[i] = points[i].transform;
        }


        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            Player player = playerObj.GetComponent<Player>();
            if (player != null) player.ResetHealth();
            isPlayerAlive = true;
        }
        Debug.Log($"스테이지 {currentStage} 시작!");
    }

    // 적이 죽을 때마다 호출될 함수

    public void Retry()
    {
        Time.timeScale = 1f; // 멈췄던 시간 다시 흐르게
        killCount = 0;
        isBossSpawnd = false;
        isPlayerAlive = true;
        SceneManager.LoadScene("Stage" + currentStage);

        //SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        //SceneManager.LoadScene(currentSceneName); // 저장된 씬 로드
        // 여기서 중요한 것! killCount나 isBossPhase 같은 변수들을 0이나 false로 리셋해주어야 합니다.
    }


    public void BossDied() // 보스 처치 -> 스테이지++
    {

        Debug.Log("보스 처치!");
        if (currentStage < 3)
        {

            currentStage++;
            killCount = 0;
            
            isBossSpawnd = false;
            //wantnextstagetime += Time.deltaTime;

            //int nextStage = currentStage + 1;
            // 다음 스테이지 씬 로드 (씬 이름을 Stage1, Stage2 식으로 만들었다면)

            //if (nextstagetime <= wantnextstagetime)
            //{

            SceneManager.LoadScene("Stage" + currentStage);

            //}
            //currentSceneName = "Stage" + currentStage; // 저장하고 아직 실행 안해봤어유 방금 짠거라
        }
        else
        {
            Debug.Log("★ 게임 클리어 ★");
            SceneManager.LoadScene("ClearScene");
            currentStage = 1; // 스테이지 1도 되돌리기!
            // 메인 화면 이동 로직 등 추가
        }
    }


    private void SpawnEnemy()
    {


        int randomRange = Random.Range(0, spawnPoints.Length);

        if (spawnPoints[randomRange] == null) return; // 스폰을 멈출 때 랜덤 적을 복사하지 않겠다?

        if (randomRange == 0)
            Instantiate(enemyType0, spawnPoints[randomRange].position, spawnPoints[randomRange].rotation);
        else if (randomRange == 1)
            Instantiate(enemyType1, spawnPoints[randomRange].position, spawnPoints[randomRange].rotation);
        else if (randomRange == 2)
            Instantiate(enemyType2, spawnPoints[randomRange].position, spawnPoints[randomRange].rotation);
        else if (randomRange == 3)
            Instantiate(enemyType3, spawnPoints[randomRange].position, spawnPoints[randomRange].rotation);
        else if (randomRange == 4)
            Instantiate(enemyType4, spawnPoints[randomRange].position, spawnPoints[randomRange].rotation);
    }



    private void Update()
    {


        if (!isPlayerAlive)
            return;


        if (Input.GetKeyDown(KeyCode.F2))
        {
            isDebugMode = !isDebugMode;
            Debug.Log("디버그 모드 발동" + (isDebugMode ? "ON" : "OFF"));
        }

        if (Input.GetKeyDown(KeyCode.F3)) // 적 소멸 치트키
        {

            Debug.Log("적 전멸 치트 발동");

       
            
            GameObject[] enemis = GameObject.FindGameObjectsWithTag("Enemy");
            //int A = enemis.Length;
            foreach (GameObject obj in enemis)
            {
                if (obj.TryGetComponent(out EnemyHP enemyHP))
                {
                    //Debug.Log(i);
                    enemyHP.TakeDamage(1000000f);
                }
               // return;


            }

            /*if (enemyDIe == false)
            {
                enemyDIe = true;
                return;
            }*/

            if (isBossSpawnd == true )
            {

            GameObject[] bossis = GameObject.FindGameObjectsWithTag("Boss");
            foreach (GameObject obj in bossis)

            {

                if (obj.TryGetComponent(out BossEnemy bossEnemy))
                {

                    bossEnemy.TakeDamage(1000000f);
                        enemyDIe = false;

                }

            }

            }

            GameObject[] bulleis = GameObject.FindGameObjectsWithTag("EnemyBullet");
            foreach (GameObject bullet in bulleis)            

                    Destroy(bullet);

                


            GameObject[] bossbulleis = GameObject.FindGameObjectsWithTag("BossBullet");
            foreach (GameObject bossbullet in bossbulleis)
           

                    Destroy(bossbullet);

                

            

        }

        if (Input.GetKeyDown(KeyCode.F4)) // 돈 복사 치트키
            {
                money += 10000;
                Debug.Log("돈 복사 치트 발동" + money);
            }

        // 적 소환
        if (isBossSpawnd == true) return;

        nextSpawnTime += Time.deltaTime;

        if (nextSpawnTime > spawnDelay)
        {
            SpawnEnemy();

            nextSpawnTime = 0;
        }

    }
    


public void playerdie()
    {
        isPlayerAlive = false;
        Time.timeScale = 0f;
        UnityEngine.SceneManagement.SceneManager.LoadScene("GameOverScene");

    }

    private void OnDrawGizmos()
    {
        if (!isDebugMode) return;


        Collider2D[] allcolliders = FindObjectsOfType<Collider2D>();

        Gizmos.color = Color.red;

        foreach (Collider2D col in allcolliders)
        {
            if (col.enabled)
            {
                Gizmos.DrawWireCube(col.bounds.center, col.bounds.size);
            }
        }

    }




} // Class //

