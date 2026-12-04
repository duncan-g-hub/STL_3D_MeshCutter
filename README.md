# MeshCutter

## Objectif

Application Windows (WPF, C# / .NET 10) qui charge un fichier STL et le découpe avec des plans alignés sur les axes, pour obtenir des pièces qui tiennent dans le volume d'impression d'une imprimante 3D.

Chaque coupe donne deux pièces aux sections fermées (donc imprimables), ouvertes chacune dans leur propre fenêtre, et l'historique de filiation des pièces peut être exporté en CSV.

Le projet inclut :
 
- une application WPF en MVVM (`MeshCutter.App`) ;
- une bibliothèque de géométrie et de découpe, indépendante de l'interface (`MeshCutter.Core`) ;
- plus de 330 tests automatisés (`MeshCutter.Tests`).

> Projet personnel d'apprentissage : je viens du bureau des méthodes et je me forme au développement C#. Le code, les tests et les choix de conception sont documentés ci-dessous.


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


## Captures d'écran

![Fenêtre principale avec le plan de coupe](docs/images/fenetre-principale.png)
![Pièces obtenues après une coupe](docs/images/pieces-decoupees.png)
![Export CSV de l'historique](docs/images/export-csv.png)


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
 
Pour obtenir un `.exe` qui se lance sans installer .NET (Windows 64 bits) :
 
```bash
dotnet publish MeshCutter.App -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```
 
L'exécutable est créé dans le dossier `MeshCutter.App/bin/Release/net10.0-windows/win-x64/publish/`. Il suffit de le copier où l'on veut et de le lancer.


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
 
```text
STL_3D_MeshCutter/
├── MeshCutter.slnx
├── MeshCutter.Core/                 Logique métier (sans WPF)
│   ├── AngleValidator.cs            Validation de l'angle de rotation
│   ├── Axis.cs                      Axes X, Y, Z
│   ├── CutPlanner.cs                Nombre de pièces par axe (indicatif)
│   ├── Margins.cs                   Marges de l'imprimante
│   ├── MeshInfo.cs                  Dimensions, triangles, volume d'un maillage
│   ├── MeshLoader.cs                Chargement des fichiers STL
│   ├── MeshSlicer.cs                Découpe par un plan et fermeture des sections
│   ├── MoveMesh.cs                  Centrage et rotation du maillage
│   ├── PieceHistory.cs              Historique de filiation des pièces
│   ├── PlanarHoleFillerCopy.cs      Fermeture des sections (adaptée de geometry3Sharp)
│   ├── PrintVolume.cs               Volume d'impression
│   ├── Settings.cs                  Paramètres (épaisseur minimale, marge du plan)
│   ├── SlicerValidator.cs           Contrôles avant découpe
│   ├── SliceSide.cs                 Côté d'une coupe (Bottom / Top)
│   ├── SlicingPlan.cs               Plan de coupe affiché dans la vue 3D
│   ├── SpaceValidator.cs            Validation des réglages d'imprimante
│   └── UtilVolumeBox.cs
├── MeshCutter.App/                  Application WPF (MVVM)
│   ├── assets/                      Logo et icône (MeshCutter.ico)
│   ├── Services/                    Dialogues de fichiers, ouverture des fenêtres
│   ├── ViewModels/                  BaseViewModel, FileViewModel, PieceViewModel
│   │   └── Interfaces/              IFileDialogService, IPieceWindowService
│   ├── App.xaml / App.xaml.cs       Démarrage de l'application
│   ├── MainWindow.xaml / .xaml.cs   Fenêtre principale (aussi utilisée pour chaque pièce)
│   ├── Converter.cs                 Conversion du maillage pour l'affichage (ombrage plat)
│   ├── CsvHistoryFormatter.cs       Export CSV de l'historique
│   ├── AngleErrorFormatter.cs       Messages d'erreur (angle)
│   ├── AxisFormatter.cs             Libellés des axes
│   ├── SlicerErrorFormatter.cs      Messages d'erreur (découpe)
│   └── SpaceErrorFormatter.cs       Messages d'erreur (imprimante)
├── MeshCutter.Tests/                Tests xUnit
│   ├── Fakes/                       Faux services (dialogues, fenêtres)
│   ├── FileViewModelTests/          Découpe, historique, placement, rotation, plan de coupe, titre
│   ├── PieceViewModelTests/         Sauvegarde STL, historique, plan de coupe, titre
│   ├── FormatterTests/              Messages d'erreur, libellés des axes, CSV
│   └── ...                          Tests du Core (découpe, validations, historique, plan de coupe,
│                                    volume, déplacement du maillage) et du Converter
├── samples/                         Fichiers STL de référence (cube 50 mm, pièce en L, cas particuliers)
├── docs/images/                     Captures d'écran du README
├── LICENSE
└── README.md
```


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

Ce projet est distribué sous licence MIT. Voir le fichier [LICENSE](LICENSE).

 
## Contact
 
Pour toute question :  
Duncan GAURAT - duncan.dev@outlook.fr