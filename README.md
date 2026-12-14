# Frame Rate Fury

Shoot'em up spatial 2D vertical, développé avec **Unity 6 (6000.3.1f1)**, pour PC et Android.

## Composition du groupe

| Nom | Prénom | Rôle |
|---|---|---|
| _à compléter_ | _à compléter_ | _à compléter_ |
| _à compléter_ | _à compléter_ | _à compléter_ |

## Description du projet

Le joueur pilote un vaisseau qui tire automatiquement vers le haut. Il doit survivre à des **vagues d'ennemis** qui tirent sur lui, tout en évitant des **astéroïdes** qui tombent en continu.

- Le jeu se termine par une **victoire** quand toutes les vagues sont éliminées, ou par une **défaite** quand la barre de vie du joueur tombe à zéro. Un panneau de fin s'affiche alors, avec le score final.
- Chaque ennemi ou astéroïde détruit rapporte des points.
- L'interface affiche le score, le numéro de vague, la barre de vie, les FPS et le nombre d'entités présentes.
- Deux modes de contrôle sont disponibles : **joystick dynamique** et **drag** (le vaisseau suit le doigt).
- Le projet est conçu pour étudier les performances : **object pooling** pour les projectiles et les astéroïdes, et un bouton de test qui fait apparaître des ennemis supplémentaires.

## Mode d'emploi

### Lancer le jeu dans l'éditeur

1. Installer **Unity 6000.3.1f1** (Unity Hub).
2. Ouvrir le dossier du projet avec Unity Hub.
3. Ouvrir la scène `Assets/Scenes/MainMenu`.
4. Appuyer sur **Play**, puis sur le bouton **Jouer**.

### Installer sur Android

1. *File > Build Profiles > Android > Switch Platform*.
2. Activer le **débogage USB** sur le téléphone et le brancher.
3. Choisir l'appareil dans **Run Device**, puis cliquer sur **Build And Run**.

### Contrôles

| Action | PC (éditeur) | Téléphone |
|---|---|---|
| Déplacer le vaisseau | Souris maintenue (mode Drag) | Doigt (joystick ou drag) |
| Tirer | Automatique | Automatique |
| Pause | Bouton pause en bas à droite | Bouton pause en bas à droite |

### Menu pause

Reprendre la partie, ouvrir les options (changer le mode de contrôle), retourner au menu principal, ou lancer le **test de performances** (fait apparaître 10 ennemis supplémentaires à chaque appui).

## Éléments aléatoires

Tous les tirages utilisent `UnityEngine.Random.Range`, avec une **distribution uniforme** : chaque valeur de l'intervalle a la même probabilité. Les valeurs moyennes ci-dessous sont donc la moyenne des bornes.

### Astéroïdes (`AsteroidSpawner`, `Asteroid`)

| Élément aléatoire | Intervalle | Valeur moyenne | Remarque |
|---|---|---|---|
| Délai entre deux astéroïdes | 1,5 s à 3,5 s | 2,5 s | environ 24 astéroïdes par minute |
| Délai avant le premier astéroïde | 2 s (fixe) | 2 s | |
| Vitesse de chute | 0,2 à 1,0 unité/s | 0,6 unité/s | |
| Taille (multiplicateur d'échelle) | x1,0 à x3,0 | x2,0 | appliquée à l'échelle d'origine du prefab |
| Position horizontale | toute la largeur de l'écran, moins 5 % de marge de chaque côté | centre de l'écran | apparition 0,2 unité au-dessus de l'écran |

Chaque astéroïde réapparaît avec de nouvelles valeurs : les objets du pool sont réinitialisés à chaque réutilisation.

### Ennemis (`Enemy`)

| Élément aléatoire | Intervalle | Valeur moyenne | Remarque |
|---|---|---|---|
| Distance d'un déplacement horizontal (types 1 et 3) | 0,1 à 0,8 unité | 0,45 unité | nouvelle cible toutes les 3 s, direction alternée gauche/droite |
| Distance d'un déplacement vertical (type 2) | 0,2 à 0,6 unité | 0,4 unité | nouvelle cible toutes les 3 s, direction alternée haut/bas |
| Réussite d'un tir | tirage de 1 à 100 comparé à `shootPercentage` | 100 % par défaut | modifiable par prefab dans l'Inspector |

Le déplacement est limité aux bords de l'écran, donc la distance réellement parcourue peut être plus courte près d'un bord.

