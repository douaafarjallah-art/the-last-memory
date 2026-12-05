using UnityEngine;

public class Glitch : MonoBehaviour
{
    public SpriteRenderer target;       
    private float waitTimer = 2f;       
    private float glitchTimer = 0f;     
    private Vector3 startPosition;
    private Color normalColor;

    void Start()
    {
        startPosition = target.transform.localPosition;
    }

    void Update()
    {
        if (glitchTimer > 0)
        {
            glitchTimer = glitchTimer - Time.deltaTime;
            target.transform.localPosition = startPosition + new Vector3(Random.Range(-0.06f, 0.06f), 0f, 0f);
            if (Random.value > 0.5f)
                target.color = Color.cyan;
            else
                target.color = Color.magenta;

            if (glitchTimer <= 0)
            {
                target.transform.localPosition = startPosition;
                target.color = normalColor;
                waitTimer = Random.Range(1.5f, 4f);
            }
        }
        else
        {
            waitTimer = waitTimer - Time.deltaTime;
            if (waitTimer <= 0)
            {
                normalColor = target.color;   
                glitchTimer = 0.18f;
            }
        }
    }
}
