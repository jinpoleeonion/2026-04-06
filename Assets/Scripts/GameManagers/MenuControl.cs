using UnityEngine;
using UnityEngine.SceneManagement; // 씬을 옮기려면 이게 꼭 필요해요!

public class MenuControl: MonoBehaviour
{
    // 버튼을 눌렀을 때 실행할 함수\

    public void StartGame()
    {
        Time.timeScale = 1f;

        if (GameManager.instance != null)
        {
            // GameManager에 만들어둔 리트라이 로직을 그대로 사용합니다.
            GameManager.instance.Retry();
        }
        else
        {
            // 만약 GameManager를 못 찾으면 기본 스테이지로 (비상용)
            SceneManager.LoadScene("Stage1");
        }

        //SceneManager.LoadScene("Stage1");
    }

    public void GoToMain()
    {
        //Time.timeScale = 1f;

        SceneManager.LoadScene("MainScene"); // 메인 씬 이름
    }

    public void Clear()
    {
        //Time.timeScale = 1f;
        SceneManager.LoadScene("ClearScene");
    }


    void Update()
    {
        // 버튼을 클릭하지 않아도 엔터를 누르면 시작
        if (SceneManager.GetActiveScene().name == "GameOverScene")
        {
            if (Input.GetKeyDown(KeyCode.Return))
            {
                StartGame();
            }

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                GoToMain();
            }
        }

        if (SceneManager.GetActiveScene().name == "MainScene")
        {
            if (Input.GetKeyDown(KeyCode.Return))
            {
                StartGame();
            }

        }

        if (SceneManager.GetActiveScene().name == "ClearScene")
        {
            if (Input.GetKeyDown(KeyCode.Return))
            {
                GoToMain();
            }

        }

    }
}
