
using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Linq.Expressions;
using Unity.VisualScripting;

public class PlayerParts : MonoBehaviour
{
    [Header("ºí·¢È¦ ÆÄÃ÷ ¼³Á¤")]
    public GameObject BlackHolePrefab;
    private bool equipBlackHole = true;
    private bool isBlackHoleUsed = false;


    [Header("ÆøÅº")]
    public GameObject bombAnimPrefab;
    public GameObject bulletDestroyParticle;
    public bool equipBomb = true;
    private bool isBombUsed = false;


    public bool equipHealPart = true;

    public float healAmount = 100f;

    public bool isHealUsed = false;


    public GameObject slot1_UI;
    public GameObject slot2_UI;
    public GameObject slot3_UI;

    private Player playerScript;

    void Start()
    {
        playerScript = GetComponent<Player>();

        if (equipHealPart)
        {
            isHealUsed = false;
            if (slot1_UI != null) slot1_UI.SetActive(true);
        }
        else
        {
            if (slot1_UI != null) slot1_UI.SetActive(false);
        }

        if (equipBlackHole)
        {
            isHealUsed = false;
            if (slot2_UI != null) slot2_UI.SetActive(true);
        }
        else
        {
            if (slot2_UI != null) slot2_UI.SetActive(false);
        }

        ///////////////////////////////////////////////// ½½·Ô
        /*        if (equipHealPart2)
                {
                    isHealUsed = false;
                    if (slot2_UI != null) slot2_UI.SetActive(true);
                }
                else
                {
                    if (slot2_UI != null) slot2_UI.SetActive(false);
                }*/

    }


    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1) && equipHealPart && !isHealUsed) // 1¹ø ´©¸£°í , 
        {
            UseHealPart();
        }

        if (Input.GetKeyDown(KeyCode.Alpha2) && equipBlackHole && !isBlackHoleUsed) // 2¹ø ´©¸£°í , 
        {
            UseBlackHolePart();
        }

        if (Input.GetKeyDown(KeyCode.B) && equipBomb && !isBombUsed) // B ´©¸£°í , 
        {
            UseBombPart();
        }
    }

    void UseHealPart()
    {
        isHealUsed = true;

        if (GameManager.instance.currentStage == 3)
        {

        playerScript.health += healAmount; // ÇÃ·¹ÀÌ¾î Ã¼·Â ÀúÀå
        if (playerScript.health > playerScript.maxhealth)
        {
            playerScript.health = playerScript.maxhealth;
        }

        Debug.Log("Ã¼·Â È¸º¹: " + playerScript.health);

        playerScript.HPparticle();

        if (slot1_UI != null)
        {
            slot1_UI.SetActive(false);
        }

        }

    }

    void UseBlackHolePart() // ºí·¢È¦
    {
        isBlackHoleUsed = true;
        Debug.Log("ºí·¢È¦ ¹ßµ¿!");

        Vector3 pos = new Vector3(0, 0, 0);

        Instantiate(BlackHolePrefab,pos, Quaternion.identity);

        if (slot2_UI != null)
        {
            slot2_UI.SetActive(false);
        }
    }

    void UseBombPart() // ÆøÅº
    {
        isBombUsed = true;
        Debug.Log("ÆøÅº ¹ßµ¿!");

        Instantiate(bombAnimPrefab, Vector3.zero, Quaternion.identity);

        StartCoroutine(DestroyAllBullet());

        if (slot3_UI != null)
        {
            slot3_UI.SetActive(false);
        }

        

    }
    IEnumerator DestroyAllBullet() // ÆøÅº ÃÑ¾Ë»èÁ¦ µô·¹ÀÌ
    {
        yield return new WaitForSeconds(0f);

        GameObject[] bullets = GameObject.FindGameObjectsWithTag("EnemyBullet");
        foreach (GameObject b in bullets)
        {

            Instantiate(bulletDestroyParticle, b.transform.position, Quaternion.identity);
            Destroy(b);
        }

        GameObject[] bossbullets = GameObject.FindGameObjectsWithTag("BossBullet");
        foreach (GameObject b in bossbullets)
        {

            Instantiate(bulletDestroyParticle, b.transform.position, Quaternion.identity);
            Destroy(b);
        }

        GameObject[] eventbullet = GameObject.FindGameObjectsWithTag("Event");
        foreach (GameObject b in eventbullet)
        {

            Instantiate(bulletDestroyParticle, b.transform.position, Quaternion.identity);
            Destroy(b);
        }

    }


}
