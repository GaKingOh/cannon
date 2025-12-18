using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class bulletController : MonoBehaviour
{
    // Start is called before the first frame update
    public float lifeTime = 3f;

    Rigidbody2D rb;
    Vector2 dir;
    float speed;
    bool inited;

    GameObject uiScore;
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        uiScore = GameObject.Find("score");
    }
    public void init(Vector2 shootDir, float shootSpeed)
    {
        dir = shootDir;
        speed = shootSpeed;
        inited = true;
    }
    public void OnCollisionEnter2D(Collision2D col)
    {
        if (col.collider.name == "goalCollider")
        {
            Debug.Log("goal!");
            uiScore.GetComponent<scoreController>().AddScore();
            Destroy(gameObject);
        }
        else if (col.collider.name == "Collider")
        {
            Destroy(gameObject);
        }
    }   
    void Start()
    {
        if (!inited) dir = Vector2.right;

        transform.rotation = Quaternion.identity;
        rb.velocity = dir * speed;
        Destroy(gameObject, lifeTime);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
