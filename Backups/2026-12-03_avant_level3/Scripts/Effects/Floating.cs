using UnityEngine;

public class Floating : MonoBehaviour
{
    public float height = 0.08f;   
    public float speed = 2f;       

    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.localPosition;
    }

    void Update()
    {
        
        float offset = Mathf.Sin(Time.time * speed) * height;
        transform.localPosition = startPosition + new Vector3(0f, offset, 0f);
    }
}
