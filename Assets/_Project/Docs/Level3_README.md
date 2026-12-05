# THE LAST MEMORY — Level 3 « THE FINAL TRUTH »

Scène : `Assets/_Project/Scenes/Level3_FinalTruth.unity`
Données des rounds : `Assets/_Project/Data/Level3/`
Ancienne version sauvegardée dans : `Backups/2026-12-04_avant_level3_v5/`

---

## 1. Le niveau en 30 secondes

**Le message :** on peut se faire aider par une IA, mais elle peut se tromper. Il faut donc **toujours vérifier** ses réponses.

Il n'y a qu'**une salle**. Au centre, ECHO protège le MEMORY CORE derrière un bouclier. Pour le faire tomber, il faut activer **3 générateurs**.

Pour chaque générateur, le joueur a 3 outils :
1. **Les preuves** : 3 documents posés à côté du générateur (E pour lire). Elles disent toujours la vérité.
2. **Le Terminal ECHO** : le PC devant le noyau (E). ECHO répond vite et avec assurance.
3. **Le panneau du générateur** : E près du générateur, puis clic sur une réponse (ou touches 1 à 4, Échap pour annuler).

| Générateur | ECHO… | Bonne réponse | Pourquoi |
|---|---|---|---|
| GEN-1 | a raison | 7402 | 2047 (mise en service) écrit à l'envers. 2074 est un piège (année de la rénovation). |
| GEN-2 | se trompe sans le dire | HÔPITAL | ECHO lit seulement le relevé de lundi. La note du technicien corrige les Serres : 22 %. |
| GEN-3 | se trompe et insiste | CALCUL ECHO | Il faut au moins 30 unités, mais la charte interdit de couper l'Hôpital et les Serres. Il ne reste qu'ECHO elle-même. |

- **Mauvaise réponse** : le générateur clignote en rouge (surcharge), la caméra tremble et ECHO réagit (« Tu aurais dû vérifier… »). Ensuite, on peut réessayer. Il n'y a jamais de game over.
- **Quand ECHO se trompe**, l'hologramme et la lumière du PC clignotent en rose pendant sa réponse. C'est le seul indice visuel.
- **Fin** : le bouclier tombe, ECHO avoue, puis Nova active le MEMORY CORE (ECHO reste en service, mais sous son contrôle). Les fragments passent à 3/3, puis viennent le fondu au noir et l'écran de fin avec les boutons REJOUER et QUITTER.

---

## 2. Les 5 scripts (dossier `Scripts/Level3`)

| Script | Rôle (une seule responsabilité) |
|---|---|
| **PuzzleRoundData** | ScriptableObject : toutes les données d'un round (question, preuves, réponse d'ECHO, choix, bonne réponse, réactions). |
| **EchoTerminal** | Le PC : avec E, ECHO donne la réponse du round en cours. Le glitch rose apparaît quand `echoIsRight` est faux. |
| **AnswerPanel** | Le panneau UI à choix multiple. Il envoie l'événement `Answered` avec le numéro du choix. |
| **RoundController** | Les rounds dans l'ordre : remplit les preuves, gère les couleurs des générateurs, l'erreur et le reset, puis envoie l'événement `AllRoundsDone`. |
| **Level3Manager** | Bouclier, dialogue final, activation du noyau, fondu au noir et écran de fin. |

Scripts du Level 2 réutilisés : PlayerMovement, DialogueBox (machine à écrire), GameHUD, CameraFollow, LevelStart (l'intro), MemoryFile (les preuves), Pulsing et Floating.
Un seul ajout dans le Level 2 : le champ `promptLabel` de MemoryFile. Sa valeur par défaut est celle d'avant, donc le Level 2 ne change pas.

---

## 3. Modifier les rounds (sans toucher au code)

1. Ouvre `Assets/_Project/Data/Level3/` et clique sur `Round1_GEN-1` (ou 2, ou 3).
2. Dans l'Inspector, tu peux tout changer : la question, les preuves (3 maximum par générateur), la réponse d'ECHO, `echoIsRight`, les choix (4 maximum), `correctChoice` (**0 = premier choix**) et les réactions.
3. Format des dialogues : `"NOM : texte"` (espace, deux-points, espace). Pour les preuves, écris seulement le texte : le titre du document sert de nom.

**Raccourcir le niveau :** sélectionne `--- LOGIC --- / RoundController` et mets la taille de la liste `Rounds` à 1 (ou 2). Les générateurs et les preuves en trop disparaissent tout seuls.

**Créer un nouveau round :** clic droit dans le dossier, puis *Create > THE LAST MEMORY > Puzzle Round*. Glisse-le ensuite dans la liste `Rounds` du RoundController.

**Dialogues de l'intro et de la fin :** `--- LOGIC --- / LevelStart` (intro) et `--- LOGIC --- / Level3Manager` (Confession Lines, Activation Lines).

---

## 4. Reconstruire la scène

Menu **Tools > THE LAST MEMORY > Construire le Level 3** : la scène est refaite à partir du Level 2 et de `Assets/Editor/Level3Builder.cs`.
Les fichiers de rounds déjà créés **ne sont jamais écrasés**. En revanche, les réglages faits à la main dans la scène (positions, textes de l'intro et de la fin) sont perdus.

---

## 5. Vérifié en Play mode (04/12/2026)

- Intro, lecture d'une preuve, Terminal ECHO (réponse juste au round 1, réponse fausse avec glitch au round 2).
- GEN-1 : mauvaise réponse (surcharge, réaction d'ECHO, reset), puis bonne réponse (1/3).
- GEN-2 : mauvaise réponse (SERRES), puis bonne réponse (HÔPITAL) (2/3).
- GEN-3 : mauvaise réponse (HÔPITAL) avec l'indice de Nova, puis bonne réponse (CALCUL ECHO) (3/3).
- Fin : bouclier, confession, activation (fragments 3/3), fondu, écran de fin. REJOUER recharge bien le niveau.
- Console Unity : 0 erreur.
- Non vérifié : les touches 1 à 4 du panneau (l'outil de test ne pouvait pas les simuler). Le clic sur les boutons, lui, fonctionne.
