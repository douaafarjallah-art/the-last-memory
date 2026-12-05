# THE LAST MEMORY : Level 2 « The Lost World / ERROR 404 »

Scène : `Assets/_Project/Scenes/Level2_LostWorld.unity` (Build Settings index 1).
Suite : `Assets/_Project/Scenes/Level3_FinalTruth.unity` (placeholder, index 2).

## Jouer
- Déplacement : ZQSD (AZERTY) / WASD (QWERTY) / flèches / stick. Les touches sont lues par position physique.
- Interagir, lire, faire défiler un dialogue : **E** (ou bouton Sud de la manette).
- Remettre la progression à zéro : menu **Edit → Clear All PlayerPrefs**.

## Déroulé du niveau (4 salles empilées, de bas en haut)
| Salle | Thème | Contenu | Sortie |
|---|---|---|---|
| A : Secteur d'amorçage | Apprentissage | Dialogue « ERROR 404 », faille + pont de dalles instables, LOG_01 | Porte : s'ouvre après lecture de LOG_01 |
| B : Archives fragmentées | Réflexion | 2 blocs, 2 HoloPads derrière des cloisons, corbeille, bouton rouge, 1 virus, LOG_02 | Porte : les 2 HoloPads occupés |
| C : Secteur corrompu | Synthèse | Écran de scan → passage invisible (8 s), terminaux A B C D, virus + virus corrompu, LOG_03 | Pare-feu laser : séquence C → A → D → B |
| D : Chambre du Core | Final | Fragment sur son socle, révélation, question finale | Chargement de Level3_FinalTruth |

Indices de la séquence : LOG_01 « C ouvre », LOG_03 « A juste après C », LOG_02 « B ferme » ⇒ **C, A, D, B**.
Aucune impasse : corbeille et bouton rouge renvoient les blocs à leur place ; chute ou virus = retour au dernier checkpoint (hologramme de Nova).

## Arborescence
```
Assets/_Project/
  Art/Source/          planches fournies (objects, spritesheet, fond violet)
  Art/Sprites/         sprites découpés (Objects/, Nova/) : 80 PPU, Point, sans compression
  Art/Tiles/           WallCollision (mur invisible), VoidTile (vide numérique)
  Art/Materials/       M_SpriteParticle (particules qui réutilisent les sprites)
  Data/Characters/     Nova_SpriteSet (animations)
  Data/Level2/         Dialogues/, Zones/, Settings/UnstableTileSettings
  Input/               GameControls.inputactions (Gameplay : Move, Interact, Pause)
  Prefabs/             Characters, Puzzles, Interactables, Enemies, Level, Gates, Props, Effects
  Scenes/              Level2_LostWorld, Level3_FinalTruth
  Scripts/             les 45 scripts du jeu
```

### Scripts (C# simple, sans namespace)
Le code a été simplifié le 30/11 : variables `public`, `if/else`, boucles, `Update()`, collisions, coroutines.
Les objets communiquent par références directes réglées dans l'Inspector (et quelques `UnityEvent` pour les messages).
- **Core** : `GameManager` (progression + sauvegarde PlayerPrefs), `ActivationSignal` (variable `isActive`).
- **Player** : `PlayerController`, `PlayerInteractor`, `PlayerPusher`, `PlayerFallDetector`, `PlayerVisualFx`.
- **Characters** : `Facing`, `CharacterSpriteSet` (ScriptableObject), `CharacterSpriteAnimator`.
- **Puzzles** : `PitMap`, `UnstableTile` (+ `UnstableTileSettings`), `HiddenBridge`, `PushBlock`, `RecycleBin`, `PressurePad`, `SequenceSwitch`, `SwitchSequence`, `ClueRequirement`, `SignalGate`, `GateDoor`.
- **Interaction** : `Interactable` (classe de base), `MemoryDocument`, `Scanner`, `ResetTerminal`.
- **Enemies** : `VirusPatrol`.  **Level** : `LevelController`, `Checkpoint`, `ZoneTrigger`, `ZoneData`, `ClueJournal`, `DialogueTrigger`, `MemoryFragmentPickup`, `LevelEndSequence`, `TilemapGizmo`.
- **Dialogue** : `DialogueData`, `DialogueController`.  **UI** : `HudController`, `ScreenFader`.  **Effects** : `CameraShaker`, `GlitchEffect`, `PulseEffect`, `FloatEffect`.  **Cameras** : `CameraFollow2D`.

### Outils éditeur
Les outils qui ont servi à construire le niveau (découpe des planches, générateur de scène) ont été retirés du projet
et sont conservés dans `Backups/2026-11-30_retires_du_projet/Editor`. La scène est maintenant modifiée à la main dans Unity.
Effacer la sauvegarde : menu **Edit → Clear All PlayerPrefs**.

## Réglages importants
- **PPU 80** pour tous les sprites (1 case du fond = 1 unité). Les objets de la planche sont mis à l'échelle dans leurs prefabs.
- **Sorting Layers** : Background, Ground, Actors (tri sur l'axe Y, pivot aux pieds), Effects, UI. Le Renderer2D trie sur l'axe Y.
- **Layers physiques** : 6 Player, 7 Walls, 8 Interactable, 9 Hazard, 10 Pushable.
- **Caméra** : Pixel Perfect (1280x720, 80 PPU) + `CameraFollow2D` borné au niveau (19 x 52 unités).
- **Lumières** : Light2D globale violette (0,6) + lumières ponctuelles (Nova, fragment, terminaux, virus, pads).

## Ajouter un nouveau puzzle
1. Écrire un script qui hérite d'`ActivationSignal` et met `isActive = true` quand le puzzle est résolu (ou réutiliser `PressurePad`, `SwitchSequence`, `ClueRequirement`).
2. Poser une `GateDoor` (prefab `Gates/SlidingDoor` ou `Gates/LaserGate`).
3. Ajouter un `SignalGate` : glisser les conditions dans *Inputs*, la porte dans *Doors*, et brancher *On Opened* (ex. `HudController.ShowToast`).
Un objet activable avec E hérite d'`Interactable`, réécrit `Interact()` avec `override` et se place sur le layer **Interactable**.

## À régler à la main / points d'attention
- Sauvegardes : `Backups/2026-11-30_avant_simplification` contient l'ancienne version complète (scripts, outils, scène, prefabs).
- Audio : aucun son n'a été fourni ; le groupe `--- AUDIO ---` est prêt à recevoir une musique d'ambiance et des effets.
- `Assets/Scenes/Level3.unity` (ancien placeholder) est conservée ; la transition charge `Level3_FinalTruth`.
- Build Settings index 0 : `Assets/Scenes/SampleScene.unity` est référencée mais absente (scène du Level 1 du partenaire ?).
- Planche Nova : « Walk Back 3 » montre Nova de profil, la marche de dos utilise donc 2 images. L'ombre au sol de la planche a été retirée avec le fond.
