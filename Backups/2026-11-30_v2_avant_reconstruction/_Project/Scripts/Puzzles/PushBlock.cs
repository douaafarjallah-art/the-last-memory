using System.Collections;
using UnityEngine;

// Bloc que Nova pousse case par case.
// Il refuse d'avancer dans un mur, un autre objet ou le vide.
// Poussé dans une corbeille, il retourne à sa position de départ.
public class PushBlock : MonoBehaviour
{
    public PitMap pitMap;             // pour ne pas pousser le bloc dans le vide
    public Transform visual;          // l'image du bloc (animée pendant la remise à zéro)
    public float moveDuration = 0.16f;// durée du glissement d'une case
    public LayerMask blockingMask;    // layers qui bloquent le bloc (murs, objets, Nova...)
    public float probeSize = 0.6f;    // taille de la zone testée devant le bloc

    Rigidbody2D body;
    BoxCollider2D box;
    Vector2 startPosition;      // position de départ (pour la remise à zéro)
    Vector2 moveFrom;           // position avant le déplacement
    Vector2 moveTo;             // position après le déplacement
    float moveProgress = 1f;    // de 0 à 1 pendant le glissement (1 = immobile)
    RecycleBin binTarget;       // corbeille vers laquelle le bloc glisse (sinon null)
    bool isResetting;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        box = GetComponent<BoxCollider2D>();
        startPosition = body.position;
    }

    public bool IsMoving()
    {
        return moveProgress < 1f || isResetting;
    }

    // Appelé par PlayerPusher : essaie d'avancer d'une case dans la direction donnée
    public void TryPush(Vector2 direction)
    {
        if (IsMoving())
        {
            return;
        }

        Vector2 target = body.position + direction;

        // 1. Pas de vide devant
        if (!pitMap.IsWalkable(target))
        {
            return;
        }

        // 2. Rien de solide devant (une corbeille est acceptée : le bloc va dedans)
        binTarget = null;
        Collider2D[] hits = Physics2D.OverlapBoxAll(target, Vector2.one * probeSize, 0f, blockingMask);
        foreach (Collider2D hit in hits)
        {
            if (hit == box || hit.isTrigger)
            {
                continue; // on ignore le bloc lui-même et les zones de détection
            }

            RecycleBin bin = hit.GetComponent<RecycleBin>();
            if (bin != null)
            {
                binTarget = bin;
                continue;
            }

            return; // obstacle : le bloc ne bouge pas
        }

        // 3. On lance le glissement
        moveFrom = body.position;
        moveTo = target;
        moveProgress = 0f;
    }

    void FixedUpdate()
    {
        if (moveProgress >= 1f)
        {
            return;
        }

        // Glissement doux de moveFrom vers moveTo
        moveProgress = moveProgress + Time.fixedDeltaTime / moveDuration;
        if (moveProgress > 1f)
        {
            moveProgress = 1f;
        }

        body.MovePosition(Vector2.Lerp(moveFrom, moveTo, Mathf.SmoothStep(0f, 1f, moveProgress)));

        // Arrivé dans une corbeille : elle "supprime" le bloc
        if (moveProgress >= 1f && binTarget != null)
        {
            binTarget.Consume(this);
            binTarget = null;
        }
    }

    // Renvoie le bloc à sa position de départ (corbeille ou bouton rouge)
    public void ResetToStart()
    {
        bool alreadyAtStart = Vector2.Distance(body.position, startPosition) < 0.1f;
        if (!isResetting && !alreadyAtStart)
        {
            StartCoroutine(ResetAnimation());
        }
    }

    IEnumerator ResetAnimation()
    {
        isResetting = true;
        moveProgress = 1f;
        box.enabled = false;

        // Le bloc rétrécit (comme un fichier supprimé)...
        float time = 0;
        while (time < 0.3f)
        {
            time = time + Time.deltaTime;
            visual.localScale = Vector3.one * (1f - time / 0.3f);
            yield return null;
        }

        // ... puis il réapparaît à sa place de départ
        body.position = startPosition;
        transform.position = startPosition;
        time = 0;
        while (time < 0.3f)
        {
            time = time + Time.deltaTime;
            visual.localScale = Vector3.one * (time / 0.3f);
            yield return null;
        }

        visual.localScale = Vector3.one;
        box.enabled = true;
        isResetting = false;
    }
}
