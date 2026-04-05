using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Event : MonoBehaviour
{
    //public GameObject Destroyevent;
    public GameObject Particle;
    public float a;

    void Update()
    {


        a += Time.deltaTime;
        if (a >= 0f)
        {
            Destroy(gameObject);

            Instantiate(Particle, transform.position, transform.rotation);


        }

       
    }
}
