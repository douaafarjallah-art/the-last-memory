using UnityEngine;

public class L1CameraFollow : MonoBehaviour
{
    public Transform player;
    public float smoothSpeed = 6f;
    public Vector2 minBounds = new Vector2(-23f, -17.4f);
    public Vector2 maxBounds = new Vector2(23f, 17.4f);

    private float shakeTime;
    private float shakePower;

    void Start()
    {
        if (player != null)
            transform.position = new Vector3(player.position.x, player.position.y, -10f);
    }

    void LateUpdate()
    {
        if (player == null)
            return;

        float x = Mathf.Clamp(player.position.x, minBounds.x, maxBounds.x);
        float y = Mathf.Clamp(player.position.y, minBounds.y, maxBounds.y);
        Vector3 target = new Vector3(x, y, -10f);
        transform.position = Vector3.Lerp(transform.position, target, smoothSpeed * Time.deltaTime);

        if (shakeTime > 0f)
        {
            shakeTime -= Time.deltaTime;
            transform.position += new Vector3(Random.Range(-shakePower, shakePower), Random.Range(-shakePower, shakePower), 0f);
        }
    }

    public void Shake(float duration, float power)
    {
        shakeTime = duration;
        shakePower = power;
    }
}
