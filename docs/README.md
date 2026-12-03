# MeshCutter

## Objectif

Application Windows (WPF, C# / .NET 10) qui charge un fichier STL et le découpe avec des plans alignés sur les axes, pour obtenir des pièces qui tiennent dans le volume d'impression d'une imprimante 3D.

Le projet inclut : (courte liste à ecrire)
Chaque coupe donne deux pièces aux sections fermées (donc imprimables), ouvertes chacune dans leur propre fenêtre, et l'historique de filiation des pièces peut être exporté en CSV.

> Projet personnel d'apprentissage : je viens du bureau des méthodes et je me forme au développement C#. Le code, les tests et les choix de conception sont documentés ci-dessous.

## Captures d'écran

![Fenêtre principale avec le plan de coupe](docs/images/fenetre-principale.png)
![Pièces obtenues après une coupe](docs/images/pieces-decoupees.png)
![Export CSV de l'historique](docs/images/export-csv.png)

## Fonctionnalités

- **Import STL** (ASCII ou binaire).
- **affichage 3D** (rotation, zoom).
- **Informations sur la pièce** : dimensions, nombre de triangles, volume (arrondis à 2 décimales).
- **Volume d'impression et marges** : saisie des dimensions de l'imprimante et des marges ; l'application indique, pour chaque axe, le nombre de pièces à prévoir (à titre indicatif).
- **Rotation du modèle** : choix de l'axe (X, Y ou Z) et saisie de l'angle de rotation, en degrés. Elle sert à orienter la pièce avant la coupe : les plans de coupe étant alignés sur les axes, c'est la rotation qui permet de couper selon une autre direction. Les rotations successives se cumulent. Le modèle est replacé sur le plateau après la rotation, et le plan de coupe suit.
- **Découpe par un plan aligné sur un axe (X, Y ou Z)** : choix de l'axe et de la position. Le plan de coupe s'affiche en transparence dans la vue 3D et se met à jour en direct.
- **Sections fermées** : la face de coupe est reconstruite pour que chaque pièce reste un maillage fermé.
- **Contrôles avant découpe** : un maillage ouvert est refusé, de même qu'une position non numérique, hors de la pièce ou trop proche d'un bord (moins de 0,5 mm).
- **Une fenêtre par pièce** : chaque pièce découpée s'ouvre dans sa propre fenêtre, dont le titre donne le fichier d'origine, l'identifiant de la pièce et son parent (par exemple « MeshCutter - cube 50mm - P2 : Bottom Slice of P1 »). Une pièce peut être recoupée.
- **Export STL** de chaque pièce, avec un nom de fichier proposé automatiquement.
- **Historique de filiation** : export CSV de l'historique de toutes les pièces (identifiant, parent, nom, dimensions, triangles, volume).

## Installation et lancement

Prérequis : Windows et le [SDK .NET 10](https://dotnet.microsoft.com/download).

```bash
git clone https://github.com/duncan-g-hub/STL_3D_MeshCutter.git
cd STL_3D_MeshCutter

dotnet build
dotnet run --project MeshCutter.App
dotnet test
```

### Générer un exécutable autonome (.exe)

(à gérer et ecrire)


## Utilisation

1. **Ouvrir** un fichier STL.
2. Renseigner la taille de l'imprimante et les marges pour voir le nombre de pièces à prévoir.
3. Si besoin, **orienter le modèle** : choisir l'axe de rotation, saisir l'angle et cliquer sur **Appliquer**.
4. Choisir l'**axe** et la **position** de coupe : le plan apparaît en rouge dans la vue 3D.
5. Lancer la **découpe** : deux fenêtres s'ouvrent, une pour la pièce du dessous (« Bottom ») et une pour celle du dessus (« Top »).
6. **Sauvegarder** une pièce en STL, la recouper, et/ou **exporter l'historique** en CSV.

## Architecture

La solution contient trois projets :

| Projet | Rôle |
|---|---|
| `MeshCutter.Core` | Logique sans interface : chargement STL, découpe, fermeture des sections, validations, plan de coupe, historique. Ne dépend pas de WPF. |
| `MeshCutter.App` | Application WPF en MVVM : ViewModels, services (fenêtres, dialogues de fichiers), conversion du maillage pour l'affichage, formatage des messages et du CSV. |
| `MeshCutter.Tests` | Tests xUnit (plus de 330) sur le Core et sur les ViewModels. |

Choix de conception :

- **MVVM** avec CommunityToolkit.Mvvm (`[ObservableProperty]`, `[RelayCommand]`).
- **Services injectés par interface** (`IFileDialogService`, `IPieceWindowService`) : les ViewModels sont testés avec des faux, sans ouvrir de fenêtre ni de dialogue.
- **Le Core renvoie des données**, l'App les met en forme (textes en français uniquement dans l'App).
- **Culture invariante** pour le CSV : le fichier est identique quelle que soit la machine.
- **Rendu en ombrage plat** : chaque triangle porte sa propre normale, pour des arêtes nettes.

## Tests

```bash
dotnet test
```

Les tests couvrent la découpe (volumes, aires, sections fermées), les validations, l'historique, le CSV, le plan de coupe, le titre des fenêtres et la conversion pour l'affichage. Les valeurs attendues sont calculées à la main à partir d'échantillons de référence (cube de 50 mm, pièce en L), et non reprises du code testé.


## Structure du projet 
(à ecrire)


## Limites connues et suite

- Pas de réparation d'un maillage ouvert (le fichier est refusé).
- La découpe est exécutée sur le thread de l'interface : elle peut figer la fenêtre sur de gros modèles. Passage en asynchrone avec progression et annulation prévu.
- Prévu aussi : poignée 3D pour placer le plan, connecteurs entre pièces, choix ASCII/binaire à la sauvegarde, vue arborescente de l'historique.

## Dépendances et crédits

| Bibliothèque | Usage | Licence |
|---|---|---|
| [geometry3Sharp](https://github.com/gradientspace/geometry3Sharp) | Maillages, découpe par plan | Boost Software License 1.0 |
| [HelixToolkit.Wpf](https://github.com/helix-toolkit/helix-toolkit) | Affichage 3D | MIT |
| [CommunityToolkit.Mvvm](https://github.com/CommunityToolkit/dotnet) | MVVM | MIT |
| [xUnit](https://xunit.net) | Tests | Apache 2.0 |

La classe `PlanarHoleFillerCopy` est adaptée de `PlanarHoleFiller` de geometry3Sharp (Boost Software License 1.0), avec des corrections pour fiabiliser la fermeture des sections.

geometry3Sharp n'est plus maintenue par son auteur ; des forks existent.

## Licence

*À compléter : voir le choix de licence du projet.*


---
 
## Contact
 
Pour toute question :  
Duncan GAURAT - duncan.dev@outlook.fr