# THE LAST MEMORY — Level 2 « ERROR 404 : Lost World »
## Guide de présentation (version simplifiée, 24 scripts)

Scène : `Assets/_Project/Scenes/Level2_LostWorld.unity`
Scripts : `Assets/_Project/Scripts/` (dossiers Player, Level, Puzzles, UI, Effects)
Sauvegardes : `Backups/` à la racine du projet (une sauvegarde avant chaque grosse modification).

---

## 1. Le niveau en 30 secondes

Nova se réveille dans un monde numérique corrompu. Elle doit traverser 3 zones et récupérer le **2ᵉ fragment de mémoire**.

| Zone | Énigme | Ce qui ouvre la suite |
|---|---|---|
| **A : Secteur d'amorçage** | Dalles qui se fissurent au-dessus du vide | Lire le fichier 1 → la porte A disparaît |
| **B : Archives corrompues** | Pousser 2 blocs sur 2 HoloPads (bouton rouge et corbeille pour recommencer) | Les 2 pads allumés → la porte B disparaît |
| **C : Pare-feu** | Scanner pour voir un pont invisible, puis activer 4 terminaux dans le bon ordre **C, A, D, B** (indices dans les 3 fichiers) | Bon ordre → le laser disparaît |
| **Memory Core** | Prendre le fragment (E) | Révélation, écran noir, chargement du Level 3 |

Dangers : le **vide** (chute) et les **virus** (contact). Dans les deux cas, Nova revient au dernier **checkpoint**.

**Commandes** : flèches ou ZQSD pour bouger, **E** pour interagir ou faire avancer un dialogue.

---

## 2. Choix techniques (à dire à l'oral)

- **Le code reste simple** : uniquement des notions de base (variables, `if/else`, `for`/`foreach`, `Start`/`Update`, `GetComponent`, `SetActive`, `OnTriggerEnter2D`). Pas de namespace, d'interface, d'event ni de générique.
- **Les composants Unity font le travail** :
  - le **Rigidbody2D** déplace Nova et pousse les blocs, et les **colliders** bloquent les murs ;
  - les **triggers** détectent les zones, les objets et les dangers ;
  - **SetActive(false)** fait disparaître les portes, le laser et le pont.
- **Tags utilisés** :
  - `Player` : Nova ;
  - `Block` : les blocs ;
  - `Ground` : les dalles et le pont ;
  - `Void` : le vide.
- **Pause pendant les dialogues** : `Time.timeScale = 0`. L'interface utilise `Time.unscaledDeltaTime` pour continuer à s'animer.
- **Sauvegarde** : `PlayerPrefs` retient le nombre de fragments (1 au début, 2 à la fin).
- **Clavier** : nouvel *Input System* (`Keyboard.current.eKey.wasPressedThisFrame`). L'ancien `Input.GetKey` est désactivé dans ce projet.
- **Graphismes** :
  - sprites en 80 pixels par unité (PPU), filtre *Point* (pixel art net), sans compression ;
  - Sorting Layers Background, Ground, Actors, Effects, UI ;
  - éclairage URP 2D (Light2D) et Pixel Perfect Camera.

---

## 3. Les scripts un par un

### Dossier Player

#### PlayerMovement.cs — déplacer Nova et gérer sa mort
- **Variables**
  - `speed` (float) : vitesse.
  - `canMove` (bool) : faux pendant un dialogue.
  - `respawnPoint` (Transform) : le dernier checkpoint.
  - `hud`, `cameraFollow` : pour le message et le tremblement.
  - `direction` (Vector2) : lue par l'animation.
  - `body` (Rigidbody2D).
  - `lastDeathTime` (float).
- **Fonctions**
  - `Start` : récupère le Rigidbody2D.
  - `Update` : lit les touches (une seule direction à la fois), puis `body.linearVelocity = direction * speed`.
  - `Die(message)` : remet Nova au checkpoint, affiche le message, fait trembler la caméra, colore Nova en rouge et la bloque 0,5 s.
  - `EndRespawn` : rend le contrôle à Nova.
