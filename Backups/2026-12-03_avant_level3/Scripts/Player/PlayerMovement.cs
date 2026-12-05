using UnityEngine;
using UnityEngine.InputSystem;

// Déplace Nova avec les flèches (ou ZQSD) et la renvoie au checkpoint quand elle meurt.
public class PlayerMovement : MonoBehaviour
{
    public float speed = 3.5f;          // vitesse de Nova
    public bool canMove = true;         // false pendant un dialogue ou juste après une mort
    public Transform respawnPoint;      // dernier checkpoint touché
    public GameHUD hud;                 // pour afficher les messages
    public CameraFollow cameraFollow;   // pour faire trembler la caméra

    public Vector2 direction;           // direction actuelle (lue par PlayerAnimation)

    private Rigidbody2D body;
    private float lastDeathTime = -10f;

    void Start()
    {
        body = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        direction = Vector2.zero;
        Keyboard keyboard = Keyboard.current;
        if (canMove)
        {
            if (keyboard.upArrowKey.isPressed )
                direction = Vector2.up;
            else if (keyboard.downArrowKey.isPressed )
                direction = Vector2.down;
            else if (keyboard.leftArrowKey.isPressed )
                direction = Vector2.left;
            else if (keyboard.rightArrowKey.isPressed )
                direction = Vector2.right;
        }

        body.linearVelocity = direction * speed;
    }

    public void Die(string message)
    {
        
        if (Time.time < lastDeathTime + 1f)
            return;

        lastDeathTime = Time.time;
        transform.position = respawnPoint.position;    
        hud.ShowMessage(message);
        cameraFollow.Shake();

        canMove = false;
        GetComponent<SpriteRenderer>().color = Color.red;
        Invoke("EndRespawn", 0.5f);
    }

    void EndRespawn()
    {
        canMove = true;
        GetComponent<SpriteRenderer>().color = Color.white;
    }
}
