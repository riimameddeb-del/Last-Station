# Last Station — Run Through the Wild

Jeu de course infinie en 3D réalisé avec **Unity** (C#).
Amy court à travers une gare abandonnée que la forêt a reprise : elle doit éviter les trains, sauter les barrières, rouler sous les murs et ramasser un maximum de pièces.

▶️ **Jouer dans le navigateur :** https://riimameddeb-del.itch.io/last-station

## Le jeu

- **Deux voies** de rails, avec un décor qui se répète à l'infini devant le joueur.
- **Trois types d'obstacles** :
  - les **trains** arrivent en face et sont mortels ;
  - les **barrières** se sautent ;
  - les **murs bas** se passent en roulade.
- **Chocs et ralentissement** : chaque choc contre un obstacle ralentit Amy et la caméra se rapproche. Au 4ᵉ choc, Amy est rattrapée et la partie est perdue. Sans nouveau choc pendant 30 secondes, elle retrouve toute sa marge.
- **Saut dynamique** : Amy monte avec une gravité normale puis redescend plus vite, pour un saut plus nerveux. En l'air, la flèche ↓ (ou S) la fait **redescendre immédiatement** : pratique pour enchaîner sur une roulade.
- **Difficulté progressive** : la vitesse augmente par paliers tous les 200 pas, jusqu'à une vitesse maximale. Les animations de course accélèrent avec elle.
- **Score** : le nombre de pas parcourus et les pièces ramassées, affichés en jeu et sur l'écran de fin.
- **Interface** : écran de départ (Jouer, Instructions, Quitter), compte à rebours 3-2-1, menu pause (Continuer, Recommencer, Quitter) et écran Game Over.
- **Sons** : bruits de pas, pièces ramassées et son 3D des trains qui approchent.

## Commandes

| Action | Touches |
|---|---|
| Changer de voie | ← / → ou A / D |
| Sauter | ↑ / W / Espace |
| Rouler (au sol) | ↓ / S |
| Redescendre vite (en l'air) | ↓ / S |
| Pause | Échap |

## Scripts

| Script | Rôle |
|---|---|
| `PlayerMovement.cs` | Déplacement sur deux voies, saut, redescente rapide, roulade, vitesse des animations |
| `PlayerCollision.cs` | Obstacles, chocs, ralentissement, vitesse par paliers, score, mort et Game Over |
| `CameraFollow.cs` | Caméra qui suit la course et se rapproche après un choc |
| `TileManager.cs` | Création du décor à l'infini devant le joueur et suppression derrière lui |
| `TrainObstacle.cs` | Trains qui démarrent à l'approche du joueur, avec son 3D |
| `RollWall.cs` | Murs franchissables uniquement en roulade |
| `PlayerCoins.cs` / `Coin.cs` | Pièces : rotation, ramassage, son et compteur |
| `FootstepSound.cs` | Bruits de pas synchronisés avec la course |
| `StartScreen.cs` | Écran de départ, instructions et compte à rebours |
| `PauseMenu.cs` | Pause, reprise, recommencer et retour à l'écran de départ |

## Technologies

Unity 6 (6000.4), C#, Universal Render Pipeline, Input System, TextMeshPro, build WebGL.

## Crédits

- Personnage et animations : [Mixamo](https://www.mixamo.com) (Adobe)
- Décors, ciel, interface et sons : packs gratuits de l'Unity Asset Store (gare abandonnée, forêt low poly, ciels AllSky, lampadaires, ponts, gemmes, interface StoneUI, sons de pas The Sound Guild, Casual Game Sounds, effets sonores Gregor Quendel)

---

Réalisé par **Rima Meddeb** — [Portfolio](https://riimameddeb-del.github.io/Portfolio)