- **Notions** : Vector2, if / else if, GetComponent, Invoke, Time.time.
- **À l'oral** : « Je lis le clavier dans Update et je donne une vitesse au Rigidbody2D. C'est la physique d'Unity qui gère les collisions avec les murs. Quand Nova meurt, je la téléporte au point de restauration. Le délai d'une seconde empêche de mourir deux fois de suite. »

#### PlayerAnimation.cs — choisir l'image de Nova
- **Variables**
  - Sprites de repos `idleDown`, `idleUp`, `idleSide` et `interactSprite`.
  - Tableaux `walkDown`, `walkUp`, `walkSide`, et `frameTime` (0,12 s).
  - `facing` (string) : "up", "down", "left" ou "right".
  - `walkTimer`, `interactTimer`, `interactionPanel`.
- **Fonction** : `Update`.
  - Avec E : pose d'interaction pendant 0,4 s.
  - Sinon, mémorise la direction et applique `flipX` vers la gauche.
  - À l'arrêt : sprite de repos.
  - En marche : l'image est calculée par `frame % tableau.Length`.
- **Notions** : tableaux, modulo `%`, cast `(int)`, flipX.
- **À l'oral** : « Une seule image de profil suffit : je la retourne avec flipX quand Nova va à gauche. Le modulo fait boucler l'animation de marche. »

#### PlayerFeet.cs — détecter le vide
- **Variable** : `player` (PlayerMovement).
- **Fonctions**
  - `OnTriggerStay2D` : si les pieds touchent le vide (`Void`) et qu'il n'y a pas de sol, Nova meurt.
  - `IsOnGround` : `Physics2D.OverlapCircleAll` récupère tout ce qui touche le petit cercle des pieds et cherche un tag `Ground`.
- **Notions** : trigger, tableau de Collider2D, foreach, return.
- **À l'oral** : « Le vide est un grand trigger. Les dalles et le pont sont tagués Ground. Les pieds ne meurent que s'ils sont au-dessus du vide sans aucune dalle dessous. »
- **Pourquoi OverlapCircleAll et pas un compteur ?** Quand le pont est désactivé, Unity n'appelle pas toujours OnTriggerExit2D. Le compteur restait donc faux, alors que vérifier ce qu'il y a sous les pieds à chaque image donne toujours la bonne réponse.

#### CameraFollow.cs — la caméra suit Nova
- **Variables**
  - `player` : la cible.
  - `smoothSpeed` : la vitesse de suivi.
  - `minX`, `maxX`, `minY`, `maxY` : les limites du niveau.
  - `shakeTime` : le temps de tremblement restant.
- **Fonctions**
  - `Start` : place la caméra directement sur Nova.
  - `LateUpdate`
    - `Mathf.Clamp` empêche de sortir du niveau.
    - `Vector3.Lerp` rend le suivi fluide.
    - Un décalage aléatoire crée le tremblement.
  - `Shake` : déclenche un tremblement de 0,3 s.
- **Notions** : LateUpdate (après les déplacements), Clamp, Lerp, Random.Range.

### Dossier Level

#### LevelStart.cs — début du niveau
- **Variables** : `introLines` (string[]), `dialogueBox`.
- **Fonctions**
  - `Awake` : `PlayerPrefs.SetInt("fragments", 1)`.
  - `Start` : `Invoke("PlayIntro", 1.2f)`.
  - `PlayIntro` : affiche le dialogue.
- **Notions** : Awake / Start, PlayerPrefs, Invoke.

#### ZoneTitle.cs — titre de chaque salle
- **Variables** : `title`, `subtitle`, `objective` (string), `hud`.
- **Fonction** : `OnTriggerEnter2D`. Si Nova entre et que la zone change (`hud.currentZone != title`), appelle `hud.ShowZone(...)`.
- **Notions** : trigger, CompareTag, comparaison de chaînes.

