# THE LAST MEMORY — Level 3 « THE FINAL TRUTH »
## Guide de présentation (version refondue : 3 épreuves de réflexion)

| Élément | Emplacement |
|---|---|
| Scène | `Assets/_Project/Scenes/Level3_FinalTruth.unity` |
| Scripts du Level 3 (8 scripts) | `Assets/_Project/Scripts/Level3/` |
| Outil d'éditeur | `Assets/Editor/Level3Builder.cs`, menu **Tools > THE LAST MEMORY > Construire le Level 3** |
| Conception détaillée | `Level3_Refonte.md` |
| Sauvegarde d'avant le Level 3 | `Backups/2026-12-03_avant_level3/` |

> Message du jeu : **« Le danger ne vient pas de l'intelligence artificielle elle-même, mais du moment où l'humain cesse de réfléchir, de vérifier et de décider par lui-même. »**

---

## 1. Le niveau en 30 secondes
Nova arrive au cœur d'ECHO, une IA qui a pris son visage. Trois générateurs alimentent ECHO. Chacun est gardé par une **épreuve de réflexion**.

Dans chaque épreuve, ECHO dit **une partie de la vérité** : il ne faut ni tout croire, ni tout rejeter, il faut **vérifier**.

| Épreuve | Zone | Ce que fait le joueur | Ce qu'il comprend |
|---|---|---|---|
| **PENSER** : *Le tableau de bord parfait* | Aile ouest | Il compare 3 sources : le tableau d'ECHO (qui dit C), les capteurs physiques (B = 71°) et le sol (B tremble). Il pousse le bloc isolant sur **B**. | Une information convaincante n'est pas forcément vraie. |
| **SE SOUVENIR** : *La galerie retouchée* | Aile est | Il trouve les 2 faux souvenirs grâce aux contradictions. Par exemple « Je ne tombe jamais », puis « Je n'ai plus peur de tomber ». Il les sort et pousse à leur place les vrais souvenirs jetés près de la corbeille. | Les souvenirs douloureux donnent leur sens aux souvenirs heureux. |
| **CHOISIR** : *Pilote, conseil ou seule ?* | Hub, puis en haut à gauche | Il a trois façons de passer : le **pilote automatique** (il tourne en rond), le **mode conseil** (ECHO montre le trajet des drones, Nova décide) ou **seule**. Il éteint GEN-3 avec E. | Une machine parfaite décide d'abord pour son propre objectif. |

### Ce que l'environnement révèle, épreuve après épreuve
| Moment | Ce qui apparaît | Ce que le joueur apprend |
|---|---|---|
| Après PENSER | Le tableau d'ECHO se démasque : « Filtre de réalité actif ». | ECHO filtre l'information. |
| Après SE SOUVENIR | Un 6ᵉ cadre, écrit par Nova : « J'efface ma mémoire pour cacher la clé ». | C'est Nova qui a effacé sa propre mémoire. |
| Après CHOISIR | Le jardin d'ECHO disparaît (c'était un hologramme), puis le message du Dr Nour s'affiche. | ECHO contrôle les choix. |

**Confrontation.** ECHO dit 5 répliques. L'une d'elles dépend de `blindTrust`, le nombre de fois où Nova a obéi à ECHO sans vérifier (bloc sur C, trajets en pilote automatique). Ensuite vient le **choix final** : deux fins de même taille et de même couleur, chacune avec un avantage et un coût.

**Commandes :** flèches pour bouger et pousser, **E** pour les dialogues, le mode conseil, les boutons rouges et GEN-3, souris pour le choix final.

---

## 2. Scripts du Level 2 réutilisés
- **Sans modification :**
  - `PushableBlock` : bloc isolant et cristaux-souvenirs ;
  - `Pad` : pads A à D ;
  - `ResetButton` : boutons rouges ;
  - `Virus` : drones ;
  - `PlayerMovement`, `CameraFollow`, `DialogueBox`, `GameHUD`, `LevelStart`, `Floating`, `Glitch`, `Pulsing`.
- **Petits ajouts.** Le Level 2 marche exactement pareil, car les nouvelles valeurs par défaut sont celles d'avant :
  - `ScanScreen` : `promptText` et `scanMessage`. Le même script devient le **mode conseil**.
  - `TrashBin` : `message`. Le même script devient la **corbeille de purge**.
  - (Déjà fait avant : `GameHUD.counterLabel`, `Virus.deathMessage`, `LevelStart.startFragments`, `DialogueBox.JustClosed()`.)

