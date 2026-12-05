# THE LAST MEMORY — Level 3 « THE FINAL TRUTH »
## Guide rapide (version « niveau de réflexion »)

Conception détaillée des énigmes (indices, raisonnement, solutions) : `Level3_Reconception.md`.
Scène : `Assets/_Project/Scenes/Level3_FinalTruth.unity`.
Sauvegarde de l'ancienne version : `Backups/2026-12-04_avant_reconception/`.

---

## 1. Le niveau en 30 secondes

| Ordre | Lieu | Épreuve | Réussite → |
|---|---|---|---|
| 1 | Aile ouest | **PENSER** : trouver le journal falsifié (n°3) et la vraie cause (ECHO) | GEN-1 s'éteint, le laser de l'aile est disparaît |
| 2 | Aile est | **COMPRENDRE** : frise A, D, B, E, C et souvenir F sur le socle IMPLANTÉ | GEN-2 s'éteint, le laser du haut gauche disparaît |
| 3 | Haut gauche | **CHOISIR** : énergie Calcul ECHO 0, Hôpital 3, Pompes 2, Serres 2, Habitations 3 | GEN-3 s'éteint, le bouclier du noyau tombe |
| 4 | Noyau | Console du noyau : révélation, Protocole Nour, fin unique | 3/3 fragments, écran de fin |

Aucune mort possible dans ce niveau : une erreur ne remet rien à zéro, le joueur corrige et réessaie.

---

## 2. Les scripts du Level 3 (dossier `Scripts/Level3`)

| Script | Rôle |
|---|---|
| **ChoiceTerminal** | Console à choix : E fait défiler `options[]`, la valeur est dans `value`. Sert pour les journaux, la cause, les socles et les jauges d'énergie. |
| **TruthPuzzle** | Épreuve 1 : vérifie qu'un seul journal est marqué, que c'est le n°3, et que la cause est ECHO. |
| **TimelinePuzzle** | Épreuve 2 : vérifie les socles (vides, doublons, nombre de bonnes places). |
| **EnergyPuzzle** | Épreuve 3 : affiche le total et la performance, puis simule la nuit règle par règle. |
| **ControlNode** | Un générateur : `SwitchOff()` le rend gris et rouge, puis prévient le Level3Manager. |
| **Level3Manager** | Compte les générateurs, enlève les lasers et le bouclier, affiche le titre de l'étape. |
| **Echo** | Une phrase courte d'ECHO selon la progression. |
| **FinalEnding** | Révélation, Protocole Nour, ECHO devient bleu, écran noir, phrases, boutons Rejouer / Quitter. |

Scripts du Level 2 réutilisés tels quels : PlayerMovement, DialogueBox, GameHUD, CameraFollow, LevelStart, MemoryFile (avec la case `addClue = false` pour les rapports), Glitch, Pulsing, Floating.

---

## 3. Modifier les textes, les indices ou les solutions

Tout se règle dans l'**Inspector** (aucun code à changer) :
- **Journaux de l'épreuve 1** : objets `Salle1_Penser/Journal_1...6`, enfant `Log` (TextMeshPro).
- **Bonne réponse de l'épreuve 1** : `Terminal_Soumettre` → TruthPuzzle → `falseLog` (2 = journal n°3) et `goodCause` (2 = ECHO).
- **Souvenirs de l'épreuve 2** : objet `MemoryBoard_Text` ; la solution est dans `Terminal_Restaurer` → TimelinePuzzle → `solution` (1 = A, 2 = B, ... 6 = F).
- **Rapports de l'épreuve 3** : `Rapports_Ecartes` → MemoryFile → `lines`. Les règles elles-mêmes sont dans `EnergyPuzzle.Simulate()`.
- **Dialogues** : `Level3Manager` (titres, objectifs, réactions après chaque générateur), `ECHO` → Echo, `Console_Noyau` → FinalEnding (révélation, protocole, phrases de fin).
- Format d'une ligne de dialogue : `"NOM : texte"` (espace, deux-points, espace).

⚠ Le menu **Tools > THE LAST MEMORY > Construire le Level 3** reconstruit toute la scène à partir du code de `Assets/Editor/Level3Builder.cs`. Si tu modifies des textes à la main dans l'Inspector, ne relance pas ce menu (ou recopie tes textes dans le Builder).

## 4. Tester vite
En Play mode : **Tools > THE LAST MEMORY > Test : éteindre le générateur suivant** saute une épreuve.

## 5. Vérifié en Play mode (04/12/2026)
- Épreuve 1 : règle « un seul journal », mauvaise cause, indice à la 2e erreur, bonne réponse.
- Épreuve 2 : socles vides, mauvaise frise (réaction d'ECHO puis « 4 souvenirs sur 6 à leur place »), bonne frise.
- Épreuve 3 : lecture des rapports (le compteur ne bouge pas), plan d'ECHO (« respirateurs »), indice, bonne répartition.
- Fin : console du noyau, révélation, protocole, écran noir, boutons ; Rejouer recharge la scène.
- Console Unity : 0 erreur.