#### CheckpointZone.cs — point de restauration
- **Variables** : `player`, `spawnPoint`, `hologram` (SpriteRenderer), `hud`, `activated` (bool).
- **Fonction** : `OnTriggerEnter2D`. Le premier passage de Nova met à jour `player.respawnPoint = spawnPoint`, allume l'hologramme et affiche un message.
- **À l'oral** : « Le checkpoint ne fait que changer une référence : PlayerMovement utilisera ce nouveau point au prochain Die. »

#### Virus.cs — ennemi qui patrouille
- **Variables**
  - `pointA`, `pointB` (Vector2) et `speed`, `waitTime`.
  - `glitchMove` (bool) : déplacement par sauts.
  - `target`, `waitTimer`, `jumpTimer`.
- **Fonctions**
  - `Start` : part du point A.
  - `Update` : `Vector2.MoveTowards` vers la cible. Arrivé au bout, pause puis demi-tour. En mode glitch, un grand pas toutes les 0,32 s.
  - `OnTriggerEnter2D` : `other.GetComponent<PlayerMovement>().Die(...)`.
- **Notions** : MoveTowards, minuteur avec deltaTime, cast `(Vector2)`.

#### MemoryFile.cs — fichier mémoire (indice)
- **Variables**
  - `lines` (string[]), `dialogueBox`, `hud`, `player`, `visual`.
  - `doorToOpen` (GameObject, facultatif), `doorMessage`.
  - `playerNear`, `isRead`, `reading` (bool).
- **Fonctions**
  - `OnTriggerEnter2D` et `OnTriggerExit2D` : affichent ou cachent l'invite [E].
  - `Update`
    - Avec E à côté du fichier, ouvre le dialogue.
    - Quand le dialogue se ferme pour la première fois : +1 indice, le fichier pâlit, et `doorToOpen.SetActive(false)` s'il y a une porte.
- **À l'oral** : « Le même script sert pour les 3 fichiers. Seul le premier a une porte reliée dans l'Inspector. »

#### Fragment.cs — fin du niveau
- **Variables**
  - `revelationLines`, `dialogueBox`, `hud`, `player`, `cameraFollow`.
  - `crystal`, `memoryHologram`, `blackScreen`, `captionObject`, `captionText`.
  - `playerNear`, `collected`, `endStarted`.
- **Fonctions**
  - `Update` étape 1 (E) : cache le cristal, montre l'hologramme, `PlayerPrefs` passe à 2 fragments, puis la révélation.
  - `Update` étape 2 (dialogue fini) : écran noir et « Pourquoi ai-je effacé ma propre mémoire ? », puis deux Invoke.
  - `ShowLevelTitle` : affiche « LEVEL 3 : THE FINAL TRUTH ».
  - `LoadNextLevel` : `SceneManager.LoadScene("Level3_FinalTruth")`.
- **Notions** : SceneManager, Invoke, enchaînement par booléens.

### Dossier Puzzles

#### FallingTile.cs — dalle qui tombe
- **Variables** : `visual`, `normalSprite`, `crackedSprite`, `crackTime` (0,9 s), `goneTime` (2,4 s), `tileCollider`, `state` (string), `timer`, `startPosition`.
- **Fonctions**
  - `OnTriggerEnter2D` : Nova marche dessus, la dalle passe de « solid » à « cracking ».
  - `Update`
    - « cracking » : la dalle tremble, puis passe à « gone » (image et collider désactivés).
    - « gone » : après 2,4 s, la dalle revient à « solid ».
- **Notions** : machine à états simple avec une chaîne, `enabled`.
- **À l'oral** : « Quand la dalle disparaît, je désactive son collider tagué Ground. PlayerFeet ne trouve alors plus de sol et Nova tombe. »

#### PushableBlock.cs — bloc à pousser
- **Variable** : `startPosition`.
- **Fonctions**
  - `Start` : retient la position de départ.
  - `ResetPosition` : vitesse à zéro et retour au départ.
- **À l'oral** : « La poussée n'est pas codée. Le bloc a un Rigidbody2D Dynamic (masse 3, frottement 8, rotation bloquée, gravité 0) : c'est la physique d'Unity qui le pousse quand Nova avance contre lui. »

