# MathUtilsLib

Bibliothèque de méthodes utilitaires mathématiques développée en **C#**, avec un menu interactif en console pour tester chaque fonctionnalité.

---

## Fonctionnalités

| Méthode | Description | Algorithme |
|---|---|---|
| `Factorielle(int n)` | Calcule n! | Récursif |
| `EstPremier(int n)` | Vérifie si n est un nombre premier | Boucle jusqu'à √n |
| `PGCD(int a, int b)` | Calcule le Plus Grand Commun Diviseur | Algorithme d'Euclide (itératif) |
| `Fibonacci(int n)` | Génère les n premiers termes de la suite | Itératif |

---

## Prérequis

- [.NET 10.0 SDK](https://dotnet.microsoft.com/download) ou version supérieure
- Windows / Linux / macOS

Vérifier l'installation :
```bash
dotnet --version
```

---

## Installation & Lancement

```bash
# 1. Cloner le dépôt
git clone https://github.com/votre-utilisateur/MathUtilsLib.git

# 2. Aller dans le dossier
cd MathUtilsLib

# 3. Lancer le projet
dotnet run
```

---

## Utilisation

Au lancement, un menu s'affiche :

```
╔══════════════════════════════════╗
║    Bibliothèque Mathématique      ║
╠══════════════════════════════════╣
║  1. Factorielle                   ║
║  2. Nombre premier                ║
║  3. PGCD                          ║
║  4. Suite de Fibonacci            ║
║  0. Quitter                       ║
╚══════════════════════════════════╝
```

Saisir le numéro correspondant à la méthode souhaitée, puis entrer les valeurs demandées.

### Exemples de résultats

```
# Factorielle
Entrez n : 10
10! = 3628800

# Nombre premier
Entrez n : 97
97 est PREMIER.

# PGCD
Entrez a : 252
Entrez b : 105
PGCD(252, 105) = 21

# Fibonacci
Nombre de termes : 8
Suite : 0, 1, 1, 2, 3, 5, 8, 13
```

---

## Structure du projet

```
MathUtilsLib/
├── Program.cs          # Code source principal (méthodes + menu)
├── MathUtilsLib.csproj # Fichier de configuration du projet .NET
├── .gitignore          # Exclut bin/ et obj/ du dépôt
└── README.md           # Ce fichier
```

---

## Détails d'implémentation

### Factorielle — récursive
```
n! = n × (n-1)!    avec    0! = 1! = 1
```
Utilise `BigInteger` pour supporter de très grands entiers (au-delà de `long`).

### EstPremier — boucle optimisée O(√n)
On ne teste que les diviseurs impairs jusqu'à √n, ce qui divise par 2 le nombre d'itérations.

### PGCD — algorithme d'Euclide
```
PGCD(a, b) = PGCD(b, a mod b)    jusqu'à    b = 0
```

### Fibonacci — itératif
```
F(0) = 0,  F(1) = 1,  F(n) = F(n-1) + F(n-2)
```
Approche itérative choisie pour sa complexité O(n), plus efficace que la version récursive naïve O(2ⁿ).

---

## Auteur

**Prosper** — projet réalisé dans le cadre d'un exercice C#.
