# Taxiturne

Application Windows WPF de répartition de taxis. Préserver la connexion et l'affectation du TP2.

- Taxiturne/Model contient les entités et les contrats de persistance (Interfaces). DAL et Data gèrent SQLite via EF Core. Ouvrir un contexte par opération.
- Placer les règles métier dans Utils/Services. Injecter leurs dépendances au constructeur et les enregistrer dans App.xaml.cs.
- Les ViewModel exposent les données, notifications et commandes. Utiliser les bindings dans View. Aucune logique métier dans le code-behind.
- Nommer en français les nouveaux concepts métier. Préférer les fonctions courtes, une responsabilité par classe, les conditions explicites et les unités dans les noms.
- Sous Windows avec le SDK .NET 9, lancer `dotnet build Taxiturne.sln -c Release` puis `dotnet test Taxiturne.sln -c Release --collect:"XPlat Code Coverage"`.
- Dans Taxiturne.Tests, tester chaque service avec xUnit et isoler les dépendances via Moq. Aucune base de test. Viser 80 % de couverture métier.
- Ne jamais exposer de secrets. Une branche par fonctionnalité. Documenter les choix dans docs/JOURNAL_IA.md et faire relire et approuver chaque PR par un autre membre.

## Suivi

Utiliser Transitions pour autoriser les actions et changer l'état. Charger la course à nouveau dans la session puis enregistrer l'historique, l'état et la disponibilité en un SaveChanges. La mise à niveau SQLite doit aussi fonctionner sur une base du TP2.

## Compteur et facturation

- LecteurCompteur consomme un TextReader et une attente injectée. Utiliser StringReader et Task.CompletedTask dans les tests. Garder la culture invariante et les intervalles entre mesures valides.
- Compteur cumule les mètres et les secondes. Seule Facturation applique la grille avec decimal. Arrondir chaque ligne avant le rabais, au cent, les demies vers le haut.
- SuiviService conserve une grille par lecture. La facture JSON stockée sur la course est la référence pour les états terminée et payée. Les versions précédentes des bases sont prises en charge dans Data/MiseANiveau.cs.
- SuiviViewModel pilote la lecture hors du thread WPF. GraphiqueViewModel convertit les mesures en coordonnées. Vérifier le sélecteur, le graphique et la terminaison manuelle sous Windows.
- Les CSV du dossier exemples sont synthétiques. Lors de l’ajout des fichiers originaux, conserver leurs octets et les tester tels quels.