#### Pad.cs — HoloPad
- **Variables** : `isPressed` (bool), `visual`, `glow` (Light2D).
- **Fonctions**
  - `OnTriggerEnter2D` : un objet tagué Block entre, le pad s'allume (cyan).
  - `OnTriggerExit2D` : le bloc sort, le pad s'éteint.

#### PadDoor.cs — porte de la zone B
- **Variables** : `pad1`, `pad2`, `hud`, `cameraFollow`, `message`.
- **Fonction** : `Update`. Si les deux pads sont pressés : message, tremblement, puis `gameObject.SetActive(false)`.
- **Notions** : opérateur `&&`, un script qui lit les variables d'autres scripts.

#### ResetButton.cs — bouton rouge
- **Variables** : `blocks` (PushableBlock[]), `hud`, `player`, `playerNear`.
- **Fonction** : `Update`. Avec E, une boucle `for` appelle `ResetPosition()` sur chaque bloc.

#### TrashBin.cs — corbeille
- **Variable** : `hud`.
- **Fonction** : `OnTriggerEnter2D`. Un bloc qui entre est remis à sa place, avec un message.

#### ScanScreen.cs — scanner et pont invisible
- **Variables** : `bridge` (GameObject), `showTime` (8 s), `hud`, `player`, `playerNear`, `timer`.
- **Fonctions**
  - `Update`
    - Avec E : `bridge.SetActive(true)` et le minuteur démarre.
    - Pendant la dernière 1,5 s, le pont clignote.
    - À 0, `SetActive(false)`.
  - `ShowBridge(bool)` : `GetComponentsInChildren<SpriteRenderer>()` affiche ou cache les images sans toucher aux colliders.
- **À l'oral** : « Le pont existe toujours dans la scène, il est juste désactivé. Ses morceaux sont tagués Ground : tant qu'il est actif, Nova peut marcher au-dessus du vide. »

#### Terminal.cs — un terminal A, B, C ou D
- **Variables** : `letter`, `code` (TerminalCode), `visual`, `glow`, `hud`, `player`, `playerNear`.
- **Fonctions**
  - `Update` : avec E, appelle `code.Press(this)`.
  - `SetColor(Color)` : change l'image et la lumière.
- **Notions** : `this` (le terminal se donne lui-même).

#### TerminalCode.cs — vérifier l'ordre C, A, D, B
- **Variables** : `correctCode` ("CADB"), `terminals` (Terminal[]), `laserGate`, `hud`, `cameraFollow`, `entered` (string), `solved` (bool).
- **Fonctions**
  - `Press(terminal)`
    - Ajoute la lettre à `entered`.
    - Si `correctCode.StartsWith(entered)`, le terminal passe en cyan. Si le code est complet, `laserGate.SetActive(false)`.
    - Sinon : tout passe en rouge, `entered` est vidé, puis `Invoke("ResetColors", 0.8f)`.
  - `ResetColors` : remet la couleur normale.
- **À l'oral** : « Je construis une chaîne avec les lettres tapées. StartsWith vérifie que c'est le bon début du code : à la première erreur, on recommence. »

### Dossier UI

#### GameHUD.cs — l'interface
- **Variables**
  - Textes TextMeshPro : fragments, indices, objectif, titre, sous-titre, message, invite.
  - Objets `zoneObject`, `messageObject`, `promptObject`.
  - `currentZone`, `clues`, `zoneTimer`, `messageTimer`.
- **Fonctions**
  - `Start` : lit les fragments dans PlayerPrefs et cache tout.
  - `Update` : cache le titre et le message après quelques secondes (`unscaledDeltaTime`).
  - `ShowZone`, `ShowMessage`, `ShowPrompt`, `HidePrompt`, `AddClue`, `SetFragments`.
- **Détail** : `HidePrompt` vérifie `promptObject != null`. Au changement de scène, l'interface est déjà détruite au moment où un trigger appelle encore HidePrompt, d'où cette vérification (corrigée après le test de fin de niveau).
- **À l'oral** : « Tous les scripts passent par le HUD pour afficher quelque chose. C'est le seul endroit qui touche aux textes. »

