# THE LAST MEMORY — Level 3 « THE FINAL TRUTH »
# Explication complète : components, murs, scripts ligne par ligne et questions du prof

Ce document explique **tout le Level 3** avec des mots simples :

- **Partie 1** : l'idée du niveau et l'organisation de la scène ;
- **Partie 2** : tous les GameObjects et leurs components ;
- **Partie 3** : construire les murs avec des BoxCollider2D, étape par étape ;
- **Partie 4** : les nouveaux mots du C# utilisés dans le Level 3 ;
- **Partie 5** : les 5 scripts du Level 3 expliqués ligne par ligne ;
- **Partie 6** : le déroulement complet du niveau (qui appelle qui) ;
- **Partie 7** : les questions que le prof peut poser, avec les réponses.

Conseil : lis d'abord la partie 1 et la partie 6. Elles donnent la vue d'ensemble. Les scripts deviennent ensuite beaucoup plus faciles.

---

# PARTIE 1 — L'idée du niveau et la scène

## 1.1 Le message du niveau

ECHO est une intelligence artificielle. Petit à petit, les humains lui ont demandé de penser à leur place. Le niveau fait **vivre** cette idée au joueur :

- on peut utiliser l'IA pour être aidé ;
- mais l'IA peut se tromper : on **garde le contrôle** et on **vérifie** toujours ses réponses.

Le joueur ne lit pas une leçon au début : il la **découvre en jouant**, puis ECHO la dit à la fin.

## 1.2 La mécanique : « Demande à ECHO, puis vérifie »

Il y a **une seule salle**. Au centre, le MEMORY CORE est protégé par un **bouclier**. Pour le faire tomber, il faut activer **3 générateurs**. Pour chacun, le joueur a 3 outils :

| Outil | Où | Touche | Ce qu'il donne |
|---|---|---|---|
| Les **preuves** (documents) | 3 à côté de chaque générateur | E | Des informations **toujours vraies** |
| Le **Terminal ECHO** (le PC) | Devant le noyau | E | La réponse d'ECHO : rapide et sûre d'elle… mais pas toujours juste |
| Le **panneau du générateur** | Près du générateur | E, puis clic (ou 1 à 4) | Valider sa réponse |

| Générateur | ECHO… | Bonne réponse | Pourquoi |
|---|---|---|---|
| GEN-1 | a **raison** | 7402 | Le Centre est en service depuis 2047. Le code est cette année à l'envers. |
| GEN-2 | se trompe **sans le dire** | HÔPITAL | ECHO lit seulement le relevé de lundi. La note du technicien dit que les Serres ne consomment que 22 %. |
| GEN-3 | se trompe et **insiste** | CALCUL ECHO | Il faut au moins 30 unités, mais la charte interdit de couper l'Hôpital et les Serres. |

- **Mauvaise réponse** : le générateur clignote en rouge (surcharge), ECHO dit « Tu aurais dû vérifier… », puis le joueur réessaie. Il n'y a **jamais de game over**.
- **Fin** : le bouclier tombe, ECHO avoue, puis Nova active le MEMORY CORE. ECHO reste en service, mais **sous contrôle humain**. Ensuite viennent l'écran noir et le message final.

## 1.3 L'organisation de la scène (Hierarchy)

| Groupe | Contenu |
|---|---|
| `--- LOGIC ---` | Les « cerveaux » invisibles : RoundController, Level3Manager, LevelStart, SpawnPoint, EventSystem |
| `--- ENVIRONMENT ---` | Le décor : image de fond, murs invisibles, bouclier, lumière du noyau |
| `--- GAMEPLAY ---` | Ce avec quoi on interagit : Nova, ECHO, le Terminal ECHO, les 3 stations de générateurs |
| `--- LIGHTING ---` | La lumière globale de la scène (GlobalLight2D) |
| `--- UI ---` | Le Canvas : HUD, boîte de dialogue, panneau du générateur, écran de fin |
| `--- AUDIO ---` | Groupe gardé du Level 2 (vide ici) |
| `Main Camera` | La caméra qui suit Nova |

Les noms commencent par `---` : ce sont des **objets vides** qui servent seulement à **ranger** la hiérarchie, comme des dossiers.

## 1.4 Les fichiers du Level 3

