# Tetris 2D & Tetris 3D pour la réalité augmentée (Unity)

Projet réalisé à **CPE Lyon**, en deux parties :

1. **Un Tetris 2D complet** (`My project/`)
2. **Un prototype de Tetris 3D pensé pour la réalité augmentée** (`New Unity Project/`), dans le prolongement du projet [unity-realite-augmentee](https://github.com/Henri-Berthelot/unity-realite-augmentee)

## Tetris 2D

- Les 7 tétrominos (I, O, T, J, L, S, Z) sur une grille de 10 × 20, construite avec une Tilemap
- Rotation selon le standard **SRS** (Super Rotation System), avec tests de **wall kicks**
- **Pièce fantôme** qui montre où la pièce va tomber
- Chute rapide (*hard drop*) et délai de verrouillage
- Suppression des lignes complètes, score et accélération progressive de la chute
- Écran de fin de partie

## Tetris 3D pour la réalité augmentée

- Pièces modélisées en cubes, avec un matériau par type de pièce
- Physique Unity (Rigidbody) et murs latéraux avec matériau physique dédié
- Déplacement avec le nouvel **Input System** de Unity, rotation par pas de 90° (touches O et P)
- Une scène `tetris` et une scène `RA`, prévue pour jouer sur un plateau réel filmé par la caméra

## Lancer le projet

Ouvrir `My project` ou `New Unity Project` avec **Unity 2023.1** (Unity Hub → Add project), puis ouvrir la scène voulue dans `Assets/Scenes/` et appuyer sur Play.

## Sources

- Système de rotation SRS : [tetris.fandom.com/wiki/SRS](https://tetris.fandom.com/wiki/SRS)
- Wall kicks : [tetris.fandom.com/wiki/Wall_kick](https://tetris.fandom.com/wiki/Wall_kick)
- Tutoriel vidéo : [youtube.com/watch?v=ODLzYI4d-J8](https://www.youtube.com/watch?v=ODLzYI4d-J8)

## Polices

- **Pixelated** par Greenma201 (Fontstruct), sous licence [CC BY-SA 3.0](http://creativecommons.org/licenses/by-sa/3.0/), voir `license.txt` et `read me.txt`
- **Stocky**, police gratuite de .ttf, voir `readme.txt`