#### DialogueBox.cs — boîte de dialogue
- **Variables**
  - `panel`, `nameText`, `messageText`, `continueHint`, `player`.
  - `lettersPerSecond` (48), `isOpen`.
  - `lines`, `lineIndex`, `currentText`, `letters`, `openFrame`, `closeFrame`.
- **Fonctions**
  - `Show(lignes)`
    - Refuse s'il y a déjà un dialogue ouvert ou si c'est le même E qui vient d'en fermer un.
    - Met le jeu en pause (`Time.timeScale = 0`) et bloque Nova.
  - `ShowLine` : coupe « NOM : texte » avec `IndexOf` et `Substring`.
  - `Update` : effet machine à écrire. E complète la phrase, ou passe à la suivante.
  - `Close` : remet `timeScale` à 1 et rend le contrôle.
- **Notions** : manipulation de chaînes, `Time.frameCount`, `Mathf.Min`.
- **À l'oral** : « Comme le jeu est en pause, j'utilise unscaledDeltaTime pour que le texte continue à s'écrire. »

### Dossier Effects (animations visuelles)

| Script | Rôle | Variables | Principe |
|---|---|---|---|
| **Floating.cs** | Fait flotter un objet de haut en bas (fichiers, fragment, virus) | `height`, `speed`, `startPosition` | `Mathf.Sin(Time.time * speed) * height` |
| **Pulsing.cs** | Fait « respirer » une lumière Light2D | `glow`, `minIntensity`, `maxIntensity`, `speed` | sinus ramené entre 0 et 1, puis mélange entre min et max |
| **Glitch.cs** | Bug visuel aléatoire (saut et couleur cyan ou magenta) | `target`, `waitTimer`, `glitchTimer`, `startPosition`, `normalColor` | deux minuteurs : attente aléatoire de 1,5 à 4 s, puis bug de 0,18 s |

---

## 4. Tests réalisés en Play mode (30/11/2026)

**Tout ce qui suit a été vérifié en jeu.**

- **Début et zone A**
  - Le dialogue d'intro s'affiche, puis Nova peut bouger.
  - Marcher dans le vide renvoie au checkpoint A.
  - Les dalles se fissurent puis disparaissent.
  - Le fichier 1 donne l'indice 1/3 et la porte A disparaît.
- **Zone B**
  - Les blocs se poussent physiquement sur les deux pads, et la porte B disparaît.
  - Le bouton rouge et la corbeille remettent les blocs en place.
  - Le contact d'un virus renvoie Nova au checkpoint.
  - Le checkpoint B s'active, et Nova réapparaît bien en B après une mort.
- **Zone C**
  - Le scan fait apparaître le pont. Quand il disparaît sous Nova immobile, elle tombe.
  - Un mauvais ordre fait tout passer au rouge, et le bon ordre C, A, D, B désactive le laser.
- **Fichiers 2 et 3** : ils se lisent et le compteur d'indices augmente.
- **Fin du niveau**
  - Le fragment passe le compteur à 2/3.
  - La révélation s'affiche, puis l'écran noir, la question finale et le titre du Level 3.
  - **La scène Level3_FinalTruth se charge.**
- **Console** : une erreur (MissingReferenceException dans HidePrompt au changement de scène) a été trouvée et corrigée. Le second test complet ne montre plus d'erreur du jeu. Les seuls messages restants viennent de l'outil MCP for Unity utilisé pour les tests, pas du jeu.

---

## 5. Limites connues (à dire honnêtement)

- **Level 3** : il n'existe qu'une scène d'attente. Le Level 3 reste à faire, et le Level 1 est réalisé par le binôme.
- **Commandes** : clavier seulement, la manette n'est pas gérée.
- **Murs** : ils sont invisibles. Les collisions sont faites par des colliders sans image propre.
- **Portes** : elles disparaissent d'un coup (SetActive), sans animation.
- **Terminal** : l'invite [E] reste affichée après la réussite de la séquence.
- **Sauvegarde** : elle se limite au nombre de fragments (PlayerPrefs).

