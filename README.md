# 🎮 Gueux VS Mafia

**Un jeu de cartes roguelike développé avec Unity 6**

[![Jouer sur itch.io](https://img.shields.io/badge/itch.io-FA5C5C?style=for-the-badge&logo=itch.io&logoColor=white)](https://spades74.itch.io/gueux-vs-mafieux)

---

## 📋 Table des matières

- [À propos](#à-propos)
- [Architecture](#architecture)
- [Scripts principaux](#scripts-principaux)
- [Patterns utilisés](#patterns-utilisés)
- [Technologies](#technologies)

---

## 🎯 À propos

**Gueux VS Mafia** est un jeu de cartes roguelike où vous combattez la mafia en utilisant des cartes de combat stratégiques. Le jeu propose un système de vagues progressives, des succès à débloquer, et une collection de cartes à compléter.

### Fonctionnalités

- 🃏 **26 cartes** uniques à collectionner
- 🏆 **7 succès** à débloquer
- 🌊 **Système de vagues** avec scaling de difficulté
- 🎨 **UI moderne** avec animations et effets
- 💾 **Sauvegarde persistante** (PlayerPrefs)
- 🔊 **Système audio** complet
- 📱 **Responsive design** pour toutes résolutions

---

## 🏗️ Architecture

Le projet suit une **architecture MVC stricte** avec séparation claire des responsabilités :

```
Scripts/
├── Core/                    # Managers singletons
│   ├── GameManager         # Gestion globale du jeu
│   ├── AchievementManager  # Système de succès
│   ├── SceneLoader         # Chargement de scènes
│   └── AudioManager        # Gestion audio
│
├── UI/                     # Interface utilisateur
│   ├── PauseMenu/         # Menu pause (MVC)
│   ├── Victory/           # Écran victoire
│   ├── Defeat/            # Écran défaite
│   ├── Achievements/      # Menu succès
│   └── CardCollection/    # Collection de cartes
│
├── Player/                 # Joueur (MVC)
│   ├── Controller/        # Logique joueur
│   ├── Model/             # Données joueur
│   └── View/              # Affichage joueur
│
├── Enemy/                  # Ennemis (MVC)
│   ├── Controller/        # Logique ennemis
│   ├── Model/             # Données ennemis
│   └── View/              # Affichage ennemis
│
└── Wave/                   # Système de vagues (MVC)
    ├── Controller/        # Gestion des vagues
    ├── Model/             # Données des vagues
    └── View/              # Affichage UI vagues
```

---

## 🌟 Scripts principaux

Voici **10 scripts importants** du projet :

### 1. 🎮 **SceneLoader.cs** (`Core/`)
**Gestionnaire de chargement de scènes**

### 2. 🏆 **AchievementManager.cs** (`Core/`)
**Système de succès complet avec notifications**

### 3. ⏸️ **PauseMenuView.cs** (`UI/PauseMenu/View/`)
**Menu pause avec architecture MVC**

### 4. 🌊 **WaveController.cs** (`Wave/Controller/`)
**Système de vagues avec scaling de difficulté**

### 5. 👾 **EnemyController.cs** (`Enemy/Controller/`)
**Contrôleur d'ennemis avec détection boss one-shot**

### 6. 👤 **PlayerController.cs** (`Player/Controller/`)
**Contrôleur joueur avec système de vie**

### 7. 🎴 **CardCollectionController.cs** (`UI/CardCollection/Controller/`)
**Gestion de la collection de cartes avec persistance**

### 8. 📢 **AchievementNotification.cs** (`UI/Achievements/Components/`)
**Notification avec animations**

### 9. 🎚️ **OptionsMenuController.cs** (`UI/Options/Controller/`)
**Menu options complet avec sauvegarde**

### 10. 🎯 **VictoryScreenView.cs** & **DefeatScreenView.cs** (`UI/`)
**Écrans de fin avec pause automatique**

---

## 🎨 Patterns utilisés

### MVC (Model-View-Controller)
Tous les systèmes complexes suivent MVC :
- **Model** : Données + logique métier
- **View** : Affichage + input utilisateur
- **Controller** : Fait le lien, gère les events

**Exemple (PauseMenu)** :
```
PauseMenuModel.cs   → Time.timeScale, état pause
PauseMenuView.cs    → UI, Input, CanvasGroup
PauseMenuController → Actions (Options, Quit, etc.)
```

### Singleton Pattern
Managers globaux persistants :
```csharp
public static GameManager Instance { get; }
public static SceneLoader Instance { get; }
public static AchievementManager Instance { get; }
```

### Event-Driven Architecture
Communication découplée via events :
```csharp
public static event Action EOnPlayerDeath;
public static event Action EOnPlayerVictory;
public static event Action<string, string, Sprite> OnAchievementUnlocked;
```

### Observer Pattern
Views s'abonnent aux Models :
```csharp
model.OnHealthChanged += UpdateHealthBar;
model.OnDeath += ShowDefeatScreen;
```

---

## 🛠️ Technologies

- **Unity 6** (2025)
- **URP 2D** (Rendering pipeline)
- **PlayerPrefs** (Sauvegarde)
- **ScriptableObjects** (Configuration)

---

## 🎮 Jouer

### En ligne
👉 **[Jouer sur itch.io](https://spades74.itch.io/gueux-vs-mafieux)**

### Contrôles
- **Drag & Drop** : Utiliser une carte
- **Escape** : Menu pause
- **Clic boutons** : Navigation menus

---

## 📜 Standards de code

### Règles strictes
- ✅ **Architecture MVC** pour tout système complexe
- ✅ **Pas de champs publics** (SerializeField privés)
- ✅ **Regions** pour organiser le code
- ✅ **Commentaires** sans emoji (code professionnel)
- ✅ **Namespace** pour chaque dossier
- ✅ **Events** pour communication découplée

### Exemple de structure
```csharp
namespace UI.PauseMenu.View
{
    public class PauseMenuView : MonoBehaviour
    {
        #region Serialized Fields
        [SerializeField] private CanvasGroup canvasGroup;
        #endregion

        #region Private Fields
        private PauseMenuModel model;
        #endregion

        #region Unity Lifecycle
        private void Awake() { }
        #endregion

        #region Public API
        public void Show() { }
        #endregion
    }
}
```

---

## 🏆 Succès disponibles

| ID | Nom | Description |
|---|---|---|
| `noob` | Noob | Faire sa première mort |
| `iron_iv` | Iron IV | Mourir 5 fois |
| `one_punch_gueux` | One Punch Gueux | One-shot un boss |
| `rapace_prime` | Rapace Prime | Débloquer toutes les cartes |
| `ben` | Ben | Débloquer Benjamin le singe codeur |
| `fusion` | Fuuuuuuuuuuusion ! | Fusionner Polish et Cow |
| `developpeurs` | Développeurs ! | Konami Code dans le menu |

---

## 📈 Statistiques

- **26 cartes** jouables
- **7 succès** à débloquer
- **5 vagues** par run
- **2 types** d'ennemis (Normal/Boss)
- **100% responsive** (toutes résolutions)

---

## 📄 License

Tous droits réservés © 2025


**Feedback prof**
Dans l’ensemble, le projet répond bien aux attentes fixées. L’architecture MVC est très bien comprise et correctement intégrée, notamment sur les systèmes Player, Enemy et Wave. Les principes sont respectés de manière cohérente et rigoureuse, et il y a peu de remarques à formuler sur cet aspect, qui constitue un réel point fort du projet.

Le principal point d’amélioration concerne les feedbacks visuels et la direction artistique. Comparé aux autres projets, ces éléments restent en retrait et auraient mérité davantage d’attention et de travail afin d’enrichir l’expérience utilisateur et renforcer l’identité du jeu.

Malgré cela, le projet remplit les objectifs attendus et démontre une bonne maîtrise des notions centrales abordées durant le cours.