| Fichier | Rôle |
|---|---|
| `Scenes/Level3_FinalTruth.unity` | La scène |
| `Scripts/Level3/PuzzleRoundData.cs` | Les données d'un round (ScriptableObject) |
| `Scripts/Level3/EchoTerminal.cs` | Le PC où on interroge ECHO |
| `Scripts/Level3/AnswerPanel.cs` | Le panneau à choix multiple |
| `Scripts/Level3/RoundController.cs` | Les 3 rounds, les erreurs et le reset |
| `Scripts/Level3/Level3Manager.cs` | Le bouclier, la fin et l'écran final |
| `Data/Level3/Round1_GEN-1.asset` (et 2, 3) | Le contenu des 3 rounds (modifiable dans l'Inspector) |
| `Editor/Level3Builder.cs` | Outil d'éditeur qui construit la scène (il ne fait pas partie du jeu) |

---

# PARTIE 2 — Les GameObjects et leurs components

## 2.1 C'est quoi un component ?

Un **GameObject** est une boîte vide. Ce sont les **components** qui lui donnent un rôle :

- un **SpriteRenderer** pour qu'on le **voie** ;
- un **Collider2D** pour qu'il **bloque** ou **détecte** ;
- un **script** pour qu'il **réagisse**.

Tous les GameObjects ont un **Transform**, qui donne leur position, rotation et taille. Les objets d'interface ont un **RectTransform**, qui est la version « UI » du Transform.

## 2.2 Les components utilisés dans le Level 3

| Component | À quoi il sert | Où on l'utilise |
|---|---|---|
| **SpriteRenderer** | Affiche une image 2D. On peut changer sa couleur (`color`) pour la teinter. | Fond, Nova, ECHO, générateurs, documents, PC, bouclier |
| **BoxCollider2D** | Forme invisible **rectangulaire**. Non-trigger : elle **bloque**. | Les murs, le socle des générateurs |
| **CircleCollider2D** | Forme invisible **ronde**. Trigger : elle **détecte** sans bloquer. | Noyau et bouclier (bloquent), documents et PC (triggers), pieds de Nova |
| **CapsuleCollider2D** | Forme en pilule | Le corps de Nova |
| **Rigidbody2D** | Le « moteur physique » : il fait bouger Nova et calcule les contacts | Nova seulement |
| **Light2D** (URP) | Une lumière 2D (Point = ronde, Global = toute la scène) | Générateurs, documents, PC, ECHO, bouclier, noyau, lumière globale |
| **TextMeshPro** | Texte posé **dans le monde** (avec un **MeshRenderer** pour l'afficher) | Les étiquettes « GEN-1 », « TERMINAL ECHO », titres des preuves |
| **Canvas**, **CanvasScaler**, **GraphicRaycaster** | La « feuille » où on dessine l'interface. Elle s'adapte à l'écran et permet de **cliquer** sur les boutons. | HUD Canvas |
| **Image** | Rectangle de couleur ou image dans l'UI | Fond du panneau, boutons, écran noir |
| **Button** | Bouton cliquable, avec un événement **OnClick** | Choix 1 à 4, REJOUER, QUITTER |
| **TextMeshProUGUI** | Texte dans l'UI | Question, choix, titre, message de fin |
| **CanvasGroup** | Regroupe des éléments d'UI (transparence commune) | Gardé du Level 2 (boîte de dialogue, toasts) |
| **EventSystem** + **InputSystemUIInputModule** | Transmettent la souris et le clavier à l'UI | Objet EventSystem |
| **Camera** + **PixelPerfectCamera** + **UniversalAdditionalCameraData** + **AudioListener** | La caméra 2D en pixel art, avec URP et le son | Main Camera |
| **Scripts** (MonoBehaviour) | Le comportement : PlayerMovement, RoundController… | Voir les tableaux suivants |

## 2.3 `--- LOGIC ---`

| GameObject | Components | Rôle |
|---|---|---|
| **RoundController** | Transform, **RoundController** (script) | Gère les rounds dans l'ordre |
| **Level3Manager** | Transform, **Level3Manager** (script) | Bouclier, fin, écran final |
| **LevelStart** | Transform, **LevelStart** (script du Level 2) | Joue l'intro et met les fragments à 2 |
| **SpawnPoint** | Transform seulement | Point de réapparition de Nova (centre haut) |
| **EventSystem** | EventSystem, InputSystemUIInputModule | Permet de cliquer sur les boutons |

> Ces objets n'ont **ni image ni collider** : ils sont invisibles. Ils servent juste à **porter un script**.

## 2.4 `--- ENVIRONMENT ---`

| GameObject | Components | Réglages importants |
|---|---|---|
| **Background** | SpriteRenderer | Image `background-level3.png`, 32 pixels par unité, Sorting Layer *Background*, ordre -10 |
| **Walls** (parent) | Transform | Range les murs |
| **Wall_Left, Wall_Right, Wall_Top, Wall_Notch, Wall_BottomLeft, Wall_BottomRight, Wall_BottomCenter** | **BoxCollider2D** (non-trigger) | Murs invisibles qui suivent le dessin du fond (voir partie 3) |
| **Block_UpperLeft, Block_UpperRight, Block_MidLeft, Block_MidRight** | **BoxCollider2D** (non-trigger) | Les blocs de machines dessinés sur le fond |
| **Core_Body** | **CircleCollider2D** (rayon 2,2, non-trigger) | Le noyau rond au centre : on ne peut pas marcher dessus |
| **CoreShield** | **CircleCollider2D** (rayon 2,75, non-trigger), **Pulsing** | Le bouclier. Il bloque Nova et **disparaît** (`SetActive(false)`) quand les 3 générateurs sont activés. |
| CoreShield/**Bubble** | SpriteRenderer | Image `Ring.png` teintée en cyan transparent : la bulle visible |
| CoreShield/**Glow** | Light2D | Lumière cyan du bouclier (elle pulse grâce à Pulsing) |
| **CoreLight** | Light2D | Lumière du MEMORY CORE, **éteinte** au début, allumée à la fin |

## 2.5 `--- GAMEPLAY ---`

| GameObject | Components | Rôle |
|---|---|---|
| **Nova** | SpriteRenderer, **Rigidbody2D**, **CapsuleCollider2D**, PlayerMovement, PlayerAnimation | Le personnage du joueur (repris du Level 2). Tag = **Player**. |
| Nova/**Feet** | CircleCollider2D, PlayerFeet | Les pieds (sert dans le Level 2 pour le vide, sans effet ici) |
| Nova/**NovaGlow** | Light2D | Petite lumière autour de Nova |
| **ECHO** | Transform, **Pulsing** | L'IA. **Pas de collider** : Nova ne la touche pas. |
| ECHO/**Float** | **Floating** | Fait monter et descendre l'hologramme doucement |
| ECHO/Float/**Hologram** | SpriteRenderer | Image `HologramNova.png` teintée en **cyan**. Elle clignote en **rose** quand ECHO ment. |
| ECHO/**Glow** | Light2D | Lumière d'ECHO (pulse) |
| **Terminal_ECHO** | **CircleCollider2D (trigger, rayon 0,55)**, **EchoTerminal**, Pulsing | Le PC : zone où Nova peut appuyer sur E |
| Terminal_ECHO/**Visual** | SpriteRenderer | Image `Console.png` |
| Terminal_ECHO/**Glow** | Light2D | Lumière du PC (clignote en rose quand ECHO ment) |
| Terminal_ECHO/**Label** | TextMeshPro (+ MeshRenderer) | Le texte « TERMINAL ECHO » |
| **Station_GEN-1** (et 2, 3) | Transform | Groupe : un générateur + ses 3 preuves |
| Station/**GEN-1** | **BoxCollider2D** (1 × 0,5, non-trigger), Pulsing | Le socle du générateur, qui bloque Nova. **Pas de trigger** : la distance est calculée par le RoundController. |
| Station/GEN-1/**Visual** | SpriteRenderer | Image `Generator.png`. Sa couleur change : gris, orange, rouge, cyan. |
| Station/GEN-1/**Glow** | Light2D | Lumière de la même couleur que le générateur |
| Station/GEN-1/**Label** | TextMeshPro | Le texte « GEN-1 » |
| Station/**Preuve_GEN-1_1** (×3) | **CircleCollider2D (trigger, rayon 0,45)**, **MemoryFile** | Une preuve. Le texte est rempli au lancement par le RoundController. |
| Preuve/**Visual** | SpriteRenderer | Image `DocumentFile.png` |
| Preuve/**Glow** | Light2D | Lumière orange chaude |
| Preuve/**Label** | TextMeshPro | « GEN-1 » + titre du document |

## 2.6 `--- LIGHTING ---` et la caméra

| GameObject | Components | Rôle |
|---|---|---|
| **GlobalLight2D** | Light2D (type Global) | Éclaire toute la scène, légèrement bleutée |
| **Main Camera** | Camera, PixelPerfectCamera, UniversalAdditionalCameraData, AudioListener, **CameraFollow** | Suit Nova, avec des limites pour ne pas sortir de la salle |

## 2.7 `--- UI ---` (le Canvas)

| GameObject | Components | Rôle |
|---|---|---|
| **HUD Canvas** | Canvas, CanvasScaler, **GraphicRaycaster** | Le support de toute l'interface. Sans GraphicRaycaster, les boutons ne réagissent pas au clic. |
| **HUD** | **GameHUD** (+ DialogueBox, gardé du Level 2) | Compteurs FRAGMENTS et GÉNÉRATEURS, titre, objectif, messages, invite [E] |
| **DialogueBox** | Image, CanvasGroup (+ Speaker, Body, ContinueHint en TextMeshProUGUI) | Le cadre du dialogue, avec l'effet machine à écrire |
| **AnswerPanel** | **AnswerPanel** (script) | Le script du panneau du générateur |
| AnswerPanel/**Panel** | Image (fond bleu nuit) | Le panneau visible, caché au début |
| Panel/**Title**, **Question**, **Hint** | TextMeshProUGUI | « GEN-1 », la question, « Clique ou touche 1 à 4 » |
| Panel/**Choice_1** à **Choice_4** | **Button**, Image (+ Label en TextMeshProUGUI) | Les 4 réponses. **OnClick → AnswerPanel.Choose(0, 1, 2 ou 3)** |
| **FadeToBlack** | Image noire | Transparente au début : sert au fondu au noir |
| **EndScreen** | Transform | L'écran de fin, caché au début |
| EndScreen/**Title**, **Message** | TextMeshProUGUI | « THE LAST MEMORY » et le message final |
| EndScreen/**Button_Replay**, **Button_Quit** | Button, Image | **OnClick → Level3Manager.Replay() / Quit()** |
| ScreenFader | Image (Black, Flash), CanvasGroup | Gardé du Level 2 (pas utilisé ici) |

## 2.8 Les fichiers de données (ScriptableObject)

`Round1_GEN-1.asset`, `Round2_GEN-2.asset` et `Round3_GEN-3.asset` ne sont **pas** des GameObjects : ce sont des **fichiers** du projet. Ils contiennent les données d'un round : question, preuves, réponse d'ECHO, choix, bonne réponse, réactions. Le RoundController les lit au lancement.

## 2.9 Collider ou trigger : récapitulatif du Level 3

| Objet | Type | Pourquoi |
|---|---|---|
| Murs, blocs | BoxCollider2D **non-trigger** | Il faut **bloquer** Nova |
| Noyau, bouclier | CircleCollider2D **non-trigger** | Formes rondes qui **bloquent** |
| Socle des générateurs | BoxCollider2D **non-trigger** | Nova ne passe pas à travers la machine |
| Preuves, Terminal ECHO | CircleCollider2D **trigger** | On veut **détecter** Nova (OnTriggerEnter2D/Exit2D) sans la bloquer |
| Nova | CapsuleCollider2D + **Rigidbody2D Dynamic** | Le Rigidbody2D fait marcher les collisions et les triggers |

> **Rappel** : pour qu'un trigger ou une collision soit détecté, **au moins un** des deux objets doit avoir un **Rigidbody2D**. Ici c'est Nova. Les murs n'en ont pas besoin : ce sont des colliders **statiques**.

---

# PARTIE 3 — Construire les murs avec des BoxCollider2D

## 3.1 Le principe

Le fond (`background-level3.png`) est **une seule image**. Les murs sont **dessinés** dessus, mais une image ne bloque rien. Il faut donc poser des **murs invisibles** : des GameObjects vides avec un **BoxCollider2D**, placés exactement sur les murs dessinés.

- **On ne les voit pas** en jeu : pas de SpriteRenderer.
- **Ils bloquent** Nova : Is Trigger est **décoché**.
- **Pas de Rigidbody2D** : un mur ne bouge jamais (collider statique).

## 3.2 Les mesures : passer des pixels aux unités

L'image fait **721 × 534 pixels** et elle est importée avec **32 pixels par unité** (PPU = 32). La salle mesure donc :

- largeur : 721 / 32 = **22,5 unités** ;
- hauteur : 534 / 32 = **16,7 unités**.

Le fond est placé pour que son **coin bas-gauche soit en (0, 0)**. Sa position est donc le centre de l'image : (721/64, 534/64) = **(11,27 ; 8,34)**.

Pour un mur dessiné qui commence au pixel `x_px` et fait `w` pixels de large (et pareil en hauteur) :

- **Position X** = (x_px + w/2) / 32
- **Position Y** = (534 − y_px − h/2) / 32 (on inverse, car en pixels Y descend alors qu'en Unity Y monte)
- **Size** = (w / 32, h / 32)

## 3.3 Étapes dans Unity (à la main)

1. Dans la Hierarchy : clic droit sur `--- ENVIRONMENT ---` puis **Create Empty**. Renomme l'objet **Walls**.
2. Clic droit sur **Walls** puis **Create Empty**. Renomme-le, par exemple **Wall_Left**.
3. Dans l'Inspector : **Add Component** puis **Box Collider 2D**.
4. Laisse **Is Trigger décoché** (le mur doit bloquer).
5. Mets la **Position** du Transform au centre du mur, par exemple (-0,3 ; 8,3).
6. Mets la **Size** du BoxCollider2D à la taille du mur, par exemple (1 ; 17).
7. Garde l'**Offset** à (0, 0) et le Scale du Transform à (1, 1, 1).
8. Vérifie dans la vue **Scene** : le rectangle **vert** doit recouvrir le mur dessiné. Le bouton **Edit Collider** permet d'ajuster les bords à la souris.
9. Recommence pour chaque mur (ou fais **Ctrl+D** pour dupliquer, puis change le nom, la position et la taille).
10. Pour le noyau rond : même chose, mais avec un **Circle Collider 2D** (Radius 2,2).
11. **Teste en Play mode** : Nova doit s'arrêter contre chaque mur, sans passer à travers ni rester accrochée.
12. Sauvegarde la scène avec **Ctrl+S**.

## 3.4 Les murs du Level 3

| Nom | Collider | Position (X ; Y) | Size / Radius | Ce qu'il bloque |
|---|---|---|---|---|
| Wall_Left | Box | (-0,3 ; 8,3) | 1 × 17 | Le bord gauche |
| Wall_Right | Box | (22,85 ; 8,3) | 1 × 17 | Le bord droit |
| Wall_Top | Box | (11,25 ; 16,1) | 23 × 1 | Le haut de la salle |
| Wall_Notch | Box | (11,25 ; 14,65) | 2,82 × 4,1 | L'encoche au milieu du haut |
| Wall_BottomLeft | Box | (2,5 ; 2,3) | 5 × 1 | Le bas à gauche |
| Wall_BottomRight | Box | (20 ; 2,3) | 5 × 1 | Le bas à droite |
| Wall_BottomCenter | Box | (11,25 ; 3) | 12,5 × 3 | Le bas au centre (plus haut que les côtés) |
| Block_UpperLeft | Box | (4,06 ; 13,25) | 4,7 × 1,56 | Machine en haut à gauche |
| Block_UpperRight | Box | (18,44 ; 13,25) | 4,7 × 1,56 | Machine en haut à droite (sous GEN-3) |
| Block_MidLeft | Box | (4,06 ; 6,9) | 1,56 × 1,56 | Machine sous GEN-1 |
| Block_MidRight | Box | (18,34 ; 6,9) | 1,56 × 1,56 | Machine sous GEN-2 |
| Core_Body | Circle | (11,1 ; 7,3) | rayon 2,2 | Le noyau |
| CoreShield | Circle | (11,1 ; 7,3) | rayon 2,75 | Le bouclier (enlevé à la fin) |

**Pourquoi les murs extérieurs dépassent de la salle ?** Wall_Left est centré en -0,3 avec 1 de large : il va de -0,8 à 0,2. Un mur un peu **épais** évite que Nova passe à travers si elle va vite. Le Rigidbody2D peut « sauter » un collider trop fin.

## 3.5 Les erreurs classiques

| Problème | Cause | Solution |
|---|---|---|
| Nova traverse le mur | Is Trigger coché, ou Nova n'a pas de Rigidbody2D | Décocher Is Trigger, vérifier le Rigidbody2D de Nova |
| Le collider n'est pas au bon endroit | Offset différent de 0, ou objet parent déplacé | Offset à (0, 0), parent Walls en (0, 0, 0) |
| Le mur a une taille bizarre | Scale du Transform différent de 1 | Scale (1, 1, 1) et taille réglée **dans Size** |
| Nova reste bloquée dans un coin | Deux murs se chevauchent mal | Ajuster les bords avec Edit Collider |

---

# PARTIE 4 — Les nouveaux mots du C# (Level 3)

Les scripts du Level 3 utilisent les mêmes bases que le Level 2 (`if`, `for`, `Start`, `Update`, `OnTriggerEnter2D`, `SetActive`, `Keyboard.current`), plus quelques mots nouveaux :

| Mot | Explication simple | Exemple |
|---|---|---|
| `namespace TheLastMemory { }` | Une « famille » de scripts. Elle évite les conflits de noms avec d'autres scripts. | Tous les scripts du Level 3 |
| `[SerializeField] private` | La variable est **privée** (les autres scripts ne peuvent pas la modifier), mais elle **apparaît quand même dans l'Inspector** | `[SerializeField] private DialogueBox dialogueBox;` |
| `[Header("...")]` | Écrit un titre dans l'Inspector, pour ranger les champs | `[Header("Liens")]` |
| `[TextArea(2, 4)]` | Affiche une grande zone de texte dans l'Inspector (2 à 4 lignes) | Les textes des rounds |
| `enum` | Une liste de valeurs avec un **nom**, plus lisible qu'un nombre | `RoundState.Waiting`, `RoundState.Feedback` |
| `event Action` | Une « sonnette » : un script sonne, les scripts abonnés sont prévenus | `AllRoundsDone`, `Answered` |
| `+=` sur un event | S'**abonner** : « préviens-moi quand ça sonne » | `answerPanel.Answered += OnAnswered;` |
| `Action<int>` | Une sonnette qui envoie aussi un nombre | Le numéro du choix |
| `ScriptableObject` | Un script qui sert à créer des **fichiers de données** dans le projet (pas un GameObject) | `PuzzleRoundData` |
| `[CreateAssetMenu]` | Ajoute une ligne au menu clic droit > Create pour créer ce fichier | *Create > THE LAST MEMORY > Puzzle Round* |
| `[System.Serializable]` | Permet d'afficher une petite classe à soi dans l'Inspector | `RoundDocument` |
| Propriété `get` | Une « variable calculée » : on la lit comme une variable, mais du code tourne | `CurrentRound` |
| `Invoke("Nom", 0.5f)` | Appelle une fonction **plus tard** (ici 0,5 seconde après) | `Invoke("StartRound", 0.5f);` |
| `Time.unscaledTime` | Le temps réel, qui avance **même quand le jeu est en pause** (`Time.timeScale = 0`) | Les clignotements pendant un dialogue |
| `Mathf.Repeat(t, 0.5f)` | Fait boucler un nombre entre 0 et 0,5 : 0 → 0,5, puis on recommence à 0 | Clignotement régulier |
| `Vector2.Distance(a, b)` | La distance entre deux points | Nova est-elle près du générateur ? |
| `Mathf.Min(a, b)` | Le plus petit des deux nombres | Pas plus de choix que de boutons |
| `Mathf.Clamp01(x)` | Bloque un nombre entre 0 et 1 | Transparence du fondu |
| `continue` | Dans une boucle : passe directement au tour suivant | Emplacement de document qui n'existe pas |
| `return` | Quitte la fonction tout de suite | Après avoir ouvert un dialogue |

---

# PARTIE 5 — Les scripts ligne par ligne

## 5.1 PuzzleRoundData.cs (données)

**Rôle** : décrire **un round** (un générateur) dans un fichier modifiable sans toucher au code.
**Posé sur** : rien. C'est un **ScriptableObject** : on crée des **fichiers** `.asset` avec lui.

```csharp
using UnityEngine;
```
- On utilise les outils d'Unity : `ScriptableObject`, `TextArea`, `Header`…

```csharp
namespace TheLastMemory
{
```
- Tout le script est rangé dans la famille `TheLastMemory`.

```csharp
    [System.Serializable]
    public class RoundDocument
    {
        public string title = "DOCUMENT";
        [TextArea(2, 4)] public string[] lines;
    }
```
- Une petite classe pour **une preuve** : un titre et des lignes de texte.
- `[System.Serializable]` permet de la voir et de la remplir dans l'Inspector.
- `title` sert deux fois : c'est l'étiquette posée sur le document et le **nom** affiché dans la boîte de dialogue.
- `lines` : chaque ligne devient **une page** du dialogue.

```csharp
    [CreateAssetMenu(fileName = "Round", menuName = "THE LAST MEMORY/Puzzle Round")]
    public class PuzzleRoundData : ScriptableObject
    {
```
- `CreateAssetMenu` ajoute la ligne *Create > THE LAST MEMORY > Puzzle Round* au clic droit dans le dossier Project.
- `: ScriptableObject` (au lieu de `MonoBehaviour`) : ce n'est pas un component, c'est un **fichier de données**.

```csharp
        [Header("Générateur")]
        public string generatorName = "GEN-1";
        [TextArea(2, 4)] public string question;
```
- Le nom du générateur (affiché partout) et la question posée sur le panneau.

```csharp
        [Header("Preuves (3 maximum)")]
        public RoundDocument[] documents;
```
- Un **tableau** de preuves. Il y a 3 emplacements par générateur dans la scène, donc 3 maximum.

```csharp
        [Header("Réponse d'ECHO au terminal (format \"NOM : texte\")")]
        [TextArea(2, 4)] public string[] echoAnswer;
        public bool echoIsRight = true;
```
- Ce que dit ECHO au terminal, une ligne par page.
- `\"` permet d'écrire un guillemet **dans** un texte.
- `echoIsRight` : vrai si ECHO dit juste. S'il est faux, l'hologramme **clignote** pendant la réponse. C'est l'indice visuel du mensonge.

```csharp
        [Header("Choix sur le panneau du générateur (4 maximum)")]
        public string[] choices;
        public int correctChoice = 0;
```
- Les réponses proposées (4 boutons maximum).
- `correctChoice` est le **numéro** de la bonne réponse. En C#, on compte **à partir de 0** : 0 = premier choix, 1 = deuxième…

```csharp
        [Header("Réactions (format \"NOM : texte\")")]
        [TextArea(2, 4)] public string[] linesIfWrong;
        [TextArea(2, 4)] public string[] linesIfRight;
    }
}
```
- Le dialogue affiché après une **mauvaise** réponse, puis celui affiché après une **bonne** réponse.

> **Pourquoi un ScriptableObject ?** Le contenu (textes, bonne réponse) est **séparé** du code. On peut changer un round, en ajouter un ou en enlever sans toucher aux scripts, et le même code fonctionne pour les 3 rounds.

---

## 5.2 AnswerPanel.cs (UI)

**Rôle** : afficher la question et les choix d'un générateur, puis **renvoyer** le choix du joueur.
**Posé sur** : `--- UI --- / HUD Canvas / AnswerPanel`.

```csharp
using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
```
- `System` pour `Action` (l'événement), `TMPro` pour les textes, `InputSystem` pour le clavier, `UnityEngine.UI` pour `Button`.

```csharp
    public class AnswerPanel : MonoBehaviour
    {
        [SerializeField] private GameObject panel;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text questionText;
        [SerializeField] private Button[] buttons;
        [SerializeField] private TMP_Text[] buttonLabels;
        [SerializeField] private PlayerMovement player;
```
- `panel` : l'objet visible, qu'on montre ou qu'on cache.
- `titleText` et `questionText` : les deux textes du haut.
- `buttons` : les 4 boutons. `buttonLabels` : le texte de chacun (même ordre).
- `player` : pour **bloquer Nova** pendant que le panneau est ouvert.

```csharp
        public event Action<int> Answered;
```
- La **sonnette** du panneau. Quand le joueur choisit, elle sonne en envoyant le **numéro** du choix. Le RoundController est abonné.
- `-1` veut dire « annulé avec Échap ».

```csharp
        private int choiceCount = 0;
        private int openFrame = -1;
```
- `choiceCount` : combien de choix sont utilisés dans ce round (3 ou 4).
- `openFrame` : le numéro de l'image où le panneau s'est ouvert. Ça évite qu'une touche appuyée **dans la même image** soit comptée deux fois.

```csharp
        void Start()
        {
            panel.SetActive(false);
        }
```
- Au lancement, le panneau est **caché**.

```csharp
        public void Open(string title, string question, string[] choices)
        {
            titleText.text = title;
            questionText.text = question;
            choiceCount = Mathf.Min(choices.Length, buttons.Length);
```
- Le RoundController appelle `Open` avec le nom du générateur, la question et les choix.
- On écrit le titre et la question.
- `Mathf.Min` : s'il y a plus de choix que de boutons, on ne garde que le nombre de boutons (4).

```csharp
            for (int i = 0; i < buttons.Length; i++)
            {
                bool used = i < choiceCount;
                buttons[i].gameObject.SetActive(used);
                if (used)
                    buttonLabels[i].text = (i + 1) + ".  " + choices[i];
            }
```
- On passe sur les 4 boutons.
- `used` est vrai si ce bouton a un choix. Exemple : GEN-2 n'a que 3 choix, donc le 4e bouton est **caché**.
- Le texte devient « 1.  SERRES », « 2.  HÔPITAL »… On écrit `i + 1`, car les humains comptent à partir de 1.

```csharp
            panel.SetActive(true);
            player.canMove = false;
            openFrame = Time.frameCount;
        }
```
- On affiche le panneau, on **bloque Nova**, et on retient l'image d'ouverture.

```csharp
        void Update()
        {
            if (panel.activeSelf == false || Time.frameCount == openFrame)
                return;
```
- Si le panneau est caché, ou si on vient juste de l'ouvrir, on ne fait **rien**.

```csharp
            Keyboard keyboard = Keyboard.current;
            if (keyboard.digit1Key.wasPressedThisFrame || keyboard.numpad1Key.wasPressedThisFrame)
                Choose(0);
            else if (keyboard.digit2Key.wasPressedThisFrame || keyboard.numpad2Key.wasPressedThisFrame)
                Choose(1);
            else if (keyboard.digit3Key.wasPressedThisFrame || keyboard.numpad3Key.wasPressedThisFrame)
                Choose(2);
            else if (keyboard.digit4Key.wasPressedThisFrame || keyboard.numpad4Key.wasPressedThisFrame)
                Choose(3);
            else if (keyboard.escapeKey.wasPressedThisFrame)
                Close(-1);
        }
```
- Raccourcis clavier : la touche 1 (au-dessus des lettres **ou** sur le pavé numérique) choisit le choix 0, la touche 2 le choix 1, etc.
- `||` veut dire « OU ».
- **Échap** ferme le panneau sans répondre (on envoie -1).

```csharp
        public void Choose(int index)
        {
            if (panel.activeSelf && index < choiceCount)
                Close(index);
        }
```
- Appelée par les **boutons** (dans l'Inspector : OnClick → `Choose` avec 0, 1, 2 ou 3) et par les touches.
- On vérifie que le panneau est ouvert **et** que le choix existe. Exemple : la touche 4 ne fait rien s'il n'y a que 3 choix.
- `public` est obligatoire : sinon un Button ne peut pas l'appeler.

```csharp
        void Close(int index)
        {
            panel.SetActive(false);
            player.canMove = true;
            if (Answered != null)
                Answered(index);
        }
```
- On cache le panneau et on rend la main à Nova.
- `Answered != null` : on vérifie qu'au moins un script est abonné, sinon on aurait une erreur.
- `Answered(index)` fait **sonner** l'événement : le RoundController reçoit le numéro du choix.

> **Pourquoi un événement ?** Le panneau **ne sait pas** ce qu'est une bonne réponse : il renvoie seulement le choix. C'est le RoundController qui décide. Chaque script a **une seule responsabilité**.

---

## 5.3 EchoTerminal.cs (le PC)

**Rôle** : quand Nova appuie sur E près du PC, ECHO donne sa réponse pour le générateur en cours. Si elle se trompe, elle **glitche**.
**Posé sur** : `--- GAMEPLAY --- / Terminal_ECHO` (CircleCollider2D **trigger**).

```csharp
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;
```
- `Rendering.Universal` est nécessaire pour `Light2D`.

```csharp
        [SerializeField] private RoundController rounds;
        [SerializeField] private DialogueBox dialogueBox;
        [SerializeField] private GameHUD hud;
        [SerializeField] private PlayerMovement player;
        [SerializeField] private string[] linesWhenDone = { "ECHO : Les trois générateurs sont en ligne. Je n'ai plus rien à te répondre." };
```
- `rounds` : pour savoir **quel round** est en cours.
- `dialogueBox`, `hud`, `player` : les scripts du Level 2.
- `linesWhenDone` : ce que dit ECHO si on l'interroge quand tout est fini.

```csharp
        [Header("Glitch quand ECHO se trompe (le seul indice visuel)")]
        [SerializeField] private SpriteRenderer echoHologram;
        [SerializeField] private SpriteRenderer terminalScreen;
        [SerializeField] private Light2D terminalLight;
        [SerializeField] private Color glitchColor = new Color(1f, 0.3f, 0.8f, 0.85f);
```
- Les 3 éléments qui clignotent quand ECHO ment : l'hologramme, l'écran du PC et la lumière du PC.
- La lumière est importante : pendant le dialogue, Nova cache l'écran, mais la lumière se voit **autour** d'elle.
- `glitchColor` : un rose (rouge 1, vert 0,3, bleu 0,8, opacité 0,85).

```csharp
        private bool playerNear = false;
        private bool lying = false;
        private Color normalColor;
        private Color screenColor;
        private Color lightColor;
```
- `playerNear` : Nova est-elle dans la zone du PC ?
- `lying` : vrai pendant qu'ECHO dit une réponse fausse.
- Les 3 couleurs **normales**, gardées pour pouvoir les remettre après le glitch.

```csharp
        void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                playerNear = true;
                hud.ShowPrompt("Interroger ECHO");
            }
        }
```
- Nova **entre** dans le trigger : on le retient et on affiche « [E] Interroger ECHO ».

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
- Nova **sort** : on cache l'invite.

```csharp
        void Update()
        {
            if (playerNear && player.canMove && dialogueBox.JustClosed() == false
                && Keyboard.current.eKey.wasPressedThisFrame)
            {
```
- 4 conditions pour interroger ECHO : Nova est proche, elle peut bouger (pas de dialogue ni de panneau ouvert), un dialogue ne vient **pas** de se fermer dans cette image, et E vient d'être appuyée.
- `JustClosed()` évite qu'**un seul** appui sur E ferme un dialogue **et** en ouvre un autre.

```csharp
                PuzzleRoundData round = rounds.CurrentRound;
                if (round == null)
                {
                    dialogueBox.Show(linesWhenDone);
                }
```
- On demande le round en cours au RoundController. `null` veut dire « plus de round » : tout est fini.

```csharp
                else
                {
                    dialogueBox.Show(round.echoAnswer);
                    if (round.echoIsRight == false)
                    {
                        lying = true;
                        normalColor = echoHologram.color;
                        screenColor = terminalScreen.color;
                        lightColor = terminalLight.color;
                    }
                }
                return;
            }
```
- On affiche la réponse d'ECHO (lue dans le fichier du round).
- Si ECHO se trompe dans ce round, on active le glitch et on **sauvegarde** les couleurs normales.
- `return` : on s'arrête là pour cette image.

```csharp
            if (lying)
            {
                if (dialogueBox.isOpen)
                {
                    bool flash = Mathf.Repeat(Time.unscaledTime, 0.5f) < 0.15f;
```
- Tant que la réponse fausse est affichée, on fait clignoter.
- Pendant un dialogue, le jeu est **en pause** (`Time.timeScale = 0`). `Time.time` ne bouge plus, alors on utilise `Time.unscaledTime` (le temps réel).
- `Mathf.Repeat(t, 0.5f)` donne un nombre qui va de 0 à 0,5 puis recommence. Il est inférieur à 0,15 pendant 0,15 s **toutes les 0,5 s** : c'est un flash régulier.

```csharp
                    if (flash)
                    {
                        echoHologram.color = glitchColor;
                        terminalScreen.color = glitchColor;
                        terminalLight.color = glitchColor;
                    }
                    else
                    {
                        echoHologram.color = normalColor;
                        terminalScreen.color = screenColor;
                        terminalLight.color = lightColor;
                    }
                }
```
- Pendant le flash, tout passe en rose. Sinon, on remet les couleurs normales.

```csharp
                else
                {
                    echoHologram.color = normalColor;
                    terminalScreen.color = screenColor;
                    terminalLight.color = lightColor;
                    lying = false;
                }
            }
        }
```
- Le dialogue est fermé : on remet les couleurs normales et on arrête le glitch.

> **Pourquoi ECHO ne dit pas « attention, je mens » ?** Le joueur doit apprendre à **vérifier lui-même**. Le glitch est un petit indice, pas une réponse.

---

## 5.4 RoundController.cs (le cœur du niveau)

**Rôle** : faire jouer les rounds **dans l'ordre**. Il remplit les preuves, ouvre le panneau du générateur, juge la réponse, gère la surcharge et le reset, puis prévient le Level3Manager à la fin.
**Posé sur** : `--- LOGIC --- / RoundController`.

```csharp
using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;
```
- `System` pour `Action`, `TMPro` pour les étiquettes, `InputSystem` pour E, `Universal` pour `Light2D`.

```csharp
    public enum RoundState
    {
        Waiting,
        Answering,
        Feedback,
        Finished
    }
```
- Les **4 états** possibles d'un round :
  - `Waiting` : le joueur cherche (preuves, terminal) ;
  - `Answering` : le panneau est ouvert ;
  - `Feedback` : ECHO réagit à la réponse ;
  - `Finished` : tout est fini.
- Un `enum` est plus clair que des nombres (0, 1, 2, 3) : on lit `RoundState.Feedback` au lieu de « 2 ».

```csharp
        [Header("Données : un PuzzleRoundData par round, dans l'ordre")]
        [SerializeField] private PuzzleRoundData[] rounds;
```
- La liste des fichiers de rounds. On peut en mettre 1, 2 ou 3.

```csharp
        [Header("Générateurs (même ordre que les rounds)")]
        [SerializeField] private Transform[] generators;
        [SerializeField] private SpriteRenderer[] generatorVisuals;
        [SerializeField] private Light2D[] generatorLights;
        [SerializeField] private float useDistance = 1.5f;
```
- Pour chaque générateur : sa **position** (Transform), son **image** et sa **lumière** (pour changer la couleur).
- `useDistance` : à moins de 1,5 unité, Nova peut utiliser le générateur.

```csharp
        [Header("Documents : 3 par générateur (0-2 = GEN-1, 3-5 = GEN-2, 6-8 = GEN-3)")]
        [SerializeField] private MemoryFile[] documents;
        [SerializeField] private TMP_Text[] documentLabels;
```
- Les 9 preuves de la scène (script MemoryFile du Level 2) et leurs 9 étiquettes.
- Règle de rangement : les cases 0, 1, 2 vont à GEN-1, les cases 3, 4, 5 à GEN-2, les cases 6, 7, 8 à GEN-3.

```csharp
        [Header("Liens")]
        [SerializeField] private AnswerPanel answerPanel;
        [SerializeField] private DialogueBox dialogueBox;
        [SerializeField] private GameHUD hud;
        [SerializeField] private PlayerMovement player;
        [SerializeField] private CameraFollow cameraFollow;
```
- Les autres scripts avec lesquels il travaille.

```csharp
        [Header("Couleurs des générateurs")]
        [SerializeField] private Color lockedColor = new Color(0.4f, 0.4f, 0.5f, 1f);
        [SerializeField] private Color waitingColor = new Color(1f, 0.75f, 0.3f, 1f);
        [SerializeField] private Color overloadColor = new Color(1f, 0.2f, 0.25f, 1f);
        [SerializeField] private Color activeColor = new Color(0.4f, 1f, 1f, 1f);
```
- Le **code couleur** d'un générateur : **gris** = pas encore son tour, **orange** = à résoudre, **rouge** = surcharge, **cyan** = activé.

```csharp
        public event Action AllRoundsDone;
```
- La sonnette « tous les rounds sont finis ». Le Level3Manager est abonné.

```csharp
        private int current = 0;
        private RoundState state = RoundState.Waiting;
        private bool lastAnswerRight = false;
        private bool promptShown = false;
```
- `current` : le numéro du round en cours (0 = GEN-1).
- `state` : l'état actuel.
- `lastAnswerRight` : la dernière réponse était-elle juste ?
- `promptShown` : l'invite « [E] Valider GEN-x » est-elle affichée ? Ça évite de l'afficher à chaque image.

```csharp
        public PuzzleRoundData CurrentRound
        {
            get
            {
                if (current < rounds.Length)
                    return rounds[current];
                return null;
            }
        }
```
- Une **propriété** : les autres scripts lisent `rounds.CurrentRound` comme une variable.
- Elle renvoie le round en cours, ou `null` s'il n'y en a plus. Le EchoTerminal s'en sert.

```csharp
        void Start()
        {
            answerPanel.Answered += OnAnswered;
```
- On **s'abonne** à la sonnette du panneau : quand le joueur choisit, la fonction `OnAnswered` sera appelée.

```csharp
            for (int g = 0; g < generators.Length; g++)
            {
                bool used = g < rounds.Length;
                generators[g].gameObject.SetActive(used);
                SetGeneratorColor(g, lockedColor);
```
- On passe sur les 3 générateurs.
- `used` : y a-t-il un round pour ce générateur ? S'il n'y a qu'1 round, GEN-2 et GEN-3 sont **cachés**. C'est ce qui permet de raccourcir le niveau.
- Tous commencent en **gris**.

```csharp
                for (int d = 0; d < 3; d++)
                {
                    int slot = g * 3 + d;
                    if (slot >= documents.Length)
                        continue;
```
- Pour chaque générateur, on passe sur ses 3 emplacements de preuves.
- `slot = g * 3 + d` calcule la case dans le tableau. Pour GEN-2 (g = 1) : 3, 4, 5.
- `continue` : si la case n'existe pas, on passe à la suivante (sécurité).

```csharp
                    bool hasDocument = used && d < rounds[g].documents.Length;
                    documents[slot].gameObject.SetActive(hasDocument);
                    if (hasDocument)
                        FillDocument(slot, rounds[g].generatorName, rounds[g].documents[d]);
                }
            }
```
- Il y a une preuve si le générateur est utilisé **et** si le round a assez de documents.
- Sinon, on cache l'objet. Si oui, on le **remplit** avec le texte du fichier.

```csharp
            Invoke("StartRound", 0.5f);
        }
```
- On lance le premier round **après 0,5 s**. Raison : le `Start()` du HUD cache le titre de zone. Si on l'affichait tout de suite, il serait caché juste après.

```csharp
        void FillDocument(int slot, string generatorName, RoundDocument document)
        {
            string[] lines = new string[document.lines.Length];
            for (int i = 0; i < lines.Length; i++)
                lines[i] = document.title + " : " + document.lines[i];
```
- La DialogueBox du Level 2 attend des lignes au format `"NOM : texte"`.
- On crée donc un nouveau tableau et on colle le **titre du document** devant chaque ligne. Exemple : « PLAQUE DU CENTRE : Mis en service en 2047. »

```csharp
            documents[slot].lines = lines;
            documentLabels[slot].text = generatorName + "\n" + document.title;
        }
```
- On donne ces lignes au MemoryFile, qui les affichera quand on appuie sur E.
- On écrit l'étiquette au-dessus du document : « GEN-1 », retour à la ligne (`\n`), puis le titre.

```csharp
        void StartRound()
        {
            PuzzleRoundData round = rounds[current];
            state = RoundState.Waiting;
            SetGeneratorColor(current, waitingColor);
            hud.ShowZone(round.generatorName, "Générateur " + (current + 1) + " / " + rounds.Length,
                "Lis les preuves, interroge ECHO, puis valide au " + round.generatorName);
        }
```
- Début d'un round : état « Waiting », générateur en **orange**, et le HUD affiche le titre (« GEN-1 »), le sous-titre (« Générateur 1 / 3 ») et l'objectif.

```csharp
        void Update()
        {
            if (state == RoundState.Waiting)
            {
                bool near = Vector2.Distance(player.transform.position, generators[current].position) < useDistance;
```
- Pendant qu'on cherche : on calcule la distance entre Nova et le générateur **actuel**.
- On n'a pas mis de trigger sur le générateur : un calcul de distance suffit, et seul le générateur en cours réagit.

```csharp
                if (near && promptShown == false)
                {
                    hud.ShowPrompt("Valider " + rounds[current].generatorName);
                    promptShown = true;
                }
                else if (near == false && promptShown)
                {
                    hud.HidePrompt();
                    promptShown = false;
                }
```
- Nova s'approche : on affiche « [E] Valider GEN-1 » **une seule fois**.
- Elle s'éloigne : on cache l'invite une seule fois.
- Ça reproduit OnTriggerEnter2D et OnTriggerExit2D, mais avec une distance.

```csharp
                if (near && player.canMove && dialogueBox.JustClosed() == false
                    && Keyboard.current.eKey.wasPressedThisFrame)
                {
                    hud.HidePrompt();
                    promptShown = false;
                    state = RoundState.Answering;
                    PuzzleRoundData round = rounds[current];
                    answerPanel.Open(round.generatorName, round.question, round.choices);
                }
            }
```
- Nova est proche et appuie sur E : on cache l'invite, on passe à l'état « Answering » et on **ouvre le panneau** avec la question et les choix du round.

```csharp
            else if (state == RoundState.Feedback)
            {
                if (lastAnswerRight == false)
                {
                    bool flash = Mathf.Repeat(Time.unscaledTime, 0.3f) < 0.15f;
                    if (flash)
                        SetGeneratorColor(current, overloadColor);
                    else
                        SetGeneratorColor(current, Color.black);
                }
```
- Pendant la réaction d'ECHO après une **erreur**, le générateur clignote rouge/noir : c'est la **surcharge**.
- Même technique que le glitch d'ECHO : `unscaledTime`, car le dialogue met le jeu en pause.

```csharp
                if (dialogueBox.isOpen == false && dialogueBox.JustClosed() == false)
                {
```
- On attend que le dialogue d'ECHO soit **fini**, plus une image (sécurité `JustClosed`).

```csharp
                    if (lastAnswerRight)
                    {
                        current = current + 1;
                        if (current < rounds.Length)
                        {
                            StartRound();
                        }
                        else
                        {
                            state = RoundState.Finished;
                            if (AllRoundsDone != null)
                                AllRoundsDone();
                        }
                    }
```
- Bonne réponse : on passe au round **suivant**.
- S'il en reste un, on le démarre. Sinon, c'est fini : on fait **sonner** `AllRoundsDone`, et le Level3Manager lance la fin.

```csharp
                    else
                    {
                        SetGeneratorColor(current, waitingColor);
                        state = RoundState.Waiting;
                    }
                }
            }
        }
```
- Mauvaise réponse : le générateur redevient **orange** et on revient à l'état « Waiting ». Le joueur peut **réessayer**, sans aucune punition lourde.

```csharp
        void OnAnswered(int choice)
        {
            if (choice < 0)
            {
                state = RoundState.Waiting;
                return;
            }
```
- Appelée par la **sonnette** du panneau.
- `-1` = annulé avec Échap : on revient simplement à « Waiting ».

```csharp
            PuzzleRoundData round = rounds[current];
            lastAnswerRight = choice == round.correctChoice;
```
- On compare le choix avec la bonne réponse du fichier. `==` renvoie vrai ou faux, qu'on range dans `lastAnswerRight`.

```csharp
            if (lastAnswerRight)
            {
                SetGeneratorColor(current, activeColor);
                hud.AddClue();
                hud.ShowMessage(round.generatorName + " activé");
                Say(round.linesIfRight);
            }
```
- Juste : générateur en **cyan**, compteur « GÉNÉRATEURS » +1, message, et dialogue de réussite.

```csharp
            else
            {
                SetGeneratorColor(current, overloadColor);
                cameraFollow.Shake();
                hud.ShowMessage("SURCHARGE : " + round.generatorName + " réinitialisé");
                Say(round.linesIfWrong);
            }

            state = RoundState.Feedback;
        }
```
- Faux : générateur en **rouge**, la caméra **tremble**, message de surcharge, et ECHO réagit.
- Dans les deux cas, on passe à l'état « Feedback » (on attend la fin du dialogue).

```csharp
        void Say(string[] lines)
        {
            if (lines != null && lines.Length > 0)
                dialogueBox.Show(lines);
        }
```
- Petite sécurité : on n'ouvre le dialogue que s'il y a du texte. Un tableau vide ferait une erreur dans la DialogueBox.

```csharp
        void SetGeneratorColor(int index, Color color)
        {
            generatorVisuals[index].color = color;
            generatorLights[index].color = color;
        }
```
- Change **en même temps** la couleur de l'image et de la lumière d'un générateur. On l'écrit une fois et on l'utilise partout : c'est plus court et sans oubli.

---

## 5.5 Level3Manager.cs (la fin)

**Rôle** : quand les générateurs sont activés, il fait tomber le bouclier, joue la confession d'ECHO et l'activation du MEMORY CORE, puis fait le fondu au noir et affiche l'écran final.
**Posé sur** : `--- LOGIC --- / Level3Manager`.

```csharp
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
```
- `SceneManagement` pour recharger la scène (Rejouer), `UI` pour `Image` (l'écran noir).

```csharp
    public enum EndingStep
    {
        Playing,
        Confession,
        Activation,
        FadeOut,
        EndScreen
    }
```
- Les étapes de la fin, **dans l'ordre** : on joue, ECHO avoue, Nova active le noyau, fondu au noir, écran de fin.

```csharp
        [SerializeField] private RoundController rounds;
        [SerializeField] private DialogueBox dialogueBox;
        [SerializeField] private GameHUD hud;
        [SerializeField] private PlayerMovement player;
        [SerializeField] private CameraFollow cameraFollow;
```
- Les scripts avec lesquels il travaille.

```csharp
        [SerializeField] private GameObject coreShield;
        [SerializeField] private Light2D coreLight;
        [SerializeField] private SpriteRenderer echoHologram;
```
- Le bouclier (à faire disparaître), la lumière du noyau (à allumer) et l'hologramme d'ECHO (à rendre bleu et calme).

```csharp
        [SerializeField, TextArea(2, 4)] private string[] confessionLines;
        [SerializeField, TextArea(2, 4)] private string[] activationLines;
```
- Les deux dialogues de fin, modifiables dans l'Inspector.

```csharp
        [SerializeField] private Image fadeImage;
        [SerializeField] private GameObject endScreen;
        [SerializeField] private float fadeDuration = 2f;
```
- L'image noire du fondu, l'écran final, et la durée du fondu (2 secondes).

```csharp
        private EndingStep step = EndingStep.Playing;
        private float fade = 0f;
```
- L'étape actuelle et l'avancée du fondu (0 = transparent, 1 = tout noir).

```csharp
        void Start()
        {
            rounds.AllRoundsDone += OnAllRoundsDone;
            coreLight.enabled = false;
            fadeImage.gameObject.SetActive(false);
            endScreen.SetActive(false);
        }
```
- On **s'abonne** à la sonnette du RoundController.
- Au début : la lumière du noyau est éteinte, l'écran noir et l'écran final sont cachés.
- `enabled = false` éteint **un seul component**. `SetActive(false)` cache **tout l'objet**.

```csharp
        void OnAllRoundsDone()
        {
            coreShield.SetActive(false);
            cameraFollow.Shake();
            hud.ShowMessage("Bouclier désactivé : accès au MEMORY CORE");
            dialogueBox.Show(confessionLines);
            step = EndingStep.Confession;
        }
```
- Appelée quand les générateurs sont activés.
- Le bouclier **disparaît** : son collider disparaît aussi, donc il ne bloque plus.
- La caméra tremble, un message s'affiche, et ECHO commence sa confession.

```csharp
        void Update()
        {
            bool dialogueDone = dialogueBox.isOpen == false && dialogueBox.JustClosed() == false;
```
- On calcule une seule fois « le dialogue est-il fini ? ». On attend une image de plus après la fermeture, sinon la DialogueBox refuse de se rouvrir.

```csharp
            if (step == EndingStep.Confession && dialogueDone)
            {
                step = EndingStep.Activation;
                coreLight.enabled = true;
                echoHologram.color = new Color(0.55f, 0.75f, 1f, 0.9f);
                cameraFollow.Shake();
                PlayerPrefs.SetInt("fragments", 3);
                hud.SetFragments(3);
                hud.ShowMessage("MEMORY CORE activé : fragments 3/3");
                dialogueBox.Show(activationLines);
            }
```
- La confession est finie : Nova **active le MEMORY CORE**.
- La lumière du noyau s'allume, ECHO devient **bleue et calme** (elle reste en service, mais sous contrôle).
- `PlayerPrefs` enregistre 3 fragments sur l'ordinateur, et le HUD affiche **3/3**.
- Le dialogue d'activation commence.

```csharp
            else if (step == EndingStep.Activation && dialogueDone)
            {
                step = EndingStep.FadeOut;
                player.canMove = false;
                fadeImage.gameObject.SetActive(true);
                fade = 0f;
            }
```
- Le dialogue d'activation est fini : on bloque Nova et on commence le fondu.

```csharp
            else if (step == EndingStep.FadeOut)
            {
                fade = fade + Time.deltaTime / fadeDuration;
                fadeImage.color = new Color(0f, 0f, 0f, Mathf.Clamp01(fade));
```
- À chaque image, `fade` augmente un peu. En 2 secondes, il passe de 0 à 1.
- On l'utilise comme **transparence** (alpha) de l'image noire : l'écran devient noir **petit à petit**.
- `Clamp01` empêche de dépasser 1.

```csharp
                if (fade >= 1f)
                {
                    step = EndingStep.EndScreen;
                    endScreen.SetActive(true);
                }
            }
        }
```
- L'écran est tout noir : on affiche l'écran final (« THE LAST MEMORY », le message et les boutons).

```csharp
        public void Replay()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        public void Quit()
        {
            Application.Quit();
        }
```
- Appelées par les boutons (OnClick).
- `Replay` recharge la scène actuelle : tout recommence au début.
- `Quit` ferme le jeu. Ça ne marche que dans le jeu compilé, pas dans l'éditeur.

---

## 5.6 La seule modification d'un script du Level 2 : MemoryFile.cs

```csharp
    public string promptLabel = "Lire le fichier corrompu";   // Level 3 : "Lire la preuve"
```
```csharp
                hud.ShowPrompt(promptLabel);
```
- Avant, le texte « Lire le fichier corrompu » était écrit **en dur**. Il est maintenant dans une variable.
- La valeur par défaut est **la même qu'avant** : le Level 2 ne change pas.
- Dans le Level 3, les preuves ont `promptLabel = "Lire la preuve"` et `addClue = false` (lire une preuve ne fait pas avancer le compteur de générateurs).

## 5.7 Les scripts du Level 2 réutilisés

| Script | Utilisation dans le Level 3 |
|---|---|
| PlayerMovement, PlayerAnimation | Déplacer et animer Nova. `canMove` bloque Nova pendant les dialogues et le panneau. |
| DialogueBox | Tous les dialogues (machine à écrire, met le jeu en pause) |
| GameHUD | Compteurs, titre de round, messages, invites [E] |
| LevelStart | Intro + fragments = 2 au début |
| MemoryFile | Les 9 preuves |
| CameraFollow | Caméra qui suit Nova + tremblement (`Shake`) |
| Pulsing, Floating | Lumières qui pulsent, hologramme qui flotte |

## 5.8 L'outil Level3Builder.cs (bonus)

Ce script est dans le dossier `Editor` : il **ne fait pas partie du jeu**. Il ajoute le menu **Tools > THE LAST MEMORY > Construire le Level 3**, qui :

1. crée les 3 fichiers de rounds s'ils n'existent pas (sans jamais écraser ceux qui existent) ;
2. copie la scène du Level 2 (Nova, caméra, HUD) et enlève les objets du Level 2 ;
3. crée tous les GameObjects, ajoute les components avec `AddComponent`, et relie les champs `[SerializeField]` avec `SerializedObject`.

On aurait pu tout faire à la main dans l'éditeur. L'outil garantit que la scène est **toujours la même** et permet de la refaire en un clic.

---

# PARTIE 6 — Le déroulement complet (qui appelle qui)

```
LANCEMENT
  LevelStart.Awake()        → fragments = 2
  RoundController.Start()   → s'abonne à AnswerPanel.Answered
                            → remplit les 9 preuves depuis les fichiers de rounds
                            → Invoke StartRound (0,5 s) → GEN-1 orange + titre « GEN-1 »
  Level3Manager.Start()     → s'abonne à RoundController.AllRoundsDone
  LevelStart (1,2 s)        → dialogue d'intro

PENDANT UN ROUND
  Preuve (MemoryFile)       → E → DialogueBox affiche le document
  Terminal (EchoTerminal)   → E → DialogueBox affiche round.echoAnswer
                                  (+ glitch rose si echoIsRight = false)
  Générateur (RoundController.Update, distance < 1,5) → E → AnswerPanel.Open(...)
  AnswerPanel               → clic ou touche → Close(index) → sonne Answered(index)
  RoundController.OnAnswered(index)
      bonne réponse   → cyan, compteur +1, linesIfRight
      mauvaise        → rouge clignotant, tremblement, linesIfWrong
  RoundController.Update (dialogue fini)
      bonne   → round suivant (StartRound) ou sonne AllRoundsDone
      mauvaise→ retour orange, on réessaie

FIN
  Level3Manager.OnAllRoundsDone → bouclier caché, confession d'ECHO
  Update → Activation : lumière du noyau, ECHO bleue, fragments 3/3, dialogue
  Update → FadeOut : écran noir progressif
  Update → EndScreen : THE LAST MEMORY + REJOUER / QUITTER
```

---

# PARTIE 7 — Les questions que le prof peut poser (avec réponses)

## 7.1 Sur l'idée du niveau

**Q1. Quel est le message du Level 3 ?**
Une IA peut nous aider, mais elle peut se tromper ou manipuler. Il faut garder le contrôle et **vérifier** ses réponses. Le joueur le découvre en jouant : au GEN-1, ECHO a raison et on lui fait confiance. Au GEN-2 et au GEN-3, elle se trompe, et seul celui qui lit les preuves trouve la bonne réponse.

**Q2. Pourquoi ECHO a raison au premier générateur ?**
Pour que le joueur **prenne confiance**. S'il se trompait dès le début, le joueur se méfierait tout de suite. Le piège ne marche que si on a d'abord cru ECHO.

**Q3. Quelle est la différence entre le round 2 et le round 3 ?**
Au round 2, ECHO se trompe **sans le dire** : elle n'a lu qu'un document. Au round 3, elle se trompe et **insiste** (« Pas besoin de vérifier, fais-moi confiance »), et sa réponse viole une règle écrite. C'est une progression : erreur discrète, puis manipulation.

**Q4. Pourquoi la bonne réponse du GEN-3 est « CALCUL ECHO » ?**
Il faut couper au moins 30 unités. L'Hôpital (40) et les Serres (35) sont interdits par la charte, et les Archives (20) ne suffisent pas. Il ne reste que le Calcul ECHO (30). C'est symbolique : ECHO ne propose **jamais** de se couper elle-même.

**Q5. Que se passe-t-il si le joueur se trompe ?**
Le générateur passe en surcharge (rouge clignotant), la caméra tremble et ECHO dit « Tu aurais dû vérifier… ». Puis le générateur redevient orange et on peut réessayer. Il n'y a pas de game over : aucune impasse.

## 7.2 Sur les components et la physique

**Q6. Quelle est la différence entre un collider et un trigger ?**
Un collider normal **bloque** (les murs, le bouclier). Un trigger (Is Trigger coché) **détecte** sans bloquer, et appelle `OnTriggerEnter2D` / `OnTriggerExit2D` (les preuves, le PC).

**Q7. Pourquoi les murs n'ont pas de Rigidbody2D ?**
Ils ne bougent jamais : ce sont des colliders **statiques**. Il suffit qu'un des deux objets (Nova) ait un Rigidbody2D pour que les collisions marchent.

**Q8. Comment as-tu placé les murs ?**
Avec des GameObjects vides et un BoxCollider2D chacun, placés sur les murs dessinés sur le fond. Avec 32 pixels par unité, position = centre du mur en pixels ÷ 32 (en inversant Y), et Size = taille en pixels ÷ 32. Je vérifie avec le contour vert dans la vue Scene, puis en Play mode.

**Q9. Pourquoi le noyau et le bouclier ont un CircleCollider2D ?**
Parce qu'ils sont **ronds**. Un rectangle bloquerait Nova dans les coins, là où il n'y a rien.

**Q10. Comment le bouclier disparaît ?**
`coreShield.SetActive(false)` désactive tout l'objet : l'image, la lumière **et** le collider. Nova peut donc passer.

**Q11. Pourquoi le générateur n'a pas de trigger, alors que le PC en a un ?**
Pour le générateur, le RoundController calcule une **distance** (`Vector2.Distance`). Comme ça, seul le générateur **du round en cours** réagit, et tout est géré dans un seul script. Le PC est toujours utilisable, donc un trigger simple suffit.

**Q12. À quoi sert le GraphicRaycaster sur le Canvas ?**
Il détecte **sur quel élément de l'UI** la souris clique. Sans lui, les boutons ne réagissent pas. Il faut aussi un **EventSystem** dans la scène.

**Q13. Quelle est la différence entre TextMeshPro et TextMeshProUGUI ?**
TextMeshPro est un texte **dans le monde** (il bouge avec la caméra, comme l'étiquette « GEN-1 »). TextMeshProUGUI est un texte **dans l'interface** (il reste fixe à l'écran, comme la question du panneau).

**Q14. À quoi sert Light2D ?**
C'est une lumière 2D d'URP. Une lumière **Global** éclaire toute la scène. Les lumières **Point** sont des halos ronds autour des objets. En changeant leur couleur, on montre l'état d'un générateur.

## 7.3 Sur le code

**Q15. Pourquoi `[SerializeField] private` et pas `public` ?**
`private` empêche les autres scripts de modifier la variable par erreur. `[SerializeField]` la montre quand même dans l'Inspector pour la régler. C'est plus sûr que `public`.

**Q16. Qu'est-ce qu'un ScriptableObject ? Pourquoi l'utiliser ?**
C'est un fichier de **données** dans le projet (pas un objet de la scène). PuzzleRoundData contient tout le contenu d'un round. On peut modifier les questions et les réponses **sans toucher au code**, et le même code marche pour 1, 2 ou 3 rounds.

**Q17. Qu'est-ce qu'un enum ? Où l'utilises-tu ?**
Une liste de valeurs nommées. `RoundState` (Waiting, Answering, Feedback, Finished) dit où en est un round. `EndingStep` dit où en est la fin. C'est plus lisible que des nombres et ça évite les erreurs.

**Q18. Qu'est-ce qu'un event ? Pourquoi l'utiliser ?**
Une « sonnette ». `AnswerPanel.Answered` prévient le RoundController qu'un choix a été fait. `RoundController.AllRoundsDone` prévient le Level3Manager que tout est fini. Le script qui sonne n'a pas besoin de connaître ceux qui écoutent : les scripts restent **indépendants** (une responsabilité chacun).

**Q19. Que veut dire `answerPanel.Answered += OnAnswered;` ?**
On **s'abonne** : quand le panneau fait sonner `Answered`, la fonction `OnAnswered` du RoundController est appelée avec le numéro du choix.

**Q20. Pourquoi vérifier `if (Answered != null)` avant `Answered(index)` ?**
Si personne n'est abonné, l'event vaut `null`. L'appeler provoquerait une erreur (NullReferenceException).

**Q21. Pourquoi `Time.unscaledTime` dans les clignotements ?**
Pendant un dialogue, la DialogueBox met `Time.timeScale = 0` (pause). `Time.time` et `Time.deltaTime` ne bougent plus. `Time.unscaledTime` continue d'avancer, donc le clignotement marche même en pause.

**Q22. À quoi sert `JustClosed()` ?**
La même touche E sert à fermer un dialogue **et** à interagir. Sans `JustClosed()`, un seul appui fermerait le dialogue et en rouvrirait un autre dans la même image. On ignore donc E pendant l'image où le dialogue se ferme.

**Q23. Pourquoi `Invoke("StartRound", 0.5f)` et pas `StartRound()` directement ?**
Unity n'appelle pas les `Start()` dans un ordre garanti. Le `Start()` du HUD cache le titre de zone. En attendant 0,5 s, on est sûr que le HUD est prêt et que le titre du round reste visible.

**Q24. Comment le système marche avec un seul round ?**
Dans `Start()`, `used = g < rounds.Length`. Les générateurs et preuves sans round sont cachés avec `SetActive(false)`. À la fin du dernier round, `current < rounds.Length` est faux, donc on déclenche `AllRoundsDone`.

**Q25. Comment le jeu sait que la réponse est juste ?**
`lastAnswerRight = choice == round.correctChoice;`. On compare le numéro du bouton cliqué (0, 1, 2 ou 3) avec le numéro écrit dans le fichier du round.

**Q26. Comment marche le fondu au noir ?**
`fade` augmente de `Time.deltaTime / fadeDuration` à chaque image, donc il passe de 0 à 1 en 2 secondes. On met cette valeur dans l'alpha (transparence) de l'image noire. Quand il atteint 1, on affiche l'écran de fin.

**Q27. Différence entre `SetActive(false)` et `enabled = false` ?**
`SetActive(false)` désactive **tout le GameObject** (le bouclier disparaît entièrement). `enabled = false` désactive **un seul component** (la lumière du noyau est éteinte, mais l'objet existe toujours).

**Q28. Pourquoi les preuves utilisent le script MemoryFile du Level 2 ?**
Pour **réutiliser** au lieu de réécrire : il gère déjà le trigger, la touche E, la boîte de dialogue et la couleur « déjà lu ». Le RoundController remplit juste son tableau `lines` au lancement.

**Q29. Qu'est-ce que `namespace TheLastMemory` ?**
Une famille de noms. Si un autre script (ou un package) avait aussi une classe `Level3Manager`, il n'y aurait pas de conflit, car la nôtre s'appelle en vrai `TheLastMemory.Level3Manager`.

**Q30. Que fait `PlayerPrefs.SetInt("fragments", 3)` ?**
Il **enregistre** la valeur 3 sur l'ordinateur, sous le nom « fragments ». Le HUD lit cette valeur au démarrage pour afficher les fragments. Elle est gardée même si on change de scène.

## 7.4 Sur la conception

**Q31. Pourquoi seulement 5 scripts ?**
Une consigne de simplicité : un script = une responsabilité, et on réutilise au maximum le Level 2. Données (PuzzleRoundData), PC (EchoTerminal), UI (AnswerPanel), règles (RoundController), fin (Level3Manager).

**Q32. Pourquoi tu n'as pas fait de nouvelles images ?**
C'était une règle : seulement les images existantes. Les effets viennent du **code** : teintes (`color`), lumières Light2D, clignotements, tremblement de caméra.

**Q33. Comment ajouter un 4e round ?**
Il faut créer un nouveau fichier (*Create > THE LAST MEMORY > Puzzle Round*) et l'ajouter à la liste `Rounds`. Il faut aussi un 4e générateur et 3 nouvelles preuves dans la scène, ajoutés aux tableaux `generators`, `generatorVisuals`, `generatorLights`, `documents` et `documentLabels`.

**Q34. Comment tu as testé le niveau ?**
En Play mode : chaque round avec une mauvaise réponse (surcharge, réaction, reset), puis la bonne. Ensuite la fin, l'écran final et le bouton REJOUER. La console Unity était sans erreur.

---

# RÉSUMÉ À RETENIR POUR L'ORAL

- **Message** : l'IA aide, mais elle peut se tromper. **On vérifie toujours.**
- **Une salle, 3 générateurs**. ECHO a raison au premier, se trompe au deuxième, et se trompe en insistant au troisième.
- **Colliders** : les murs, le noyau, le bouclier et les socles **bloquent** (non-trigger). Les preuves et le PC **détectent** (trigger). Seule Nova a un **Rigidbody2D**.
- **Murs** : GameObjects vides + BoxCollider2D. Position et taille = pixels ÷ 32.
- **5 scripts** :
  - PuzzleRoundData (données, ScriptableObject) ;
  - EchoTerminal (PC + glitch) ;
  - AnswerPanel (choix, event `Answered`) ;
  - RoundController (règles, enum `RoundState`, event `AllRoundsDone`) ;
  - Level3Manager (fin, enum `EndingStep`, fondu).
- **Mots clés** : `[SerializeField]`, `enum`, `event` / `+=`, `ScriptableObject`, `Time.unscaledTime` (pause), `JustClosed()` (une touche = une action).
- **Pas de game over** : une erreur fait réessayer, elle ne punit pas.
