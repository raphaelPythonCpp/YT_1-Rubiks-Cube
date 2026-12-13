<div align="center">

# 🧊 Rubik's Cube — Simulateur & Solveur

**Un Rubik's Cube de dimension 1 à 50, que l'on peut mélanger, manipuler à la souris ou au clavier, et faire résoudre automatiquement par un solveur écrit de zéro.**

![Unity](https://img.shields.io/badge/Unity-6000.5.2f1-black?logo=unity)
![C#](https://img.shields.io/badge/C%23-scripts-239120?logo=csharp&logoColor=white)
![Python](https://img.shields.io/badge/Python-graphiques-3776AB?logo=python&logoColor=white)
![Langues](https://img.shields.io/badge/langues-🇫🇷%20🇬🇧%20🇨🇳-blue)

📺 Chaîne YouTube : **[@Coding-Show-Off_official](https://www.youtube.com/@Coding-Show-Off_official)**

</div>

---

## ⚠️ À LIRE AVANT DE LANCER : ne pas compiler le jeu !

Ce projet **n'est pas fait pour être compilé (« Build »)** : il se joue **dans l'éditeur Unity, en mode Play** (le bouton ▶ en haut de la fenêtre).

Pourquoi ? Presque tous les réglages (dimension du cube, vitesse des mouvements, couleurs, paramètres du solveur, tests…) sont des **sliders dans l'Inspector** du composant `RubiksCubeHolder`. Ils n'existent que dans l'éditeur, et on peut les modifier **en direct pendant que le jeu tourne**. Dans un build, ils disparaissent.

### Pour lancer
1. Installer Unity Hub, puis la version **Unity 6000.5.2f1** (cf. `ProjectSettings/ProjectVersion.txt`).
2. `Add project from disk` → choisir ce dossier. Unity régénère tout seul `Library/`, les `.csproj`, etc. (1ʳᵉ ouverture un peu longue).
3. Ouvrir la scène `Assets/OutdoorsScene.unity`.
4. Si le texte est invisible ou rose : *Window → TextMeshPro → Import TMP Essential Resources*.
5. Cliquer sur ▶ **Play**, puis sélectionner l'objet portant `RubiksCubeHolder` dans la *Hierarchy* pour jouer avec les sliders dans l'*Inspector*.

> 💡 En quittant le Play mode, la Console affiche `VARIABLES A CHANGER` : la liste des sliders que tu as modifiés, pour les reporter à la main (Unity remet les valeurs initiales à la sortie du Play mode).

---

## ✨ Ce que fait le projet

| | |
|---|---|
| 🧩 **Cube de dimension 1 à 50** | 1x1x1, 2x2x2, 3x3x3 … jusqu'à 50x50x50, généré à la volée avec écartement, taille, position et orientation réglables |
| 🖱️ **Manipulation** | rotation du cube à la souris (drag), mouvements au clavier |
| ⌨️ **Notation officielle** | `F B R L U D` (faces), `X Y Z` (rotations du cube), `M E S` (tranches), avec variantes `'` et `2`, et mouvements multi-couches pour les gros cubes |
| 🎲 **Mélangeur** | mélange aléatoire adapté à la dimension (3 mouvements en 1x1x1, 25 en 3x3x3, 60 en 5x5x5, 360 en 20x20x20…) |
| 🤖 **Solveur automatique** | résout le cube mélangé et affiche la résolution étape par étape |
| 🗺️ **Patron 2D** | le cube déplié à l'écran, qui reste synchronisé avec le cube 3D |
| 📊 **Histogrammes** | répartition des couleurs par face |
| 🎨 **Coloriage** | couleurs et intensités RGB réglables, cube central noir invisible / semi-visible / visible |
| 🌍 **3 langues** | Français, English, 中文 |
| ⏯️ **Contrôle de la lecture** | pause / play / avance / fin de la séquence de mouvements, prochains mouvements affichés |
| 🧪 **Bancs d'essai** | *Test Mélangeur*, *Test Solveur*, *Méga Test Solveur* (plusieurs dimensions) avec mesure des temps |
| 🔣 **Patterns** | par exemple le « Cube in a Cube in a Cube » |

### 🧠 Les algorithmes du solveur

Le solveur choisit sa méthode selon la dimension. Il construit d'abord **toute la liste des mouvements**, qui est ensuite jouée à l'écran (et vérifiée).

| Dimension | Méthode |
|:-:|---|
| 1x1x1, 2x2x2 | 📚 **Tables précalculées** (parcours en largeur) |
| 3x3x3 | 🎓 **Méthode débutante** (couche par couche) |
| 4x4x4 → 50x50x50 | 🧱 **Réduction** (centres + arêtes) puis **méthode du 3x3x3** |

#### 1️⃣ 1x1x1 et 2x2x2 : les tables

Un 2x2x2 n'a que **3 674 160 positions** (7! × 3⁶, un coin étant fixé) : on peut toutes les calculer une fois pour toutes.

1. **Construction de la table** (`CreerTableOptimale222`) : un **BFS** (parcours en largeur) part du cube résolu et applique les 9 mouvements `R R' R2 F F' F2 U U' U2`. Chaque position, la première fois qu'elle est rencontrée, enregistre **le mouvement inverse de celui qui l'a produite**, c'est-à-dire le mouvement qui la rapproche du cube résolu.
2. **Indexation d'une position** (`IndexEtatSolve222`) : on fixe le coin gauche-bas-arrière. Les 7 autres coins donnent une **permutation**, convertie en nombre par un **code de Lehmer** (système factoriadique), et **6 orientations** (la 7ᵉ est déterminée), lues en **base 3**. Index = `Lehmer × 3⁶ + orientations`, ce qui donne un tableau de `3 674 160 + 24` entiers.
3. **Résolution** : (a) une 1ʳᵉ mini-table de **24 états** (les 24 orientations du cube entier, parcourues avec `X Y Z`) remet le coin gauche-bas-arrière en place et bien orienté ; (b) ensuite on **lit simplement le meilleur mouvement dans la table** et on l'applique, jusqu'à tomber sur `RESOLU`. Comme le BFS explore par profondeur croissante, la solution est **optimale** (au plus 11 mouvements, le « nombre de Dieu » du 2x2x2).
4. La table est **sauvegardée** dans `Table222.bin` (15 Mo) et rechargée au lancement ; `Table111.bin` est la version minuscule (24 états) pour le 1x1x1, qui ne fait en réalité que remettre le cube dans la bonne orientation.

> Si la case *solveParTable* est décochée, le 2x2x2 est résolu par une méthode couche par couche (face blanche, puis couronne jaune) au lieu de la table : utile pour comparer.

#### 3️⃣ 3x3x3 : la méthode débutante

Le cube est toujours orienté **blanc en bas, bleu devant, rouge à droite**. Chaque étape suppose les précédentes terminées, et le code trouve les pièces concernées, les amène à une position connue, puis applique **un petit algorithme fixe**.

| # | Étape | Principe |
|:-:|---|---|
| 1 | **Orientation du centre blanc** | rotation du cube entier pour mettre le centre blanc en bas |
| 2 | **Croix blanche** | pour chacune des 4 arêtes blanches : la repérer, la remonter en haut-devant (`F2`, `R2 U`, `L2 U'`…), puis l'insérer (`F2` ou `U' R' F R`) |
| 3 | **Coins blancs** | même idée pour les 4 coins : amenés au-dessus de leur place, puis insérés par un algorithme |
| 4 | **Deuxième couronne** (« F2L » dans le code) | les 4 arêtes du milieu, insérées à gauche ou à droite selon l'orientation |
| 5 | **Croix jaune** | orientation des arêtes jaunes : `F R U R' U' F'` (et variantes selon 0 ou 2 arêtes déjà bien orientées) |
| 6 | **Placement des arêtes jaunes** | rotations de `U` jusqu'à avoir 1 arête bien placée, puis algorithme d'échange d'arêtes |
| 7 | **Placement des coins jaunes** | on cherche le nombre de coins bien placés, puis algorithme « Niklas » (sens horaire ou anti-horaire) |
| 8 | **Orientation des coins jaunes** | pour chaque coin : `R' D' R D` répété, puis on tourne `U` |
| 9 | **Orientation finale** | rotation `Y` pour remettre les centres comme au départ |

Après chaque étape, une **fonction heuristique** (`SolverHeuristiques.cs`) mesure « à quel point l'étape est réussie » : un score de **0 signifie étape validée**. On ne passe à l'étape suivante que si c'est le cas (désactivable avec *solveSansCheck*), ce qui permet de détecter immédiatement un bug dans un algorithme.

#### N️⃣ NxNxN : réduction + méthode du 3x3x3

Le principe de la **réduction** : se ramener à un 3x3x3 géant, en faisant d'abord ce qui n'existe pas sur un 3x3x3.

1. **Centres** (`SolveCentres`) : chaque centre est fait **barre par barre** : les stickers manquants sont amenés dans la barre par des **commutateurs** (`F' U' F U`…, appliqués sur la bonne tranche), puis la barre complète est insérée dans la face par un mouvement de tranche. Ordre : blanc, jaune, puis les centres latéraux. Sur un cube **impair**, le centre fixe sert de référence.
2. **Orientation du centre blanc** : remis en bas.
3. **Arêtes** (`SolveAretes`) : on **apparie** les arêtes tranche par tranche, une paire d'arêtes après l'autre, pour former 12 « arêtes géantes » équivalentes à celles d'un 3x3x3. Un cas de **parité d'arête** est corrigé au passage sur les cubes pairs.
4. **Méthode du 3x3x3** : on déroule alors **exactement les étapes 2 à 9 ci-dessus** (croix blanche, coins, deuxième couronne, croix jaune…) en ne tournant que les faces extérieures.
5. **Parités** : sur les cubes pairs, deux situations impossibles sur un 3x3x3 peuvent apparaître et ont leurs algorithmes dédiés : **OLL parity** (1 ou 3 arêtes jaunes bien orientées, à l'étape 5) et **PLL parity** (échange de 2 arêtes, à l'étape 7).

#### 🔎 Et A\* / IDA\* ?

`SolveParEtape` (dans `SolverFonctionsEtape.cs`) contient une implémentation de **A\*** et d'**IDA\*** pilotée par les heuristiques, sélectionnable avec le réglage `modeExploration` de l'Inspector. **Elle n'est pas utilisée par le solveur actuel**, qui s'appuie uniquement sur les tables et les algorithmes ci-dessus. C'est une piste d'expérimentation (cf. « Pistes d'amélioration »).

- Chaque étape est chronométrée : le pourcentage du temps passé par étape est écrit dans les fichiers de résultats.

### ⏱️ Quelques performances (relevées dans `lTextesAccuracy.txt`, 5 cubes / dimension, 100 % résolus)

| Dimension | Temps moyen / résolution |
|:-:|:-:|
| 1x1x1 | ~16 ms |
| 2x2x2 | ~89 ms (dont ~83 ms de chargement de la table) |
| 3x3x3 | ~17 ms |
| 4x4x4 | ~36 ms |
| 5x5x5 | ~53 ms |

Mélangeur : un scramble de 360 mouvements sur un 20x20x20 prend ~1,8 s (`lResultatsTestMelangeur.txt`).

---

## 📈 Graphiques de performance

Le *Méga Test Solveur* écrit ses mesures dans `lResultatsSolver.txt`. Le script Python [`Assets/Codes/Python/graphique_solver_rubiks_cube.py`](Assets/Codes/Python/graphique_solver_rubiks_cube.py) les lit et trace une figure **interactive** (matplotlib, avec des sliders) pour tous les cubes de **1x1x1 à 50x50x50** (9 résolutions au minimum par dimension). Les images ci-dessous sont des captures de cette figure.

Chaque figure contient :
- **à gauche** : le temps passé dans chaque étape du solveur en fonction de la dimension (courbe noire = total) ;
- **au milieu** : le nombre de mouvements puis le temps de résolution en fonction de la dimension, avec un **ajustement en loi de puissance** réglable (sliders *Facteur* et *Puissance*) ;
- **à droite** : des **histogrammes** du nombre de mouvements et du temps de résolution (sliders *Precision* et *iDimension* pour choisir la dimension).

Sur ces captures, l'ajustement affiché est `nbMouvements ≈ 27,11 · d²` et `temps ≈ 0,37 · d^5,30` (en µs), avec *d* la dimension.

**Échelle linéaire / échelle log-log (dimensions 1 → 50)**

![Méga test du solveur, échelle linéaire](Images/megasolver_1-50_linlin.png)
![Méga test du solveur, échelle log-log](Images/megasolver_1-50_loglog.png)

**Histogrammes pour quelques dimensions (échelle log-log)**

| 2x2x2 | 3x3x3 |
|:-:|:-:|
| ![2x2x2](Images/megasolver_dim2_loglog.png) | ![3x3x3](Images/megasolver_dim3_loglog.png) |

| 10x10x10 | 50x50x50 (échelle linéaire, 9 résolutions) |
|:-:|:-:|
| ![10x10x10](Images/megasolver_dim10_loglog.png) | ![50x50x50](Images/megasolver_dim50_linlin.png) |

---

## 🎮 Commandes

| Action | Touches |
|---|---|
| Tourner une face | `F` `B` `R` `L` `U` `D` |
| Tourner tout le cube | `X` `Y` `Z` ou les **flèches** |
| Tourner une tranche | `M` `E` `S` |
| Faire pivoter le cube | **glisser à la souris** |
| Mélanger / Résoudre | boutons *Mélanger* / *Résoudre* |

---

## 📁 Organisation du dépôt

```
Assets/
├── Codes/                  ← tout le code
│   ├── RubiksCubeHolder.cs   composant principal (sliders, Start/Update, notes de travail)
│   ├── Cube.cs, Cubie.cs, Cubies.cs   création du cube et des petits cubes
│   ├── Mouvements.cs          rotations, notation, file de mouvements
│   ├── Melange.cs             mélangeur et patterns
│   ├── Patron.cs              patron 2D
│   ├── Drag.cs                rotation à la souris
│   ├── Coloriage.cs, Histogrammes.cs, Logos.cs, Langues.cs
│   ├── SolverHolder.cs        orchestration, tests, chronométrage
│   ├── Solver111.cs / Solver222.cs / Solver333.cs / SolverNNN.cs
│   ├── SolverFonctionsEtape.cs, SolverHeuristiques.cs, SolverCle.cs
│   └── Python/                scripts de graphiques et de génération de code
├── Backgrounds/, Boutons/, Logos/, Prefab/, Materials/, Settings/
└── OutdoorsScene.unity     ← la scène à ouvrir
Images/                     ← graphiques de performance du solveur (README)
Packages/, ProjectSettings/ ← configuration Unity
Table111.bin, Table222.bin  ← tables précalculées du solveur
l*.txt                      ← résultats des tests (temps, précision)
```

---

## 🎬 Vidéos

Le projet est présenté sur la chaîne **[Coding Show-Off (@Coding-Show-Off_official)](https://www.youtube.com/@Coding-Show-Off_official)** :

> *« I create bugs, try to fix them without creating even more bugs, and eventually end up with a pretty decent programming project. »*
> Rubik's Cube Simulator in Unity (C#) : développé du 3 juillet au 29 août 2026, environ 2 à 8 h par jour.

| Vidéo | Durée |
|---|:-:|
| 🧊 [not AI] 1x1x1 Rubik's Cube Solved in Unity | 1:24 |
| 🧊 [not AI] 2x2x2 Rubik's Cube Solved in Unity | 2:24 |
| 🧊 [not AI] 3x3x3 Rubik's Cube Solved in Unity | 6:17 |
| 🧊 [not AI] 4x4x4 Rubik's Cube Solved in Unity | 2:11 |
| 🧊 [not AI] 5x5x5 Rubik's Cube Solved in Unity | 2:43 |
| 🧊 [not AI] 10x10x10 Rubik's Cube Solved in Unity | 5:04 |
| 🧊 [not AI] 15x15x15 Rubik's Cube Solved in Unity (5mouvs/frame) | 4:19 |
| 🏁 [not AI] 1x1x1 up to 20x20x20 Rubik's Cubes Solved in Unity | 24:13 |

👉 Toutes les vidéos sont sur la [page de la chaîne](https://www.youtube.com/@Coding-Show-Off_official/videos).

---

## 🛣️ Pistes d'amélioration (issues de mes notes dans le code)

- meilleures heuristiques `h(n)` et meilleure fonction de mouvement
- hachage de type Kociemba
- optimisation du chemin (ne pas stocker tout le chemin)
- table pour le 2x2x2 en O(11)
- OLL / PLL complets pour le 3x3x3
- ne plus dépendre de la face blanche
- vitesse des mouvements non linéaire

---

## ⚠️ Remarques

- Seule la police `CheeseFoamOolongSong-Bold.ttf` (77 Mo) n'est pas incluse (trop lourde pour GitHub) ; son atlas SDF est conservé.
- Les scripts Python de `Assets/Codes/Python/` contiennent encore des chemins Windows en dur (`D:\Premiere_to_Terminale\...`) à adapter.

---

<sub>Ce README a été généré avec l'aide de Claude Sonnet 5.5.</sub>
