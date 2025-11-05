using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Obstacle : MonoBehaviour
{
    float minSize = 0.5f;
    float maxSize = 2.0f;
    Rigibody2D rb;
    
    // Start is called before the first frame update
    void Start()
    {
        float randomSize = Random.Range(0.5f, 2.0f);
       transform.localScale = new Vector3(randomSize, randomSize, 1);
       rb = GetComponent<Rigibody2D>()
       rb.AddForce(Vector2.right * 100)
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
