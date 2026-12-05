using UnityEngine;

public class Virus : MonoBehaviour
{
    public Vector2 pointA;           
    public Vector2 pointB;            
    public float speed = 1.3f;        
    public float waitTime = 0.5f;     
    public bool glitchMove = false;   
    public string deathMessage = "Infection détectée : restauration...";

    private Vector2 target;           
    private float waitTimer = 0f;
    private float jumpTimer = 0f;

    void Start()
    {
        transform.position = pointA;
        target = pointB;
    }

    void Update()
    {
        if (waitTimer > 0)
        {
            waitTimer = waitTimer - Time.deltaTime;
            return;
        }

        if (glitchMove)
        {
            jumpTimer = jumpTimer - Time.deltaTime;
            if (jumpTimer <= 0)
            {
                jumpTimer = 0.32f;
                transform.position = Vector2.MoveTowards(transform.position, target, speed * 0.32f);
            }
        }
        else
        {
            transform.position = Vector2.MoveTowards(transform.position, target, speed * Time.deltaTime);
        }

        if ((Vector2)transform.position == target)
        {
            waitTimer = waitTime;
            if (target == pointA)
                target = pointB;
            else
                target = pointA;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            other.GetComponent<PlayerMovement>().Die(deathMessage);
        }
    }
}
