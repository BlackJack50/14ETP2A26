# Taxiturne · Répartition de taxis

[![Taxiturne](https://github.com/BlackJack50/14ETP2A26/actions/workflows/taxiturne.yml/badge.svg)](https://github.com/BlackJack50/14ETP2A26/actions/workflows/taxiturne.yml)

Eugénio Georges Junior et Justin Coulombe

## Lancement

Sur Windows x64, télécharger Taxiturne.exe depuis la release TP3-V* et le lancer. Pour travailler depuis les sources, installer le SDK .NET 9 puis exécuter depuis la racine du dépôt :

```powershell
dotnet build Taxiturne.sln -c Release
dotnet test Taxiturne.sln -c Release --collect:"XPlat Code Coverage"
dotnet run --project Taxiturne/Taxiturne.csproj
```

Utiliser le compte répartiteur mtremblay ou administrateur hsarrazin avec les identifiants de l'annexe 6. SQLite est initialisée au premier démarrage.

## Publication

Après revue et validation sur main, pousser un tag de version unique, par exemple `git tag TP3-V1.0.0` puis `git push origin TP3-V1.0.0`. Le pipeline publie le binaire autonome pour Windows x64.