---

## 6. Questions probables du professeur (avec réponses)

1. **Pourquoi utiliser un Rigidbody2D pour Nova plutôt que modifier transform.position ?**
   Avec le Rigidbody2D, la physique d'Unity gère les collisions : Nova s'arrête contre les murs et peut pousser les blocs, sans code supplémentaire.
2. **Quelle différence entre un collider normal et un trigger ?**
   - Un collider normal bloque physiquement (murs, blocs).
   - Un trigger ne bloque rien : il appelle seulement OnTriggerEnter2D, Stay et Exit. Je l'utilise pour les zones, les objets, le vide et les virus.
3. **À quoi servent les tags ?**
   À reconnaître un objet dans un trigger avec `CompareTag` : Player, Block, Ground ou Void.
4. **Comment le jeu sait-il que Nova tombe ?**
   Le vide est un trigger tagué Void. PlayerFeet vérifie avec OverlapCircleAll s'il y a un objet Ground sous les pieds. S'il n'y en a pas, il appelle `Die`.
5. **Comment fonctionne le checkpoint ?**
   Il remplace la référence `respawnPoint` de PlayerMovement. À la mort suivante, Nova est téléportée sur ce Transform.
6. **Pourquoi `Time.timeScale = 0` pendant un dialogue ?**
   Pour mettre le jeu en pause : les virus, les dalles et les minuteurs s'arrêtent. L'interface utilise `unscaledDeltaTime` pour continuer.
7. **Différence entre Update et LateUpdate ?**
   LateUpdate est appelé après tous les Update. La caméra suit donc Nova après son déplacement, ce qui évite les saccades.
8. **À quoi sert `Time.deltaTime` ?**
   À rendre le mouvement et les minuteurs indépendants du nombre d'images par seconde.
9. **Comment vérifiez-vous l'ordre des terminaux ?**
   J'ajoute chaque lettre à une chaîne et je teste `correctCode.StartsWith(entered)`. Si ce n'est plus le bon début, c'est une erreur et je remets la chaîne à vide.
10. **Que fait `SetActive(false)` ?**
    Il désactive l'objet : il n'est plus affiché, ses colliders ne comptent plus et ses scripts ne tournent plus. C'est ainsi que s'ouvrent les portes et le laser.
11. **Comment passe-t-on au niveau suivant ?**
    Avec `SceneManager.LoadScene("Level3_FinalTruth")`. La scène doit être dans les Build Settings (index 2).
12. **Comment sauvegardez-vous la progression ?**
    Avec `PlayerPrefs.SetInt("fragments", 2)`. Le HUD lit cette valeur au démarrage avec `GetInt`.
13. **Pourquoi `Invoke` ?**
    Pour appeler une fonction après un délai sans écrire de minuteur : fin de la couleur rouge, changement de texte, chargement de scène.
14. **Comment évitez-vous que le E qui ferme un dialogue en rouvre un autre ?**
    DialogueBox retient l'image (`Time.frameCount`) où il s'est fermé, et `Show` refuse de s'ouvrir pendant cette même image.
15. **Pourquoi le personnage n'a-t-il qu'une image de profil ?**
    J'utilise `flipX` pour la retourner quand Nova va à gauche, ce qui fait une image de moins à dessiner.
16. **Qu'est-ce que le PPU ?**
    *Pixels Per Unit* : 80 pixels de l'image = 1 unité Unity. Tous les sprites sont en 80 PPU avec le filtre Point, pour que le pixel art reste net et à la même échelle.
17. **À quoi servent les Sorting Layers ?**
    À choisir ce qui est dessiné devant : Background < Ground < Actors < Effects < UI.
18. **Un bug que vous avez corrigé ?**
    - Quand le pont disparaissait, Nova ne tombait pas, car Unity n'avait pas envoyé OnTriggerExit2D. Je vérifie maintenant directement le sol sous les pieds avec OverlapCircleAll.
    - Au chargement du Level 3, un trigger appelait le HUD déjà détruit. J'ai ajouté une vérification `!= null`.
