using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParticleDestroy : MonoBehaviour
{

    public float delay;

    void Start()
    {
        Destroy(gameObject, delay);
        // 0.3f

    }

    // Update is called once per frame
    void Update()
    {
     
        
    }
}