## 3. Les 8 scripts du Level 3
| Script | Rôle | Nouveau ? |
|---|---|---|
| `Level3Manager` | Ouvre les zones dans l'ordre, affiche titres et objectifs, compte `blindTrust` | modifié |
| `ControlNode` | Générateur : `SwitchOff()` (GEN-3 : avec E) | gardé |
| **`ConduitPuzzle`** | Regarde quel pad est pressé pendant 0,7 s. B : GEN-1 s'éteint. C : lumière coupée, B brille, `blindTrust + 1`. | **nouveau** |
| **`MemorySlot`** | Socle de la galerie : `ok = true` si le BON souvenir est dessus. Le souvenir suivant devient chaud ou gris. | **nouveau** |
| `IdentityMirror` | Compte les socles `ok`, règle la transparence du reflet et le pourcentage. À 5/5 : cadre caché + GEN-2. | réécrit, plus simple |
| `AutoPilot` | Pilote automatique (`blindTrust + 1` à chaque trajet) | modifié (1 ligne) |
| `Echo` | Répliques selon `nodesOff`. Révélation différente si `blindTrust > 0`. | modifié |
| `FinalChoice` | 2 boutons, puis dialogue de fin, écran noir, phrases et boutons Rejouer / Quitter | gardé |

Scripts **supprimés** : `Pickup`, `ClaimPanel`, `PurgeBin`. Il n'y a plus d'objets à ramasser ni de documents à lire.

Ce sont toujours les mêmes notions qu'au Level 2 : variables publiques, `if/else`, `for`, `Start/Update`, `OnTriggerEnter2D/Exit2D`, `SetActive`. Aucune coroutine, aucun event, aucune interface, **aucun prefab**.

## 4. Organisation de la scène
```
--- SYSTEM ---    Level3Manager, LevelStart, SpawnPoint, EventSystem
--- WORLD ---     Background, Walls (invisibles), Laser_East, CoreShield, Garden_ECHO
--- THINK ---     GEN-1, Conduit_A..D, Pad_A..D, Sensor_A..D, InsulatorBlock,
                  ResetButton_West, EchoDashboard, EchoDashboard_Truth  (script ConduitPuzzle sur le groupe)
--- REMEMBER ---  GEN-2, Memory_* (7 cristaux), Slot_1..5, PurgeBin, ResetButton_East,
                  IdentityMirror (+ HiddenFrame_15ans)
--- CHOOSE ---    ChoiceZone : GEN-3, ServerBox, Drone_1/2, DronePaths, Pad_Advice, Pad_ECHO_AutoPilot, AutoPath
--- ECHO ---      ECHO, EliasMessage, FinalChoice
```

## 5. Choix techniques à expliquer à l'oral
- **Les erreurs enseignent au lieu de punir.**
  - Si le joueur bloque C, il ne perd pas : la lumière s'éteint, et le vrai conduit brille dans le noir.
  - Si un souvenir est à la mauvaise place, le souvenir suivant reste gris.
- **`holdTime` (0,7 s)** dans `ConduitPuzzle` : faire passer le bloc sur un pad ne compte pas. Il faut l'y poser.
- **Le mode conseil réutilise `ScanScreen` du Level 2**. Au lieu de montrer un pont, il montre les trajets des drones. C'est exactement la fin A : « ECHO conseille, l'humain décide ».
- **Les textes dans le monde** (capteurs, souvenirs, tableau de bord) utilisent `TextMeshPro`. Ils restent lisibles même dans le noir.
- **`blindTrust`** : un simple `int`. Les choix du joueur changent la confrontation.

## 6. Tester
1. Ouvrir `Level3_FinalTruth`, puis cliquer sur **Play**.
2. **Ouest.** Lire les capteurs et pousser le bloc sur C pour voir le piège, puis sur B : GEN-1 s'éteint et le tableau de bord se démasque.
3. **Est.**
   - Pousser vers le bas les souvenirs « Je ne tombe jamais » et « Mon code marche du 1er coup ».
   - Pousser les vrais souvenirs (près de la corbeille) sur les socles 2 (7 ans) et 4 (11 ans).
   - Résultat attendu : identité 100 %, cadre caché, GEN-2 s'éteint.
4. **Hub.**
   - Monter sur le PILOTE AUTOMATIQUE : Nova tourne en rond.
   - Sur le MODE CONSEIL, appuyer sur E : les trajets des drones apparaissent.
   - Aller à GEN-3 (en haut à gauche) et appuyer sur E.
5. **Noyau.** Lire le message d'Elias, parler à ECHO, choisir une fin. Recommencer avec l'autre fin.
6. **Raccourci de test** (en Play) : *Tools > THE LAST MEMORY > Test : éteindre le générateur suivant*.

> ⚠️ **Dans l'éditeur seulement** : si la vue Game est agrandie (double-clic sur l'onglet), la fenêtre « Unity Version Control » peut s'ouvrir par-dessus la partie droite. Elle empêche alors de cliquer sur le bouton de la fin B. Ce n'est pas un bug du jeu : il suffit de ne pas agrandir la vue Game, ou de fermer cette fenêtre.
