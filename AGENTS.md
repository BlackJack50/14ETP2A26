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
