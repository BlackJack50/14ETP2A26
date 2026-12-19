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

## Suivre une course

1. Avec le compte répartiteur, ouvrir **Suivi et facturation**. Sélectionner Sophie Caron, départ de l’aéroport, déjà affectée à Isabelle Fortin.
2. Cliquer sur **Partir vers le client**, puis **Client à bord** et ouvrir le CSV du compteur. Le tarif courant affiche le total estimé, suppléments, rabais et minimum inclus.
3. Laisser le fichier se terminer ou choisir **Terminer la course**. Consulter les lignes et l’historique avant de cliquer sur **Encaisser**. Le chauffeur est disponible dès la fin de la course.
4. Pour une autre demande, utiliser **Affectation** et choisir un véhicule compatible. Les demandes encore libres peuvent aussi être annulées depuis le suivi.

Les fichiers sous `exemples/` sont des simulations locales. Les totaux attendus sont de 50,51 $ pour Sophie, 46,25 $ pour Martin, 8,00 $ pour Louise et 23,25 $ pour Antoine. Utiliser une Familiale pour Martin, un véhicule Adapté pour Louise et une Berline qui accepte les animaux pour Antoine. Le fichier invalide doit laisser le chauffeur en route.

## Configuration

Les chemins par défaut de la base et du journal sont définis dans `Taxiturne/App.config`. La configuration est intégrée au binaire. Pour personnaliser les chemins, mettre une copie nommée `App.config` à côté de l’exécutable. Le dossier par défaut est `%APPDATA%\Taxiturne`. Au premier lancement sur une base TP2, l’application ajoute la grille et les données du suivi, convertit les mots de passe existants et date le premier état connu au moment de la mise à niveau. Une course interrompue peut être terminée sur le dernier relevé sauvegardé.

Le rapport de couverture distingue l’ensemble de l’application et les services avec le modèle hors DAL. Consulter le [journal d’utilisation de l’IA](docs/JOURNAL_IA.md) avant la revue.
