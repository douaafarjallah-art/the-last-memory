# THE LAST MEMORY — Level 2
# Explication complète : colliders, triggers et scripts ligne par ligne

Ce document explique **tout le Level 2** avec des mots simples :

- **Partie 1** : les colliders, les triggers et le Rigidbody2D (la physique d'Unity) ;
- **Partie 2** : les mots du C# qui reviennent dans tous les scripts ;
- **Partie 3** : les 24 scripts expliqués ligne par ligne.

Conseil : lis la partie 1 en premier. Une fois que tu as compris la différence entre un **collider** et un **trigger**, tous les scripts deviennent faciles.

---

# PARTIE 1 — Colliders, triggers et Rigidbody2D

## 1.1 C'est quoi un collider ?

Un **collider** est une **forme invisible** collée à un objet. Unity s'en sert pour savoir **quand deux objets se touchent**.

- On ne le voit pas en jeu.
- Dans la vue *Scene*, il est dessiné en **contour vert** quand on sélectionne l'objet.
- L'image (le *SpriteRenderer*) et le collider sont **deux choses séparées** : un objet peut avoir une image sans collider (un décor qu'on traverse) ou un collider sans image (un mur invisible).

### Les formes utilisées dans le Level 2

| Composant | Forme | Réglages principaux | Où on l'utilise |
|---|---|---|---|
| **BoxCollider2D** | Rectangle | `Size` (largeur, hauteur), `Offset` (décalage) | Portes, laser, blocs, pads, dalles, checkpoints, zones de salle, meubles |
| **CircleCollider2D** | Cercle | `Radius` (rayon), `Offset` | Virus, zone d'interaction des fichiers, terminaux, boutons, pieds de Nova |
| **CapsuleCollider2D** | Pilule (rectangle aux bouts arrondis) | `Size`, `Offset`, `Direction` | Le corps de Nova |
| **TilemapCollider2D** | Une forme par case de la tilemap | `Used By Composite` | Les murs et le vide |
| **CompositeCollider2D** | Fusionne plusieurs formes en une seule | — | Les murs (toutes les cases de mur deviennent un seul contour) |

### Les réglages communs à tous les colliders (dans l'Inspector)

- **Is Trigger** : la case la plus importante (voir 1.2).
- **Offset** : déplace la forme par rapport au centre de l'objet.
- **Size / Radius** : la taille de la forme, en unités Unity. Ici, **1 unité = 80 pixels** (PPU = 80).
- **Edit Collider** : le bouton qui permet de modifier la forme directement à la souris dans la vue *Scene*.

---

## 1.2 Collider normal ou trigger : LA différence

| | **Collider normal** (Is Trigger décoché) | **Trigger** (Is Trigger coché) |
|---|---|---|
| Est-ce que ça bloque ? | **Oui.** On ne peut pas passer à travers. | **Non.** On passe à travers. |
| À quoi ça sert ? | Les murs, les portes fermées, les blocs à pousser | Les détecteurs : « Nova est entrée ici ? » |
| Fonctions C# appelées | `OnCollisionEnter2D`, `OnCollisionStay2D`, `OnCollisionExit2D` | `OnTriggerEnter2D`, `OnTriggerStay2D`, `OnTriggerExit2D` |
| Exemple du Level 2 | La porte `Door_A_to_B` empêche Nova de passer | Le checkpoint détecte Nova sans la bloquer |

**Image simple :**
- un collider normal, c'est un **mur** ;
- un trigger, c'est un **tapis de détection** posé au sol : on marche dessus, une alarme sonne, mais on n'est pas arrêté.

### Les 3 fonctions des triggers

```csharp
void OnTriggerEnter2D(Collider2D other) { }  // appelée UNE fois, quand un objet ENTRE dans le trigger
void OnTriggerStay2D(Collider2D other)  { }  // appelée à CHAQUE image, tant que l'objet RESTE dedans
void OnTriggerExit2D(Collider2D other)  { }  // appelée UNE fois, quand l'objet SORT du trigger
```

- `other` est **l'autre collider**, celui qui est entré.
- On écrit `other.CompareTag("Player")` pour savoir **qui** est entré. C'est Nova seulement si son tag est « Player ».

> Dans le Level 2, **tout le gameplay passe par des triggers**. Le seul endroit où on utilise des collisions « normales », c'est pour **bloquer** : les murs, les portes, les meubles, et pousser les blocs. Et pour cela il n'y a **aucun code** : le Rigidbody2D s'en charge tout seul.

---

## 1.3 Le Rigidbody2D : le « moteur physique » d'un objet

Un collider seul ne bouge pas et ne déclenche rien. Pour que Unity calcule les contacts, il faut un **Rigidbody2D** sur **au moins un des deux objets**.

| Type (Body Type) | Comportement | Dans le Level 2 |
|---|---|---|
| **Dynamic** | Bougé par la physique : vitesse, poussée, collisions | **Nova** et les **blocs à pousser** |
| **Kinematic** | Bougé seulement par le code, n'est pas poussé par les autres | Les **virus** |
| **Static** | Ne bouge jamais | Les **murs** |
| *(pas de Rigidbody2D)* | Collider fixe | Portes, dalles, pads, checkpoints, fichiers… |

### Les réglages de Nova (Rigidbody2D Dynamic)
- **Gravity Scale = 0** : le jeu est vu de dessus, donc Nova ne doit pas « tomber » vers le bas de l'écran.
- **Freeze Rotation Z** coché : Nova ne tourne pas sur elle-même quand elle touche un coin de mur.
- **Interpolate** : le mouvement est lissé à l'écran.
- **Collision Detection = Continuous** : Nova ne peut pas traverser un mur fin, même si elle va vite.
- **Sleeping Mode = Never Sleep** : Unity continue toujours à vérifier les triggers, même quand Nova est immobile. C'est important pour tomber quand le pont disparaît sous elle.

### Les réglages des blocs (Rigidbody2D Dynamic)
- **Mass = 3** : un bloc est plus lourd que Nova (masse 1). Elle le pousse, mais lentement.
- **Linear Damping = 8** : un frottement fort. Le bloc s'arrête dès que Nova arrête de pousser, au lieu de glisser comme sur de la glace.
- **Gravity Scale = 0** et **Freeze Rotation**, comme pour Nova.

---

## 1.4 Les tags : savoir QUI est entré

Un **tag** est une étiquette qu'on donne à un GameObject (en haut de l'Inspector).

