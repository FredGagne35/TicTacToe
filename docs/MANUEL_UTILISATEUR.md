# Tic-Tac-Toe – Manuel d'utilisation

[English](USER_MANUAL.md) · **Français**

Jouez au Tic-Tac-Toe contre l'ordinateur, directement sur les touches à écran de votre clavier Logitech
MX Creative Keypad. Vous êtes **X** (cyan), l'ordinateur est **O** (orange).

<p align="center"><img src="images/board-playing.png" width="290" alt="Une partie en cours sur le clavier"></p>

## Sommaire

1. [Configuration requise](#configuration-requise)
2. [Installation](#installation)
3. [Mettre le jeu sur une touche](#mettre-le-jeu-sur-une-touche)
4. [Le menu](#le-menu)
5. [Jouer une partie](#jouer-une-partie)
6. [Niveaux de difficulté](#niveaux-de-difficulté)
7. [Qui commence](#qui-commence)
8. [Score](#score)
9. [Questions et dépannage](#questions-et-dépannage)
10. [Assistance](#assistance)

## Configuration requise

- Un clavier Logitech **MX Creative Keypad** (MX Creative Console).
- **Logi Options+** sous Windows, avec le Logi Plugin Service (installé avec Logi Options+).

## Installation

- **Depuis le Logi Marketplace** : recherchez **Tic-Tac-Toe** et installez-le.
- **Depuis GitHub** : téléchargez `TicTacToe.lplug4` dans la
  [dernière version](https://github.com/FredGagne35/TicTacToe/releases/latest), double-cliquez sur le fichier,
  puis confirmez l'installation.

## Mettre le jeu sur une touche

1. Ouvrez **Logi Options+** et sélectionnez votre MX Creative Keypad.
2. Dans la liste des actions, ouvrez **Tic-Tac-Toe**.
3. Faites glisser l'action **Tic-Tac-Toe** sur la touche de votre choix.

<img src="images/key-launch.png" width="64" alt="Touche du jeu"> La touche affiche maintenant un petit plateau de jeu.
Cette seule touche contient tout le jeu : il n'y a rien d'autre à configurer.

Appuyez dessus pour ouvrir le jeu. Le jeu occupe alors les 9 touches et s'ouvre toujours sur son menu.

## Le menu

<p align="center"><img src="images/menu.png" width="290" alt="Le menu sur les 9 touches"></p>

| Touche | | Rôle |
|---|---|---|
| <img src="images/key-play.png" width="56" alt=""> | **Jouer** | Reprend la partie en cours, ou en commence une nouvelle s'il n'y en a pas. |
| <img src="images/key-difficulty-medium.png" width="56" alt=""> | **Difficulté** | Chaque appui passe au niveau suivant : Facile → Moyen → Imbattable → Facile. Voir [Niveaux de difficulté](#niveaux-de-difficulté). |
| <img src="images/key-first-alternate.png" width="56" alt=""> | **Qui commence** | Chaque appui passe à l'option suivante : à tour de rôle → vous → l'ordinateur. Voir [Qui commence](#qui-commence). |
| <img src="images/key-score-wins.png" width="56" alt=""> | **Vos victoires** | Nombre de parties que vous avez gagnées. |
| <img src="images/key-score-losses.png" width="56" alt=""> | **Victoires de l'ordinateur** | Nombre de parties gagnées par l'ordinateur. |
| <img src="images/key-score-draws.png" width="56" alt=""> | **Parties nulles** | Nombre de parties nulles. |
| <img src="images/key-reset.png" width="56" alt=""> | **Remise à zéro** | Remet les trois scores à zéro, après confirmation. Voir [Score](#score). |
| <img src="images/key-quit.png" width="56" alt=""> | **Quitter** | Ferme le jeu et vous rend vos touches habituelles. |

La touche du bas au milieu n'est pas utilisée. Les nombres sur les images ne sont que des exemples.

> Changer la difficulté ou le joueur qui commence abandonne la partie en cours. Cette partie n'est pas comptée dans le score.

## Jouer une partie

1. Dans le menu, appuyez sur **Jouer**. Le plateau 3×3 apparaît : chaque touche est une case.
2. Appuyez sur une case vide pour y placer votre **X**. Les cases vides affichent un petit point.
3. L'ordinateur répond après une demi-seconde. Son dernier coup a un fond plus clair, pour que vous voyiez où il a joué.
4. Continuez jusqu'à ce que l'un de vous aligne trois symboles, ou que le plateau soit plein.

Un appui sur une case déjà prise, ou pendant que l'ordinateur joue, est ignoré.

### Fin de la partie

| Vous avez gagné | Vous avez perdu |
|---|---|
| <img src="images/board-won.png" width="250" alt="Ligne gagnante en vert"> | <img src="images/board-lost.png" width="250" alt="Ligne de l'ordinateur en rouge"> |
| Votre ligne gagnante devient **verte**. | La ligne de l'ordinateur devient **rouge**. |

Les autres cases sont assombries. En cas de partie nulle, tout le plateau est assombri. Le score est mis à jour automatiquement.

**Appuyez sur n'importe quelle case pour commencer une nouvelle partie.**

### Revenir au menu

**Maintenez une case enfoncée** pour revenir au menu. La partie en cours est gardée : appuyez sur **Jouer** pour la reprendre.

## Niveaux de difficulté

| Touche | Niveau | Comment joue l'ordinateur |
|---|---|---|
| <img src="images/key-difficulty-easy.png" width="56" alt=""> | **Facile** (1 point vert) | Gagne quand il le peut, sinon joue au hasard. |
| <img src="images/key-difficulty-medium.png" width="56" alt=""> | **Moyen** (2 points jaunes) | Gagne ou vous bloque quand il le peut, sinon joue le meilleur coup la plupart du temps (60 %). |
| <img src="images/key-difficulty-unbeatable.png" width="56" alt=""> | **Imbattable** (3 points rouges) | Joue parfaitement : au mieux, vous ferez match nul. |

Le jeu démarre au niveau **Moyen**.

## Qui commence

Le petit triangle vert désigne le joueur qui commence.

| Touche | Réglage | Qui commence |
|---|---|---|
| <img src="images/key-first-alternate.png" width="56" alt=""> | **À tour de rôle** (X et O) | Vous commencez la première partie, puis on alterne à chaque nouvelle partie. |
| <img src="images/key-first-player.png" width="56" alt=""> | **Vous** (X) | Vous commencez toujours. |
| <img src="images/key-first-computer.png" width="56" alt=""> | **L'ordinateur** (O) | L'ordinateur commence toujours. |

Le jeu démarre en mode **À tour de rôle**.

## Score

Le menu affiche vos victoires, celles de l'ordinateur et les parties nulles. Chaque partie terminée est comptée aussitôt.

Pour remettre le score à zéro :

1. Appuyez sur **Remise à zéro**. <img src="images/key-reset-confirm.png" width="40" alt="Touche de confirmation rouge"> La touche devient rouge avec un crochet.
2. Appuyez de nouveau **dans les 3 secondes** pour confirmer. Les trois scores reviennent à zéro.

Si vous attendez plus longtemps ou appuyez sur une autre touche, la remise à zéro est annulée et rien n'est effacé.

La difficulté, le joueur qui commence et le score sont conservés quand vous quittez le jeu, redémarrez Logi Options+ ou redémarrez votre ordinateur.

## Questions et dépannage

**Je ne trouve pas l'action Tic-Tac-Toe dans Logi Options+.**
Vérifiez que le plugin est installé et activé dans Logi Options+. Redémarrer Logi Options+ peut aussi aider.

**Rien ne se passe quand j'appuie sur une case.**
La case est déjà prise, ou c'est au tour de l'ordinateur : attendez son coup. Si la partie est terminée, un appui sur une case en commence une nouvelle.

**Comment quitter le jeu ?**
Ouvrez le menu (maintenez une case enfoncée), puis appuyez sur **Quitter**.

**Y a-t-il une touche Retour ?**
Non. Le jeu utilise les 9 touches. Pour sortir, utilisez **Quitter** dans le menu.

**J'ai changé la difficulté et ma partie a disparu.**
C'est normal : changer la difficulté ou le joueur qui commence lance une nouvelle partie, et la partie abandonnée ne compte pas.

## Assistance

Pour signaler un problème ou proposer une amélioration, ouvrez un ticket (« issue ») sur GitHub :
<https://github.com/FredGagne35/TicTacToe/issues>

---

Tic-Tac-Toe · © 2026 FGagne · [Licence MIT](../LICENSE)
