# pingpong

Jeu de ping-pong en 2D fait avec **Unity** et **C#**.

👉 **Jouer en ligne :** https://thomasp-git.github.io/pingpong/

## Le jeu
- Deux barres, une balle : le premier à **5 points** gagne.
- Mode **contre l'ordinateur** : la barre adverse suit la balle toute seule.
- Plusieurs terrains : un terrain normal, un terrain plus petit (« cube », où les barres vont plus vite) et un terrain avec un **obstacle qui bouge au milieu**.
- Menu principal, choix du niveau, écran de fin et bouton pour quitter.

## Commandes
| Touche | Action |
|---|---|
| Flèches haut / bas | Monter / descendre la barre |
| Z / S | Monter / descendre la barre |
## Ce que j'ai codé
| Script | Rôle |
|---|---|
| `mouvob/mouvb.cs` | La balle : départ au hasard, vitesse constante, **angle de rebond selon l'endroit où elle touche la barre**, accélération à chaque rebond |
| `mouvob/mouvj.cs` | Les barres : joueur au clavier ou **IA** qui suit la balle, limites haut/bas |
| `mouvob/milieu.cs` | L'obstacle qui fait des allers-retours au milieu du terrain |
| `score/point.cs` | Les buts, le score, la remise au centre et la victoire à 5 points |
| `menu/*.cs` | Menu, choix du niveau, croix pour revenir au menu, quitter |

## Technologies
Unity 6 · C# · Rigidbody2D / physique 2D · TextMeshPro · export WebGL sur GitHub Pages

## Contenu du dépôt
- `Scripts/` : le code C# du jeu
- `Build/`, `TemplateData/`, `index.html` : la version WebGL jouable dans le navigateur

Auteur : Thomas Perez
