using UnityEngine;

public class StageData : MonoBehaviour
{
    [Header("스테이지 설정")]
    public int stageIndex;          // 현재 스테이지 (1, 2, 3...)
    public string nextSceneName;    // 다음 씬 이름 (예: "Stage2", "BossScene")

    // 기획하신 대로 태그를 확인하기 위해 Awake에서 체크해주면 좋습니다.
    void Awake()
    {
        if (!gameObject.CompareTag("SceneManager"))
        {
            Debug.LogWarning(gameObject.name + "의 태그가 'SceneManager'가 아닙니다! 설정해주세요.");
        }
    }

    private void Start()
    {
        if (GameManager.instance != null)
        {

            GameManager.instance.StartStage();

        }

    }
}