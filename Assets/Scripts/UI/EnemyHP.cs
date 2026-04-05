using UnityEngine;
using UnityEngine.UI;

public class EnemyHP : MonoBehaviour
{
    



    public float maxHealth;
    public float currentHealth;
    
   // 아까 만든 World Space Canvas의 그 Image (Filled 타입)

    public enum EnemyType { Enemy, Enemy1, Enemy2, Enemy3, Enemy4, Event }
    public EnemyType myType;

    public Image hpBar;

    void Start()
    {
        // 타입별로 체력 초기 세팅 (switch 활용)

        currentHealth = maxHealth;
        SetStatusByType();
        UpdateHPBar();


    }

    void SetStatusByType()
    {
        switch (myType)
        {
            case EnemyType.Enemy: maxHealth = 20f; 
                break;

            case EnemyType.Enemy1: maxHealth = 50f; 
                break;

            case EnemyType.Enemy2: maxHealth = 80f; 
                break;

            case EnemyType.Enemy3: maxHealth = 50f; 
                break;

            case EnemyType.Enemy4: maxHealth = 20f;
                break;

        }
    }

    public Transform hpUIRoot;      // 배경과 바를 모두 담고 있는 부모 객체
    public Vector3 uiOffset = new Vector3(0, -5f, 0); // 머리 위 높이 조절

    void Update()
    {
        hpUIRoot.transform.position = transform.position + uiOffset;
        hpUIRoot.transform.parent.rotation = Quaternion.identity;
    }


    void LateUpdate()
    {
        // 보스가 회전하더라도 UI 부모를 강제로 특정 위치와 각도에 고정합니다.
        if (hpUIRoot != null)
        {
           
            hpUIRoot.position = transform.position + uiOffset;
            
            hpUIRoot.rotation = Quaternion.identity;
        }

    }

    // 데미지를 받는 핵심 함수
    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        UpdateHPBar();

        if (currentHealth <= 0)
        {
            GameManager.instance.AddKillCount();
           
            Die();
        }
    }

    void UpdateHPBar()
    {
        if (hpBar != null)
        {
            // Filled 이미지의 fillAmount는 0~1 사이 값이어야 함
            hpBar.fillAmount = currentHealth / maxHealth;
        }
    }

    void Die()
    {
        Destroy(gameObject);

        switch (myType)
        {
            case EnemyType.Enemy:
                GameManager.instance.money += 1000;
                break;

            case EnemyType.Enemy1:
                GameManager.instance.money += 3000;
                break;

            case EnemyType.Enemy2:
                GameManager.instance.money += 5000;
                break;

            case EnemyType.Enemy3:
                GameManager.instance.money += 10000;
                break;

            case EnemyType.Enemy4:
                GameManager.instance.money += 7000;
                break;

        }
    }
}