| Tag | Objets | Qui le vérifie |
|---|---|---|
| **Player** | Nova (l'objet principal seulement) | Tous les scripts d'interaction, les virus, les checkpoints, les zones |
| **Block** | Les 2 blocs à pousser | `Pad`, `TrashBin` |
| **Ground** | Les dalles instables et les morceaux du pont | `PlayerFeet` |
| **Void** | La tilemap du vide | `PlayerFeet` |

> **Pourquoi les pieds de Nova (« Feet ») n'ont PAS le tag Player ?** Sinon, chaque trigger verrait entrer Nova **deux fois** (le corps et les pieds). Par exemple, le message de checkpoint s'afficherait en double.

---

## 1.5 Tous les colliders du Level 2 (relevés dans le projet)

| Objet | Composant(s) | Trigger ? | Taille | Rôle |
|---|---|---|---|---|
| **Nova** | Rigidbody2D Dynamic + CapsuleCollider2D | Non | 0,55 × 0,28, décalé de 0,14 vers le haut | Le corps. Il est petit et placé **aux pieds** : en vue de dessus, la tête peut passer devant un mur sans le cogner. |
| **Nova → Feet** (enfant) | CircleCollider2D | Non | rayon 0,08 | Petit point sous les pieds, qui sert à détecter le vide |
| **Walls** (tilemap) | TilemapCollider2D + CompositeCollider2D + Rigidbody2D Static | Non | une forme par case | Les murs, qui bloquent Nova et les blocs |
| **Void** (tilemap) | TilemapCollider2D | **Oui** | une forme par case | Le vide, qui détecte une chute |
| **UnstableTile** (dalles) | BoxCollider2D, tag Ground | **Oui** | 0,8 × 0,8 | Le sol au-dessus du vide |
| **Bridge → Segment_x_y** | BoxCollider2D, tag Ground | **Oui** | un carré par morceau | Le pont du scanner |
| **Door_A_to_B**, **Door_B_to_C** (SlidingDoor) | BoxCollider2D | Non | 3 × 2 | Les portes, qui bloquent le passage tant qu'elles sont actives |
| **LaserGate_C_to_D** | BoxCollider2D | Non | 3 × 2 | Le pare-feu laser, qui bloque le passage |
| **PushBlock** (×2) | Rigidbody2D Dynamic + BoxCollider2D, tag Block | Non | 0,9 × 0,9 | Les blocs à pousser |
| **HoloPad_Left / Right** | BoxCollider2D | **Oui** | 0,5 × 0,5 | Détectent un bloc posé dessus |
| **RecycleBin** (corbeille) | BoxCollider2D | **Oui** | 0,6 × 0,6 | Détecte un bloc poussé dedans |
| **ResetButton**, **Scanner**, **SequenceSwitch** (terminaux) | BoxCollider2D + CircleCollider2D | Box : **non** / Cercle : **oui** | Box : la taille du meuble / cercle : rayon 1,1 | La boîte **bloque** (on ne marche pas sur la machine) et le cercle sert de **zone d'interaction** (« [E] … ») |
| **MemoryDocument** (fichiers) | CircleCollider2D | **Oui** | rayon 1,1 | Zone d'interaction |
| **MemoryFragment** | CircleCollider2D (+ Box sur le socle) | Cercle : **oui** / socle : non | rayon 1 | Zone d'interaction (et le socle bloque) |
| **Checkpoint_A / B / C** | BoxCollider2D | **Oui** | 1,2 × 1,2 | Détecte le passage de Nova |
| **ZoneTrigger** (×4) | BoxCollider2D | **Oui** | 17 × 11 (toute la salle) | Affiche le titre de la salle |
| **Virus**, **VirusCorrupted** | Rigidbody2D Kinematic + CircleCollider2D | **Oui** | rayon 0,32 | Touche Nova, ce qui la fait mourir |
| **Meubles** (serveurs, plantes, tubes…) | BoxCollider2D | Non | à la base du meuble | Obstacles |

### Une astuce à retenir : deux colliders sur le même objet
Le terminal a **une boîte non-trigger** (on ne peut pas marcher dessus) **et un cercle trigger plus grand** (on peut interagir depuis un peu plus loin). Unity appelle `OnTriggerEnter2D` grâce au cercle, pendant que la boîte bloque.

---

## 1.6 Les mécaniques expliquées avec les colliders

**Nova marche contre un mur**
- Le corps de Nova (capsule, non-trigger) touche le mur (non-trigger), donc la physique l'arrête.
- **Aucun code** n'est nécessaire.

**Nova ouvre une porte**
- La porte est un collider **non-trigger** qui bloque.
- Le script fait `porte.SetActive(false)` : l'objet est désactivé, son image **et** son collider disparaissent, et le passage est libre.

**Nova pousse un bloc**
- Nova (Dynamic) avance contre le bloc (Dynamic). La physique transmet la poussée.
- Le bloc entre dans le trigger du HoloPad, qui appelle `Pad.OnTriggerEnter2D` : le pad s'allume.

**Nova tombe dans le vide**
- Le vide est un **trigger** tagué Void. Les dalles et le pont sont des **triggers** tagués Ground, posés **par-dessus**.
- Les pieds de Nova touchent le vide, donc `PlayerFeet.OnTriggerStay2D` est appelée.
- Le script regarde **sous les pieds** : y a-t-il un Ground ?
  - oui : Nova est sur une dalle, rien ne se passe ;
  - non : Nova meurt et revient au checkpoint.
- Quand une dalle disparaît, son collider est désactivé : il n'y a plus de Ground, et Nova tombe.

**Nova touche un virus**
- Le cercle trigger du virus touche Nova, donc `Virus.OnTriggerEnter2D` est appelée, avec un tag Player.
- Le script appelle `Die(...)`.

**Nova s'approche d'un fichier**
- Elle entre dans le cercle trigger (rayon 1,1) : `playerNear = true` et l'invite « [E] Lire le fichier » s'affiche.
- Elle sort du cercle : `playerNear = false` et l'invite disparaît.
- Dans `Update`, si `playerNear` est vrai et qu'on appuie sur E, le dialogue s'ouvre.

---

# PARTIE 2 — Les mots du C# qui reviennent partout

| Code | Explication simple |
|---|---|
| `using UnityEngine;` | « J'utilise les outils d'Unity » (GameObject, Vector2, Debug…). Il est en haut de chaque script. |
| `using UnityEngine.InputSystem;` | Outils pour lire le **clavier** (`Keyboard.current`). |
| `using UnityEngine.Rendering.Universal;` | Outils pour les **lumières 2D** (`Light2D`). |
| `using TMPro;` | Outils pour les **textes** TextMeshPro (`TMP_Text`). |
| `using UnityEngine.SceneManagement;` | Outils pour **changer de scène**. |
| `public class Nom : MonoBehaviour` | Je crée un script nommé « Nom » qu'on peut poser sur un GameObject. Le nom du fichier doit être le même. |
| `public` | La variable est **visible dans l'Inspector** et utilisable par les autres scripts. |
| `private` | La variable est **cachée** : seul ce script l'utilise. |
| `int` / `float` / `bool` / `string` | Nombre entier / nombre à virgule (avec un `f` : `3.5f`) / vrai-faux / texte. |
| `Vector2` / `Vector3` | Une position ou une direction en 2D (x, y) / en 3D (x, y, z). |
| `GameObject` | Un objet de la scène. |
| `Transform` | La position, la rotation et la taille d'un objet. |
| `SpriteRenderer` | Le composant qui affiche l'image. |
| `void Start()` | Appelée **une fois**, au lancement du jeu. |
| `void Awake()` | Appelée une fois, **avant** Start. |
| `void Update()` | Appelée **à chaque image** (environ 60 fois par seconde). |
| `void LateUpdate()` | Appelée à chaque image, **après** tous les Update. |
| `Time.deltaTime` | Temps écoulé depuis l'image précédente (environ 0,016 s). On l'utilise pour faire des minuteurs. |
| `Time.unscaledDeltaTime` | Pareil, mais il continue même quand le jeu est en pause. |
| `GetComponent<X>()` | « Donne-moi le composant X qui est sur le même objet. » |
| `SetActive(true/false)` | Active ou désactive un GameObject : image, collider et scripts. |
| `enabled = false` | Désactive **un seul composant** (par exemple seulement l'image). |
| `CompareTag("Player")` | Vrai si l'objet a le tag Player. |
| `Invoke("Fonction", 2f)` | Appelle la fonction dans 2 secondes. |
| `x = x - Time.deltaTime;` | **Minuteur** : on enlève le temps écoulé. Quand x arrive à 0, le temps est fini. |
| `&&` / `\|\|` / `==` / `!=` | ET / OU / égal à / différent de. |

---

# PARTIE 3 — Les 24 scripts ligne par ligne

Ordre de lecture conseillé : **Player → Level → Puzzles → UI → Effects**.

---

## 3.1 PlayerMovement.cs (Player)
**Rôle** : déplacer Nova avec le clavier et la renvoyer au checkpoint quand elle meurt.
**Posé sur** : Nova.

```csharp
using UnityEngine;
using UnityEngine.InputSystem;
```
- Ligne 1 : outils d'Unity.
- Ligne 2 : outils pour lire le clavier.

```csharp
public class PlayerMovement : MonoBehaviour
{
```
- On crée le script `PlayerMovement`. `MonoBehaviour` signifie qu'on peut le poser sur un objet.

```csharp
    public float speed = 3.5f;
    public bool canMove = true;
    public Transform respawnPoint;
    public GameHUD hud;
    public CameraFollow cameraFollow;
    public Vector2 direction;
```
- `speed` : vitesse de Nova, 3,5 unités par seconde. Modifiable dans l'Inspector.
- `canMove` : vrai si Nova a le droit de bouger. Il devient faux pendant un dialogue ou juste après une mort.
- `respawnPoint` : le point où Nova réapparaît. C'est un objet vide, glissé dans l'Inspector. Les checkpoints le remplacent.
- `hud` : lien vers l'interface, pour afficher un message.
- `cameraFollow` : lien vers la caméra, pour la faire trembler.
- `direction` : direction actuelle (haut, bas, gauche, droite ou rien). Elle est `public` parce que `PlayerAnimation` la lit.

```csharp
    private Rigidbody2D body;
    private float lastDeathTime = -10f;
```
- `body` : le Rigidbody2D de Nova, qu'on récupère dans Start.
- `lastDeathTime` : le moment de la dernière mort. Il vaut -10 au départ pour que la première mort soit possible tout de suite.

```csharp
    void Start()
    {
        body = GetComponent<Rigidbody2D>();
    }
```
- Au lancement, on va chercher le Rigidbody2D posé sur Nova et on le garde dans `body`.

```csharp
    void Update()
    {
        direction = Vector2.zero;
        Keyboard keyboard = Keyboard.current;
```
- À chaque image :
  - on remet la direction à zéro (aucune touche = Nova s'arrête) ;
  - on récupère le clavier dans une variable courte, `keyboard`.

```csharp
        if (canMove)
        {
            if (keyboard.upArrowKey.isPressed || keyboard.wKey.isPressed)
                direction = Vector2.up;
            else if (keyboard.downArrowKey.isPressed || keyboard.sKey.isPressed)
                direction = Vector2.down;
            else if (keyboard.leftArrowKey.isPressed || keyboard.aKey.isPressed)
                direction = Vector2.left;
            else if (keyboard.rightArrowKey.isPressed || keyboard.dKey.isPressed)
                direction = Vector2.right;
        }
```
- On ne lit le clavier **que si** Nova a le droit de bouger.
- Flèche haut **ou** W : la direction devient « haut », (0, 1).
  - `wKey` désigne la **position** de la touche W sur un clavier anglais. Sur un clavier AZERTY, c'est la touche **Z**, donc ZQSD fonctionne.
- `else if` : on ne prend **qu'une seule direction**. Nova ne va pas en diagonale, comme dans un jeu rétro.
- Même principe pour le bas, la gauche et la droite.

```csharp
        body.linearVelocity = direction * speed;
    }
```
- On donne une **vitesse** au Rigidbody2D : la direction multipliée par la vitesse.
- C'est la physique d'Unity qui déplace Nova et l'arrête contre les murs.
- Si `direction` vaut zéro, la vitesse est nulle et Nova s'arrête.

```csharp
    public void Die(string message)
    {
        if (Time.time < lastDeathTime + 1f)
            return;
        lastDeathTime = Time.time;
```
- `Die` est **public** : le virus et les pieds l'appellent. On lui donne le message à afficher.
- Si Nova est déjà morte il y a moins d'une seconde, on **sort** de la fonction (`return`). Cela évite de mourir 2 fois d'affilée.
- Sinon, on note l'heure de cette mort.

```csharp
        transform.position = respawnPoint.position;
        hud.ShowMessage(message);
        cameraFollow.Shake();
```
- On téléporte Nova sur le point de restauration.
- On affiche le message (« Chute dans le vide… »).
- La caméra tremble.

```csharp
        canMove = false;
        GetComponent<SpriteRenderer>().color = Color.red;
        Invoke("EndRespawn", 0.5f);
    }
```
- Nova est bloquée et devient rouge.
- Dans 0,5 seconde, on appelle `EndRespawn`.

```csharp
    void EndRespawn()
    {
        canMove = true;
        GetComponent<SpriteRenderer>().color = Color.white;
    }
}
```
- Nova peut rebouger. Le blanc correspond à la couleur normale de l'image (aucune teinte).

---

## 3.2 PlayerAnimation.cs (Player)
**Rôle** : choisir la bonne image de Nova (repos, marche, interaction) selon sa direction.
**Posé sur** : Nova.

```csharp
public PlayerMovement player;
public SpriteRenderer spriteRenderer;
public GameObject interactionPanel;
```
- `player` : pour lire `direction` et `canMove`.
- `spriteRenderer` : le composant qui affiche l'image de Nova.
- `interactionPanel` : le petit panneau holographique qui apparaît au-dessus de Nova quand on appuie sur E.

```csharp
public Sprite idleDown, idleUp, idleSide, interactSprite;
public Sprite[] walkDown, walkUp, walkSide;
public float frameTime = 0.12f;
```
- 4 images fixes : repos face, repos dos, repos profil, pose d'interaction. Plusieurs variables du même type peuvent être déclarées sur une ligne avec des virgules.
- `Sprite[]` est un **tableau** d'images : les étapes de la marche, pour chaque direction.
- `frameTime` : chaque image de marche reste 0,12 s.

```csharp
private string facing = "down";
private float walkTimer = 0f;
private float interactTimer = 0f;
```
- `facing` : la dernière direction regardée, écrite en texte.
- `walkTimer` : depuis combien de temps Nova marche.
- `interactTimer` : le temps restant de la pose d'interaction.

```csharp
void Update()
{
    if (Keyboard.current.eKey.wasPressedThisFrame && player.canMove)
    {
        interactTimer = 0.4f;
        interactionPanel.SetActive(true);
    }
```
- `wasPressedThisFrame` est vrai **une seule image**, au moment de l'appui (pas tant que la touche reste enfoncée).
- Si on appuie sur E et que Nova peut bouger, la pose d'interaction dure 0,4 s et le panneau s'affiche.

```csharp
    if (interactTimer > 0)
    {
        interactTimer = interactTimer - Time.deltaTime;
        spriteRenderer.sprite = interactSprite;
        if (interactTimer <= 0)
            interactionPanel.SetActive(false);
        return;
    }
```
- Pendant la pose :
  - le minuteur descend et on affiche l'image d'interaction ;
  - quand le temps est fini, on cache le panneau.
- `return` : on s'arrête là pour ne pas écraser l'image avec la marche.

```csharp
    if (player.direction == Vector2.up) facing = "up";
    if (player.direction == Vector2.down) facing = "down";
    if (player.direction == Vector2.left) facing = "left";
    if (player.direction == Vector2.right) facing = "right";
```
- On retient la direction. Si Nova ne bouge pas, aucun `if` n'est vrai : `facing` garde l'ancienne valeur, donc Nova reste tournée du même côté.

```csharp
    spriteRenderer.flipX = (facing == "left");
```
- `flipX` retourne l'image comme dans un miroir. Il vaut vrai seulement si Nova regarde à gauche.
- Il n'y a qu'**une** image de profil, tournée vers la droite, qu'on retourne pour la gauche.

```csharp
    if (player.direction == Vector2.zero)
    {
        walkTimer = 0f;
        if (facing == "up") spriteRenderer.sprite = idleUp;
        else if (facing == "down") spriteRenderer.sprite = idleDown;
        else spriteRenderer.sprite = idleSide;
    }
```
- Nova est immobile : on remet le compteur de marche à 0 et on affiche l'image de repos de la bonne direction. Le dernier `else` couvre la gauche et la droite.

```csharp
    else
    {
        walkTimer = walkTimer + Time.deltaTime;
        int frame = (int)(walkTimer / frameTime);
        if (facing == "up") spriteRenderer.sprite = walkUp[frame % walkUp.Length];
        else if (facing == "down") spriteRenderer.sprite = walkDown[frame % walkDown.Length];
        else spriteRenderer.sprite = walkSide[frame % walkSide.Length];
    }
}
```
- Nova marche : on compte le temps.
- `walkTimer / frameTime` donne le numéro de l'image. Par exemple 0,30 / 0,12 = 2,5, et `(int)` coupe la virgule : on obtient 2.
- `%` (modulo) donne le **reste de la division**. Avec 4 images, on obtient 0, 1, 2, 3, 0, 1, 2, 3… : l'animation **boucle**.
- `walkUp.Length` est le nombre d'images dans le tableau.

---

## 3.3 PlayerFeet.cs (Player)
**Rôle** : faire tomber Nova si elle marche sur le vide sans dalle sous les pieds.
**Posé sur** : l'enfant « Feet » de Nova (CircleCollider2D de rayon 0,08, non-trigger).

```csharp
public PlayerMovement player;
```
- Le lien vers Nova, pour appeler `Die`.

```csharp
void OnTriggerStay2D(Collider2D other)
{
    if (other.CompareTag("Void") && IsOnGround() == false)
    {
        player.Die("Chute dans le vide : restauration...");
    }
}
```
- `OnTriggerStay2D` est appelée **à chaque image** tant que les pieds sont dans un trigger.
- On regarde si ce trigger est le **vide** (tag Void) **et** s'il n'y a **pas** de sol sous les pieds.
- Si les deux sont vrais, Nova meurt avec ce message.
- On utilise **Stay** et pas Enter : si une dalle disparaît alors que Nova est déjà sur le vide, il faut le remarquer **maintenant**, pas seulement au moment où elle est entrée.

```csharp
bool IsOnGround()
{
    Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, 0.08f);
```
- Cette fonction **renvoie** un `bool` (vrai ou faux).
- `OverlapCircleAll` demande à Unity : « Donne-moi **tous** les colliders qui touchent un cercle de rayon 0,08 à la position des pieds. » On obtient un tableau.

```csharp
    foreach (Collider2D hit in hits)
    {
        if (hit.CompareTag("Ground"))
            return true;
    }
    return false;
}
```
- `foreach` passe en revue **chaque** collider trouvé.
- Si l'un d'eux est du sol (une dalle ou le pont), on répond « oui » tout de suite.
- Si on a tout regardé sans rien trouver, on répond « non ».

**Pourquoi ne pas simplement compter les entrées et sorties de dalles ?** Quand le pont est **désactivé**, Unity n'appelle pas toujours `OnTriggerExit2D` : un compteur resterait faux et Nova marcherait dans le vide. Regarder directement sous les pieds donne **toujours** la bonne réponse.

---

## 3.4 CameraFollow.cs (Player)
**Rôle** : la caméra suit Nova en douceur, sans sortir du niveau, et peut trembler.
**Posé sur** : Main Camera.

```csharp
public Transform player;
public float smoothSpeed = 5f;
public float minX = 8f;
public float maxX = 11f;
public float minY = 4.5f;
public float maxY = 47.5f;
private float shakeTime = 0f;
```
- `player` : la cible à suivre.
- `smoothSpeed` : plus la valeur est grande, plus la caméra rattrape vite Nova.
- `minX` à `maxY` : les **limites** de la caméra, pour ne jamais montrer l'extérieur du niveau.
- `shakeTime` : le temps de tremblement restant.

```csharp
void Start()
{
    transform.position = new Vector3(player.position.x, player.position.y, -10f);
}
```
- Au début, la caméra se place **directement** sur Nova.
- z = -10 : en 2D, la caméra doit être **devant** la scène pour la voir.

```csharp
void LateUpdate()
{
    float x = Mathf.Clamp(player.position.x, minX, maxX);
    float y = Mathf.Clamp(player.position.y + 0.5f, minY, maxY);
    Vector3 target = new Vector3(x, y, -10f);
```
- On utilise `LateUpdate` : la caméra bouge **après** Nova, ce qui évite les tremblements.
- `Mathf.Clamp(valeur, min, max)` **bloque** la valeur entre min et max. Par exemple `Clamp(15, 8, 11)` donne 11.
- `+ 0.5f` vise un peu au-dessus des pieds de Nova.
- `target` est la position voulue.

```csharp
    transform.position = Vector3.Lerp(transform.position, target, smoothSpeed * Time.deltaTime);
```
- `Lerp(A, B, t)` donne un point **entre** A et B. Avec t ≈ 0,08, la caméra fait 8 % du chemin à chaque image : elle **glisse** vers Nova au lieu de sauter.

```csharp
    if (shakeTime > 0)
    {
        shakeTime = shakeTime - Time.deltaTime;
        transform.position = transform.position + new Vector3(Random.Range(-0.1f, 0.1f), Random.Range(-0.1f, 0.1f), 0f);
    }
}
```
- Si un tremblement est en cours, le minuteur descend et la caméra est décalée **au hasard** de 0,1 au maximum. Cela produit l'effet de secousse.

```csharp
public void Shake()
{
    shakeTime = 0.3f;
}
```
- Les autres scripts appellent `Shake()` pour lancer 0,3 s de tremblement.

---

## 3.5 LevelStart.cs (Level)
**Rôle** : préparer le début du niveau et lancer le dialogue d'accueil.
**Posé sur** : l'objet LevelStart.

```csharp
public string[] introLines;
public DialogueBox dialogueBox;
```
- `introLines` : les phrases d'accueil, écrites dans l'Inspector sous la forme « NOM : texte ».
- `dialogueBox` : la boîte qui les affiche.

```csharp
void Awake()
{
    PlayerPrefs.SetInt("fragments", 1);
}
```
- `PlayerPrefs` est une petite **sauvegarde** sur l'ordinateur. On enregistre « fragments = 1 », puisque Nova a déjà trouvé le fragment du Level 1.
- On le fait dans `Awake`, **avant** le `Start` du HUD qui lit cette valeur.

```csharp
void Start()
{
    Invoke("PlayIntro", 1.2f);
}

void PlayIntro()
{
    dialogueBox.Show(introLines);
}
```
- On attend 1,2 seconde, le temps de voir le décor, puis on affiche le dialogue.

---

## 3.6 ZoneTitle.cs (Level)
**Rôle** : afficher le nom de la salle et l'objectif quand Nova entre.
**Posé sur** : chaque ZoneTrigger (une grande boîte trigger de 17 × 11 qui couvre la salle).

```csharp
public string title;
public string subtitle;
public string objective;
public GameHUD hud;
```
- Les textes à afficher, écrits dans l'Inspector, et le lien vers le HUD.

```csharp
void OnTriggerEnter2D(Collider2D other)
{
    if (other.CompareTag("Player") && hud.currentZone != title)
    {
        hud.ShowZone(title, subtitle, objective);
    }
}
```
- Quand un objet **entre** dans la salle, on vérifie que c'est Nova **et** que ce n'est pas déjà la salle affichée.
- Le deuxième test évite de réafficher le titre quand Nova fait un aller-retour à la frontière entre deux salles.

---

## 3.7 CheckpointZone.cs (Level)
**Rôle** : quand Nova passe dessus, ce point devient son nouveau point de réapparition.
**Posé sur** : Checkpoint_A_Boot, Checkpoint_B_Archive, Checkpoint_C_Corrupted (BoxCollider2D trigger de 1,2 × 1,2).

```csharp
public PlayerMovement player;
public Transform spawnPoint;
public SpriteRenderer hologram;
public GameHUD hud;
public bool activated = false;
```
- `spawnPoint` : l'endroit exact où Nova réapparaîtra.
- `hologram` : l'hologramme de Nova au-dessus du checkpoint.
- `activated` : vrai une fois que le checkpoint a été utilisé.

```csharp
void OnTriggerEnter2D(Collider2D other)
{
    if (other.CompareTag("Player") && activated == false)
    {
        activated = true;
        player.respawnPoint = spawnPoint;
        hologram.color = new Color(0.75f, 1f, 1f, 0.95f);
        hud.ShowMessage("Point de restauration synchronisé");
    }
}
```
- Si Nova entre **pour la première fois** :
  - on note qu'il est activé ;
  - **la ligne clé** : on remplace le point de réapparition de Nova par celui-ci ;
  - l'hologramme devient cyan clair. `Color(rouge, vert, bleu, transparence)` prend des valeurs entre 0 et 1 ;
  - un message s'affiche.

---

## 3.8 Virus.cs (Level)
**Rôle** : un ennemi qui fait des allers-retours. S'il touche Nova, elle meurt.
**Posé sur** : chaque virus (Rigidbody2D Kinematic et CircleCollider2D trigger de rayon 0,32).

```csharp
public Vector2 pointA;
public Vector2 pointB;
public float speed = 1.3f;
public float waitTime = 0.5f;
public bool glitchMove = false;
```
- Les deux bouts du trajet, la vitesse et la pause à chaque bout.
- `glitchMove` : s'il est coché, le virus avance par **sauts** au lieu de glisser (virus corrompu).

```csharp
private Vector2 target;
private float waitTimer = 0f;
private float jumpTimer = 0f;
```
- `target` : le point vers lequel il va.
- Deux minuteurs : un pour la pause, un pour les sauts.

```csharp
void Start()
{
    transform.position = pointA;
    target = pointB;
}
```
- Le virus commence au point A et part vers le point B.

```csharp
void Update()
{
    if (waitTimer > 0)
    {
        waitTimer = waitTimer - Time.deltaTime;
        return;
    }
```
- S'il est en pause, le minuteur descend et on ne fait rien d'autre (`return`).

```csharp
    if (glitchMove)
    {
        jumpTimer = jumpTimer - Time.deltaTime;
        if (jumpTimer <= 0)
        {
            jumpTimer = 0.32f;
            transform.position = Vector2.MoveTowards(transform.position, target, speed * 0.32f);
        }
    }
```
- Virus corrompu : toutes les 0,32 s, il fait d'un coup le chemin qu'il aurait parcouru en 0,32 s.
- `MoveTowards(départ, arrivée, distance max)` avance vers la cible **sans jamais la dépasser**.

```csharp
    else
    {
        transform.position = Vector2.MoveTowards(transform.position, target, speed * Time.deltaTime);
    }
```
- Virus normal : il avance un tout petit peu à chaque image, ce qui donne un mouvement fluide.

```csharp
    if ((Vector2)transform.position == target)
    {
        waitTimer = waitTime;
        if (target == pointA)
            target = pointB;
        else
            target = pointA;
    }
}
```
- `(Vector2)` convertit la position 3D en position 2D pour pouvoir la comparer à la cible.
- Une fois arrivé : pause, puis on **échange** la cible (A devient B, B devient A). C'est l'aller-retour.

```csharp
void OnTriggerEnter2D(Collider2D other)
{
    if (other.CompareTag("Player"))
    {
        other.GetComponent<PlayerMovement>().Die("Infection détectée : restauration...");
    }
}
```
- Si Nova touche le cercle du virus, on prend **son** script `PlayerMovement` avec `GetComponent` et on appelle `Die`.
- Le virus n'a donc pas besoin de variable vers Nova : c'est `other` qui la donne.

---

## 3.9 MemoryFile.cs (Level)
**Rôle** : un fichier qu'on lit avec E. Il donne un indice, et le premier ouvre la porte A.
**Posé sur** : MemoryLog_01, 02, 03 (CircleCollider2D trigger de rayon 1,1).

```csharp
public string[] lines;
public DialogueBox dialogueBox;
public GameHUD hud;
public PlayerMovement player;
public SpriteRenderer visual;
public GameObject doorToOpen;
public string doorMessage;
```
- `lines` : le texte du fichier.
- `visual` : l'image du fichier, qui devient pâle une fois lu.
- `doorToOpen` : la porte à ouvrir après la lecture. Elle n'est remplie que pour le fichier 1 ; pour les autres, la case est vide (`null`).

```csharp
private bool playerNear = false;
private bool isRead = false;
private bool reading = false;
```
- `playerNear` : Nova est dans le cercle.
- `isRead` : le fichier a déjà été lu une fois.
- `reading` : le dialogue de ce fichier est ouvert en ce moment.

```csharp
void OnTriggerEnter2D(Collider2D other)
{
    if (other.CompareTag("Player"))
    {
        playerNear = true;
        if (isRead)
            hud.ShowPrompt("Relire le fichier");
        else
            hud.ShowPrompt("Lire le fichier corrompu");
    }
}
```
- Nova entre dans le cercle : on le note et on affiche l'invite. Le texte change si le fichier a déjà été lu.

```csharp
void OnTriggerExit2D(Collider2D other)
{
    if (other.CompareTag("Player"))
    {
        playerNear = false;
        hud.HidePrompt();
    }
}
```
- Nova sort du cercle : on le note et on cache l'invite.
- **Ce couple Enter/Exit avec `playerNear` se retrouve dans tous les objets interactifs** (bouton, scanner, terminal, fragment).

```csharp
void Update()
{
    if (playerNear && player.canMove && Keyboard.current.eKey.wasPressedThisFrame)
    {
        dialogueBox.Show(lines);
        reading = true;
    }
```
- Trois conditions en même temps : Nova est à côté, elle peut bouger (pas déjà en dialogue) et on vient d'appuyer sur E. Alors on ouvre le dialogue et on note qu'on est en train de lire.

```csharp
    if (reading && dialogueBox.isOpen == false)
    {
        reading = false;
```
- On était en train de lire, et la boîte est maintenant fermée : la lecture vient de se terminer.

```csharp
        if (isRead == false)
        {
            isRead = true;
            hud.AddClue();
            hud.ShowPrompt("Relire le fichier");
            visual.color = new Color(0.65f, 0.7f, 0.95f, 0.75f);
```
- **Seulement la première fois** :
  - on ajoute un indice (0/3 devient 1/3) ;
  - on change l'invite ;
  - le fichier devient bleu pâle et un peu transparent, pour montrer qu'il est lu.

```csharp
            if (doorToOpen != null)
            {
                doorToOpen.SetActive(false);
                hud.ShowMessage(doorMessage);
            }
        }
    }
}
```
- S'il y a une porte reliée (`!= null` veut dire « la case n'est pas vide »), on la **désactive** : l'image et le collider disparaissent, et le passage est libre.

---

## 3.10 Fragment.cs (Level)
**Rôle** : le fragment de mémoire. On le prend avec E, la révélation s'affiche, puis le Level 3 se charge.
**Posé sur** : MemoryFragment (CircleCollider2D trigger de rayon 1).

```csharp
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
```
- `TMPro` pour le texte de l'écran noir, `SceneManagement` pour charger le Level 3.

```csharp
public string[] revelationLines;
public DialogueBox dialogueBox;
public GameHUD hud;
public PlayerMovement player;
public CameraFollow cameraFollow;
public GameObject crystal;
public GameObject memoryHologram;
public GameObject blackScreen;
public GameObject captionObject;
public TMP_Text captionText;
```
- `revelationLines` : le texte de la révélation.
- `crystal` : le cristal qu'on cache.
- `memoryHologram` : l'hologramme du souvenir qu'on montre.
- `blackScreen` : l'écran noir de fin.
- `captionObject` et `captionText` : le texte au centre de l'écran noir.

```csharp
private bool playerNear = false;
private bool collected = false;
private bool endStarted = false;
```
- `collected` : le fragment est pris.
- `endStarted` : la fin a commencé. Ces deux booléens servent à **enchaîner les étapes dans l'ordre**.

```csharp
void OnTriggerEnter2D(Collider2D other)
{
    if (other.CompareTag("Player") && collected == false)
    {
        playerNear = true;
        hud.ShowPrompt("Récupérer le fragment de mémoire");
    }
}

void OnTriggerExit2D(Collider2D other)
{
    if (other.CompareTag("Player"))
    {
        playerNear = false;
        hud.HidePrompt();
    }
}
```
- Même principe que le fichier. L'invite n'est affichée que si le fragment n'est pas encore pris.

```csharp
void Update()
{
    if (playerNear && collected == false && player.canMove && Keyboard.current.eKey.wasPressedThisFrame)
    {
        collected = true;
        crystal.SetActive(false);
        memoryHologram.SetActive(true);
        hud.HidePrompt();
        cameraFollow.Shake();
```
- **Étape 1**, avec E :
  - on note que le fragment est pris ;
  - le cristal disparaît et l'hologramme apparaît ;
  - l'invite se cache et la caméra tremble.

```csharp
        PlayerPrefs.SetInt("fragments", 2);
        hud.SetFragments(2);
        hud.ShowMessage("Fragment de mémoire restauré : 2/3");
        dialogueBox.Show(revelationLines);
    }
```
- On **sauvegarde** 2 fragments, on met à jour l'affichage (2/3), un message s'affiche et la révélation commence.

```csharp
    if (collected && endStarted == false && dialogueBox.isOpen == false)
    {
        endStarted = true;
        player.canMove = false;
        blackScreen.SetActive(true);
        captionObject.SetActive(true);
        captionText.text = "Pourquoi ai-je effacé ma propre mémoire ?";
        Invoke("ShowLevelTitle", 3f);
        Invoke("LoadNextLevel", 5f);
    }
}
```
- **Étape 2** : le fragment est pris, la fin n'a pas encore commencé et la révélation est terminée (boîte fermée).
  - On ne le fait qu'une fois.
  - Nova est bloquée.
  - L'écran noir s'affiche avec la question.
  - On programme deux actions : le titre dans 3 s, et le chargement du niveau dans 5 s.

```csharp
void ShowLevelTitle()
{
    captionText.text = "LEVEL 3 : THE FINAL TRUTH";
}

void LoadNextLevel()
{
    SceneManager.LoadScene("Level3_FinalTruth");
}
```
- On change le texte, puis on **charge la scène** du Level 3. Elle doit être ajoutée dans *File → Build Profiles / Build Settings*, ce qui est le cas (index 2).

---

## 3.11 FallingTile.cs (Puzzles)
**Rôle** : une dalle au-dessus du vide. Elle se fissure quand Nova marche dessus, disparaît, puis revient.
**Posé sur** : chaque UnstableTile (BoxCollider2D trigger de 0,8 × 0,8, tag **Ground**).

```csharp
public SpriteRenderer visual;
public Sprite normalSprite;
public Sprite crackedSprite;
public float crackTime = 0.9f;
public float goneTime = 2.4f;
```
- L'image de la dalle, sa version normale et sa version fissurée.
- 0,9 s avant de disparaître, 2,4 s avant de revenir.

```csharp
private Collider2D tileCollider;
private string state = "solid";
private float timer = 0f;
private Vector3 startPosition;
```
- `tileCollider` : le trigger Ground de la dalle.
- `state` : l'**état** de la dalle, écrit en texte : « solid » (solide), « cracking » (se fissure) ou « gone » (disparue).
- `timer` : un minuteur.
- `startPosition` : la position de départ de l'image, pour la remettre en place après le tremblement.

```csharp
void Start()
{
    tileCollider = GetComponent<Collider2D>();
    startPosition = visual.transform.localPosition;
}
```
- On récupère le collider et on retient la position de l'image.

```csharp
void OnTriggerEnter2D(Collider2D other)
{
    if (other.CompareTag("Player") && state == "solid")
    {
        state = "cracking";
        timer = crackTime;
        visual.sprite = crackedSprite;
    }
}
```
- Nova marche sur une dalle **solide** : elle passe à « cracking », le compte à rebours démarre et l'image devient fissurée.

```csharp
void Update()
{
    if (state == "cracking")
    {
        timer = timer - Time.deltaTime;
        visual.transform.localPosition = startPosition + new Vector3(Random.Range(-0.04f, 0.04f), Random.Range(-0.04f, 0.04f), 0f);
```
- Pendant la fissure, le minuteur descend et l'image **tremble** (petit décalage au hasard).

```csharp
        if (timer <= 0)
        {
            state = "gone";
            timer = goneTime;
            visual.enabled = false;
            tileCollider.enabled = false;
            visual.transform.localPosition = startPosition;
        }
    }
```
- Temps écoulé : la dalle passe à « gone ».
- On **cache l'image** et on **désactive le collider**. Le sol tagué Ground n'existe plus, donc `PlayerFeet` ne le trouve plus et Nova tombe si elle est dessus.
- On remet l'image à sa place.
- On utilise `enabled` sur les composants et **pas** `SetActive(false)` sur l'objet : si l'objet était désactivé, ce script s'arrêterait aussi et la dalle ne pourrait plus revenir.

```csharp
    else if (state == "gone")
    {
        timer = timer - Time.deltaTime;
        if (timer <= 0)
        {
            state = "solid";
            visual.sprite = normalSprite;
            visual.enabled = true;
            tileCollider.enabled = true;
        }
    }
}
```
- Après 2,4 s, la dalle **revient** : état solide, image normale, image et collider réactivés.

---

## 3.12 PushableBlock.cs (Puzzles)
**Rôle** : remettre un bloc à sa place de départ. La **poussée** n'est pas dans ce script : c'est la physique.
**Posé sur** : chaque PushBlock (Rigidbody2D Dynamic et BoxCollider2D de 0,9 × 0,9, tag Block).

```csharp
private Vector3 startPosition;

void Start()
{
    startPosition = transform.position;
}
```
- Au lancement, on retient où est le bloc.

```csharp
public void ResetPosition()
{
    GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
    transform.position = startPosition;
}
```
- On **arrête** le bloc (vitesse 0, sinon il continuerait à glisser) et on le **téléporte** à sa place de départ.
- Fonction `public` : le bouton rouge et la corbeille l'appellent.

---

## 3.13 Pad.cs (Puzzles)
**Rôle** : un HoloPad qui s'allume quand un bloc est posé dessus.
**Posé sur** : HoloPad_Left et HoloPad_Right (BoxCollider2D trigger de 0,5 × 0,5).

```csharp
public bool isPressed = false;
public SpriteRenderer visual;
public Light2D glow;
```
- `isPressed` : un bloc est dessus. Cette variable est lue par `PadDoor`.
- `visual` et `glow` : l'image et la lumière du pad.

```csharp
void OnTriggerEnter2D(Collider2D other)
{
    if (other.CompareTag("Block"))
    {
        isPressed = true;
        visual.color = new Color(0.45f, 1f, 1f, 1f);
        glow.intensity = 1.1f;
    }
}
```
- Un **bloc** (pas Nova : on vérifie le tag Block) entre : le pad est pressé, il devient cyan et la lumière s'allume.

```csharp
void OnTriggerExit2D(Collider2D other)
{
    if (other.CompareTag("Block"))
    {
        isPressed = false;
        visual.color = new Color(0.55f, 0.6f, 1f, 0.85f);
        glow.intensity = 0f;
    }
}
```
- Le bloc sort : le pad n'est plus pressé, il redevient bleu pâle et la lumière s'éteint.

---

## 3.14 PadDoor.cs (Puzzles)
**Rôle** : la porte de la zone B s'ouvre quand les deux pads ont un bloc.
**Posé sur** : Door_B_to_C (la porte elle-même).

```csharp
public Pad pad1;
public Pad pad2;
public GameHUD hud;
public CameraFollow cameraFollow;
public string message = "Les deux HoloPads sont actifs : passage libéré";
```
- Les deux pads à surveiller, le HUD, la caméra et le message.

```csharp
void Update()
{
    if (pad1.isPressed && pad2.isPressed)
    {
        hud.ShowMessage(message);
        cameraFollow.Shake();
        gameObject.SetActive(false);
    }
}
```
- À chaque image, on regarde si **les deux** pads sont pressés (`&&` = ET).
- Si oui : message, tremblement, puis la porte **se désactive elle-même** (`gameObject` = l'objet qui porte ce script).
- Une fois désactivé, le script ne tourne plus : ce bloc de code ne s'exécute donc qu'une seule fois.

---

## 3.15 ResetButton.cs (Puzzles)
**Rôle** : un bouton rouge qui remet tous les blocs à leur place avec E.
**Posé sur** : ResetButton (BoxCollider2D qui bloque et CircleCollider2D trigger de rayon 1,1).

```csharp
public PushableBlock[] blocks;
public GameHUD hud;
public PlayerMovement player;
private bool playerNear = false;
```
- `blocks` : un **tableau** avec les 2 blocs de la salle, glissés dans l'Inspector.

```csharp
void OnTriggerEnter2D(Collider2D other) { ... playerNear = true;  hud.ShowPrompt("Réinitialiser les blocs"); }
void OnTriggerExit2D(Collider2D other)  { ... playerNear = false; hud.HidePrompt(); }
```
- Même principe que le fichier mémoire : on affiche ou on cache l'invite selon que Nova est à côté ou non.

```csharp
void Update()
{
    if (playerNear && player.canMove && Keyboard.current.eKey.wasPressedThisFrame)
    {
        for (int i = 0; i < blocks.Length; i++)
        {
            blocks[i].ResetPosition();
        }
        hud.ShowMessage("Blocs réinitialisés");
    }
}
```
- Avec E à côté du bouton :
  - la **boucle for** répète pour i = 0, puis 1, tant que i est plus petit que le nombre de blocs ;
  - `blocks[i]` désigne le bloc numéro i, et on appelle sa fonction `ResetPosition()` ;
  - un message s'affiche.

---

## 3.16 TrashBin.cs (Puzzles)
**Rôle** : un bloc poussé dans la corbeille retourne à sa place.
**Posé sur** : RecycleBin (BoxCollider2D trigger de 0,6 × 0,6).

```csharp
public GameHUD hud;

void OnTriggerEnter2D(Collider2D other)
{
    if (other.CompareTag("Block"))
    {
        other.GetComponent<PushableBlock>().ResetPosition();
        hud.ShowMessage("Bloc supprimé puis restauré");
    }
}
```
- Un bloc entre dans la corbeille : on récupère **son** script `PushableBlock` et on le remet à sa place, avec un message.
- C'est le script le plus court du projet : un trigger, un tag, une action.

---

## 3.17 ScanScreen.cs (Puzzles)
**Rôle** : avec E, le pont invisible apparaît 8 secondes, puis clignote et disparaît.
**Posé sur** : Scanner (BoxCollider2D qui bloque et CircleCollider2D trigger de rayon 1,1).

```csharp
public GameObject bridge;
public float showTime = 8f;
public GameHUD hud;
public PlayerMovement player;
private bool playerNear = false;
private float timer = 0f;
```
- `bridge` : l'objet Bridge, qui contient tous les morceaux (Segment_x_y, triggers tagués Ground). Il est **désactivé au départ**.
- `showTime` : la durée d'affichage.
- `timer` : le temps restant.

```csharp
OnTriggerEnter2D / OnTriggerExit2D  ->  playerNear + invite "Scanner le secteur"
```
- Même principe que les autres objets interactifs.

```csharp
void Update()
{
    if (playerNear && player.canMove && Keyboard.current.eKey.wasPressedThisFrame)
    {
        bridge.SetActive(true);
        ShowBridge(true);
        timer = showTime;
        hud.ShowMessage("Scan : un passage se matérialise... mémorise-le !");
    }
```
- Avec E :
  - le pont est **activé**, et avec lui ses images et ses colliders Ground ;
  - on s'assure que toutes ses images sont visibles ;
  - le minuteur démarre et un message s'affiche.

```csharp
    if (timer > 0)
    {
        timer = timer - Time.deltaTime;
        if (timer <= 0)
        {
            bridge.SetActive(false);
        }
```
- Le minuteur descend. À zéro, le pont est **désactivé** : plus de sol, et Nova tombe si elle est encore dessus.

```csharp
        else if (timer < 1.5f)
        {
            bool visible = (int)(timer * 10) % 2 == 0;
            ShowBridge(visible);
        }
    }
}
```
- Pendant la dernière seconde et demie, le pont **clignote** pour prévenir le joueur.
- `timer * 10` change de nombre entier tous les dixièmes de seconde, et `% 2 == 0` est vrai un dixième sur deux : visible, caché, visible, caché…

```csharp
void ShowBridge(bool visible)
{
    SpriteRenderer[] parts = bridge.GetComponentsInChildren<SpriteRenderer>();
    for (int i = 0; i < parts.Length; i++)
    {
        parts[i].enabled = visible;
    }
}
```
- `GetComponentsInChildren` récupère **toutes** les images des morceaux du pont.
- On les affiche ou on les cache **sans toucher aux colliders** : pendant le clignotement, le pont reste solide même quand on ne le voit pas.

---

## 3.18 Terminal.cs (Puzzles)
**Rôle** : un des 4 terminaux (A, B, C, D). Avec E, il envoie sa lettre à `TerminalCode`.
**Posé sur** : chaque SequenceSwitch (BoxCollider2D qui bloque et CircleCollider2D trigger de rayon 1,1).

```csharp
public string letter = "A";
public TerminalCode code;
public SpriteRenderer visual;
public Light2D glow;
public GameHUD hud;
public PlayerMovement player;
private bool playerNear = false;
```
- `letter` : la lettre de ce terminal, changée dans l'Inspector pour chacun.
- `code` : le script qui vérifie l'ordre.
- `visual` et `glow` : l'image et la lumière, qui changent de couleur.

```csharp
OnTriggerEnter2D -> playerNear = true;  hud.ShowPrompt("Activer le terminal " + letter);
OnTriggerExit2D  -> playerNear = false; hud.HidePrompt();
```
- Le `+` **colle deux textes** : on obtient « Activer le terminal C ».

```csharp
void Update()
{
    if (playerNear && player.canMove && Keyboard.current.eKey.wasPressedThisFrame)
    {
        code.Press(this);
    }
}
```
- Avec E, on prévient `TerminalCode`. `this` veut dire « **moi**, ce terminal-ci » : le code saura quelle lettre a été tapée et quel terminal colorer.

```csharp
public void SetColor(Color color)
{
    visual.color = color;
    glow.color = color;
}
```
- Change la couleur de l'image et de la lumière (cyan = bon, rouge = erreur).

---

## 3.19 TerminalCode.cs (Puzzles)
**Rôle** : vérifier que les terminaux sont activés dans l'ordre **C, A, D, B**. Si c'est réussi, le laser disparaît.
**Posé sur** : TerminalCode (sous PuzzleControllers, sans collider).

```csharp
public string correctCode = "CADB";
public Terminal[] terminals;
public GameObject laserGate;
public GameHUD hud;
public CameraFollow cameraFollow;
private string entered = "";
private bool solved = false;
```
- `correctCode` : le bon ordre, trouvé grâce aux indices des 3 fichiers.
- `terminals` : les 4 terminaux, pour les colorer tous en même temps.
- `laserGate` : le laser à désactiver.
- `entered` : les lettres tapées jusqu'ici, par exemple « CA ».
- `solved` : vrai une fois l'énigme réussie.

```csharp
public void Press(Terminal terminal)
{
    if (solved)
        return;
    entered = entered + terminal.letter;
```
- Si l'énigme est déjà réussie, on ne fait plus rien.
- Sinon, on **ajoute** la lettre : "" devient "C", puis "CA", etc.

```csharp
    if (correctCode.StartsWith(entered))
    {
        terminal.SetColor(Color.cyan);
```
- `StartsWith` : est-ce que "CADB" **commence par** ce qu'on a tapé ?
  - "C" : oui. "CA" : oui. "CD" : non.
- Si oui, c'est un bon début : ce terminal devient cyan.

```csharp
        if (entered == correctCode)
        {
            solved = true;
            laserGate.SetActive(false);
            hud.ShowMessage("Séquence validée : pare-feu désactivé");
            cameraFollow.Shake();
        }
    }
```
- Si on a tapé **tout** le code : c'est réussi. Le laser est désactivé (son collider aussi, donc le passage est libre), un message s'affiche et la caméra tremble.

```csharp
    else
    {
        for (int i = 0; i < terminals.Length; i++)
        {
            terminals[i].SetColor(Color.red);
        }
        entered = "";
        hud.ShowMessage("SÉQUENCE INVALIDE : réinitialisation");
        cameraFollow.Shake();
        Invoke("ResetColors", 0.8f);
    }
}
```
- Mauvaise lettre :
  - **tous** les terminaux passent au rouge (boucle for) ;
  - on efface ce qui a été tapé, avec un message et un tremblement ;
  - dans 0,8 s, les couleurs reviennent à la normale.

```csharp
void ResetColors()
{
    for (int i = 0; i < terminals.Length; i++)
    {
        terminals[i].SetColor(new Color(0.8f, 0.8f, 1f, 1f));
    }
}
```
- Remet les 4 terminaux en blanc bleuté, leur couleur normale.

---

## 3.20 GameHUD.cs (UI)
**Rôle** : l'interface. Tous les scripts passent par lui pour afficher un texte.
**Posé sur** : l'objet HUD du Canvas.

```csharp
using TMPro;
using UnityEngine;
```
- TextMeshPro pour les textes.

```csharp
public TMP_Text fragmentsText;
public TMP_Text cluesText;
public TMP_Text objectiveText;
public GameObject zoneObject;
public TMP_Text zoneTitleText;
public TMP_Text zoneSubtitleText;
public GameObject messageObject;
public TMP_Text messageText;
public GameObject promptObject;
public TMP_Text promptText;
```
- Les **textes** (`TMP_Text`) qu'on modifie : fragments, indices, objectif, titre et sous-titre de la zone, message, invite.
- Les **objets** (`GameObject`) qu'on affiche ou qu'on cache : le bloc du titre de zone, le bloc du message, le bloc de l'invite.

```csharp
public string currentZone = "";
private int clues = 0;
private float zoneTimer = 0f;
private float messageTimer = 0f;
```
- `currentZone` : le titre de la zone affichée, lu par `ZoneTitle`.
- `clues` : le nombre d'indices lus.
- Deux minuteurs : un pour cacher le titre, un pour cacher le message.

```csharp
void Start()
{
    SetFragments(PlayerPrefs.GetInt("fragments", 1));
    cluesText.text = "INDICES  0/3";
    zoneObject.SetActive(false);
    messageObject.SetActive(false);
    promptObject.SetActive(false);
}
```
- On lit la sauvegarde. `GetInt("fragments", 1)` renvoie 1 si rien n'est encore sauvegardé.
- Les indices sont à 0/3 et tout est caché au départ.

```csharp
void Update()
{
    if (zoneTimer > 0)
    {
        zoneTimer = zoneTimer - Time.unscaledDeltaTime;
        if (zoneTimer <= 0)
            zoneObject.SetActive(false);
    }
    if (messageTimer > 0)
    {
        messageTimer = messageTimer - Time.unscaledDeltaTime;
        if (messageTimer <= 0)
            messageObject.SetActive(false);
    }
}
```
- Deux minuteurs qui cachent le titre et le message quand leur temps est fini.
- On utilise `unscaledDeltaTime` parce que pendant un dialogue le jeu est en pause (`timeScale = 0`) et que `deltaTime` vaudrait 0 : le message ne disparaîtrait jamais.

```csharp
public void ShowZone(string title, string subtitle, string objective)
{
    currentZone = title;
    zoneTitleText.text = title;
    zoneSubtitleText.text = subtitle;
    objectiveText.text = "> " + objective;
    zoneObject.SetActive(true);
    zoneTimer = 3.5f;
}
```
- On écrit les textes, on affiche le titre et on lance un minuteur de 3,5 s.

```csharp
public void ShowMessage(string text)
{
    messageText.text = text;
    messageObject.SetActive(true);
    messageTimer = 2.6f;
}
```
- Affiche un message pendant 2,6 s.

```csharp
public void ShowPrompt(string text)
{
    promptText.text = "[E]  " + text;
    promptObject.SetActive(true);
}
```
- Affiche l'invite, avec « [E] » ajouté devant.

```csharp
public void HidePrompt()
{
    if (promptObject != null)
        promptObject.SetActive(false);
}
```
- Cache l'invite.
- `!= null` vérifie que l'objet existe encore : au chargement du Level 3, l'interface est détruite avant que le fragment n'appelle cette fonction. Sans ce test, il y avait une erreur rouge dans la console.

```csharp
public void AddClue()
{
    clues = clues + 1;
    cluesText.text = "INDICES  " + clues + "/3";
}

public void SetFragments(int fragments)
{
    fragmentsText.text = "FRAGMENTS  " + fragments + "/3";
}
```
- `AddClue` : un indice de plus, et on réécrit le texte. Le `+` colle le nombre dans le texte.
- `SetFragments` : réécrit le nombre de fragments.

---

## 3.21 DialogueBox.cs (UI)
**Rôle** : afficher un dialogue lettre par lettre. E passe à la suite. Le jeu est en pause pendant ce temps.
**Posé sur** : l'objet DialogueBox du Canvas.

```csharp
public GameObject panel;
public TMP_Text nameText;
public TMP_Text messageText;
public GameObject continueHint;
public PlayerMovement player;
public float lettersPerSecond = 48f;
public bool isOpen = false;
```
- `panel` : la boîte entière.
- `nameText` : qui parle. `messageText` : ce qui est dit.
- `continueHint` : la petite flèche « E > », affichée quand la phrase est complète.
- `lettersPerSecond` : la vitesse d'écriture.
- `isOpen` : un dialogue est affiché. Cette variable est lue par MemoryFile et Fragment.

```csharp
private string[] lines;
private int lineIndex = 0;
private string currentText = "";
private float letters = 0f;
private int openFrame = -1;
private int closeFrame = -1;
```
- `lines` : toutes les phrases. `lineIndex` : le numéro de la phrase en cours.
- `currentText` : le texte complet de la phrase en cours.
- `letters` : le nombre de lettres déjà affichées. C'est un float, parce qu'on ajoute un peu à chaque image.
- `openFrame` et `closeFrame` : le numéro de l'image où la boîte s'est ouverte ou fermée.

```csharp
public void Show(string[] newLines)
{
    if (isOpen || Time.frameCount == closeFrame)
        return;
```
- On refuse d'ouvrir si un dialogue est **déjà ouvert**, **ou** si on est dans la **même image** que celle où un dialogue vient de se fermer.
- Pourquoi ? Le E qui ferme le dialogue serait aussi lu par le fichier, qui rouvrirait le dialogue aussitôt.

```csharp
    lines = newLines;
    lineIndex = 0;
    isOpen = true;
    openFrame = Time.frameCount;
    panel.SetActive(true);
    player.canMove = false;
    Time.timeScale = 0f;
    ShowLine();
}
```
- On garde les phrases et on commence à la première.
- On note que la boîte est ouverte et à quelle image.
- On affiche la boîte et Nova est bloquée.
- `Time.timeScale = 0` met **tout le jeu en pause** : les virus, les dalles et les minuteurs qui utilisent `deltaTime` s'arrêtent.
- On affiche la première phrase.

```csharp
void ShowLine()
{
    string line = lines[lineIndex];
    int separator = line.IndexOf(" : ");
    nameText.text = line.Substring(0, separator);
    currentText = line.Substring(separator + 3);
    letters = 0f;
    messageText.text = "";
}
```
- On prend la phrase actuelle, par exemple « NOVA : Où suis-je ? ».
- `IndexOf(" : ")` trouve **la position** du séparateur (ici 4).
- `Substring(0, 4)` prend les 4 premières lettres, soit « NOVA » : c'est le nom.
- `Substring(4 + 3)` prend tout ce qui vient après « espace deux-points espace », soit « Où suis-je ? » : c'est le texte.
- On repart de 0 lettre affichée.

```csharp
void Update()
{
    if (isOpen == false)
        return;
```
- Si la boîte est fermée, il n'y a rien à faire.

```csharp
    if (letters < currentText.Length)
    {
        letters = letters + lettersPerSecond * Time.unscaledDeltaTime;
        int count = Mathf.Min((int)letters, currentText.Length);
        messageText.text = currentText.Substring(0, count);
    }
```
- **Machine à écrire** : tant que la phrase n'est pas complète, on ajoute des lettres. On utilise `unscaledDeltaTime`, car le jeu est en pause.
- `Mathf.Min` prend le plus petit des deux nombres, pour ne jamais dépasser la longueur du texte.
- On affiche le début de la phrase, avec `count` lettres.

```csharp
    continueHint.SetActive(letters >= currentText.Length);
```
- La petite flèche s'affiche seulement quand la phrase est complète.

```csharp
    if (Keyboard.current.eKey.wasPressedThisFrame && Time.frameCount != openFrame)
    {
```
- On appuie sur E, mais **pas** le même E que celui qui vient d'ouvrir la boîte. Sinon, la première phrase serait sautée.

```csharp
        if (letters < currentText.Length)
        {
            letters = currentText.Length;
            messageText.text = currentText;
        }
```
- Si la phrase s'écrit encore, E l'**affiche en entier** d'un coup.

```csharp
        else
        {
            lineIndex = lineIndex + 1;
            if (lineIndex < lines.Length)
                ShowLine();
            else
                Close();
        }
    }
}
```
- Sinon, on passe à la phrase **suivante**. S'il n'y en a plus, on **ferme** la boîte.

```csharp
void Close()
{
    isOpen = false;
    closeFrame = Time.frameCount;
    panel.SetActive(false);
    player.canMove = true;
    Time.timeScale = 1f;
}
```
- La boîte est fermée, et on note à quelle image.
- On la cache et Nova peut rebouger.
- `timeScale = 1` : le jeu reprend à vitesse normale.

---

## 3.22 Floating.cs (Effects)
**Rôle** : faire flotter un objet de haut en bas (fichiers, fragment, drones, virus).

```csharp
public float height = 0.08f;
public float speed = 2f;
private Vector3 startPosition;
```
- `height` : jusqu'où l'objet monte et descend. `speed` : la vitesse du mouvement.
- `startPosition` : la position de départ.

```csharp
void Start()
{
    startPosition = transform.localPosition;
}
```
- On retient la position de départ. `localPosition` est la position **par rapport au parent**.

```csharp
void Update()
{
    float offset = Mathf.Sin(Time.time * speed) * height;
    transform.localPosition = startPosition + new Vector3(0f, offset, 0f);
}
```
- `Mathf.Sin` donne une valeur qui va **doucement** de -1 à 1, puis revient, à l'infini. C'est une vague.
- `Time.time` est le temps depuis le début du jeu.
- On multiplie par `height` pour obtenir un décalage entre -0,08 et +0,08, et on l'ajoute en hauteur (y).

---

## 3.23 Pulsing.cs (Effects)
**Rôle** : faire « respirer » une lumière Light2D (elle devient plus forte, puis plus faible).

```csharp
using UnityEngine.Rendering.Universal;
public Light2D glow;
public float minIntensity = 0.6f;
public float maxIntensity = 1.1f;
public float speed = 2f;
```
- La lumière à animer, et ses intensités minimale et maximale.

```csharp
void Update()
{
    float wave = (Mathf.Sin(Time.time * speed) + 1f) / 2f;
    glow.intensity = minIntensity + (maxIntensity - minIntensity) * wave;
}
```
- Le sinus va de -1 à 1. Avec `+ 1` il va de 0 à 2, et avec `/ 2` il va de 0 à 1.
- Si wave vaut 0, l'intensité vaut le minimum. Si wave vaut 1, elle vaut le maximum. Entre les deux, on obtient un mélange.

---

## 3.24 Glitch.cs (Effects)
**Rôle** : de temps en temps, l'image « bugue » : elle saute et devient cyan ou magenta.

```csharp
public SpriteRenderer target;
private float waitTimer = 2f;
private float glitchTimer = 0f;
private Vector3 startPosition;
private Color normalColor;
```
- `target` : l'image qui bugue.
- `waitTimer` : le temps avant le prochain bug. `glitchTimer` : la durée restante du bug en cours.
- `startPosition` et `normalColor` : pour tout remettre comme avant.

```csharp
void Start()
{
    startPosition = target.transform.localPosition;
}
```
- On retient la position normale.

```csharp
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
```
- **Pendant un bug** :
  - le minuteur descend ;
  - l'image saute un peu à gauche ou à droite, au hasard ;
  - `Random.value` est un nombre au hasard entre 0 et 1. Une fois sur deux, l'image devient cyan, sinon magenta.

```csharp
        if (glitchTimer <= 0)
        {
            target.transform.localPosition = startPosition;
            target.color = normalColor;
            waitTimer = Random.Range(1.5f, 4f);
        }
    }
```
- **Fin du bug** : position et couleur normales, et le prochain bug arrivera dans 1,5 à 4 s (au hasard).

```csharp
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
```
- **En attente** : le minuteur descend. Quand il arrive à 0, on retient la couleur actuelle (pour pouvoir la remettre), puis un bug de 0,18 s commence.

---

# RÉSUMÉ À RETENIR POUR L'ORAL

1. **Collider normal = mur.** Il bloque, et la physique le gère seule, sans code.
2. **Trigger = détecteur.** Il ne bloque pas et appelle `OnTriggerEnter2D`, `Stay` ou `Exit`.
3. **Il faut un Rigidbody2D** sur au moins un des deux objets pour que les contacts soient détectés. Nova en a un (Dynamic).
4. **Les tags** (Player, Block, Ground, Void) disent **qui** est entré, grâce à `CompareTag`.
5. **`SetActive(false)`** fait disparaître un objet avec son collider : c'est ainsi que s'ouvrent les portes et le laser.
6. **`enabled = false`** désactive un seul composant (l'image ou le collider d'une dalle) sans arrêter le script.
7. **Un schéma qui revient partout** :
   - `OnTriggerEnter2D` donne `playerNear = true` et affiche l'invite ;
   - `OnTriggerExit2D` donne `playerNear = false` et cache l'invite ;
   - dans `Update`, si `playerNear` est vrai et qu'on appuie sur E, l'action se déclenche.
8. **Les minuteurs** : `timer = timer - Time.deltaTime;` puis `if (timer <= 0)`.
9. **La pause** : `Time.timeScale = 0` pendant les dialogues. L'interface utilise `unscaledDeltaTime`.
