# Journal d'utilisation de l'IA

## Préparation

Justin a demandé à ChatGPT de lire l'énoncé, puis de préparer les fonctionnalités et les PR dans le dépôt existant. L'agent a examiné la branche main du TP2. Choix proposé pour la revue de l'équipe : conserver WPF, SQLite, les services, xUnit et Moq et ajouter une validation Windows sur chaque PR. Le dépôt conserve le nom du TP2 à la demande de Justin.

Les observations de l'agent sont consignées au fil du développement. Les décisions de revue humaine appartiennent aux membres de l'équipe.

## Récit 3 · Suivi

**Demande résumée.** Reprendre l’affectation du TP2 et appliquer les transitions de l’annexe 1. ChatGPT avec Codex a lu les services via le connecteur GitHub. La proposition conserve la session EF Core et la validation des véhicules. Elle remplace la méthode générique de mise à jour d’une course par une lecture de suivi et des commandes précises. La disponibilité, le statut et l’historique sont enregistrés ensemble. Les tests vérifient les 64 paires d’états et la réaffectation possible avant le paiement.

## Récit 4 · Compteur

**Demande résumée.** Intégrer le CSV au parcours du répartiteur et actualiser le graphique à chaque mesure. L’agent a retenu la lecture asynchrone et la temporisation injectée. Les tests utilisent du texte en mémoire et une attente instantanée. Le calcul de la durée utilise l’écart entre deux temps valides. Les cinq fichiers disponibles ici ont été créés par l’agent pour simuler les cas de l’annexe. Il reste à intégrer les originaux du cours.

## Récit 5 · Facturation

**Demande résumée.** Reproduire les quatre totaux, conserver le détail et verrouiller la course encaissée. L’agent a séparé l’accumulation des mesures de l’application des tarifs. Une seule grille est lue par course. Le service conserve la dernière facture calculée et la réutilise pour la consultation. Le recalcul depuis les tarifs courants a été écarté pour préserver les montants historiques.

## Erreurs détectées par l’agent

1. **Mode au démarrage.** À la relecture du constructeur de Compteur, le mode prenait la première valeur de l’énumération, même à vitesse nulle. Le constructeur examine désormais la mesure initiale, sans facturer d’intervalle. Un test vérifie aussi le passage de zéro à dix secondes d’attente. [Correction et test](https://github.com/BlackJack50/14ETP2A26/commit/3f8c37581173f0cf1ed0469d014b5cf62c5b7b5c).
2. **Premier relevé en arrêt.** Le test Moq de simulation a échoué. Le journal ne contenait que l’arrêt et le changement direct depuis « en route » aurait été refusé en persistance. Chaque changement est maintenant sauvegardé et journalisé dans l’ordre. [Correction du service](https://github.com/BlackJack50/14ETP2A26/commit/a267ec6649bce90dc323865f15bc8b11feb77145).
3. **Connexion refusée avant l’appel au service.** La revue de ConnectUserViewModel a montré qu’un champ vide interrompait la commande avant l’avertissement de l’authentification. Le chemin de validation écrit désormais un avertissement sans exposer les identifiants. [Correction de la validation](https://github.com/BlackJack50/14ETP2A26/commit/2f8fc4ca11e458bdef1776b95c00a992831f42ec).

## Bilan technique préparé par l’agent pour la revue de l’équipe

L’IA a permis de repartir des contrats du TP2 et de vérifier chaque règle de l’annexe indépendamment de la fenêtre WPF. Le plus grand gain a été de transformer des exemples de facture en assertions sur les lignes intermédiaires. Une différence d’un cent est plus facile à expliquer quand le test distingue le sous-total, le rabais et l’ajustement. La simulation sans attente a aussi rendu possible la vérification de l’arrêt manuel et des lignes ignorées à chaque modification.

Deux difficultés ressortent. D’abord, plusieurs composants peuvent appliquer correctement leurs propres règles et se contredire lorsqu’ils communiquent. Le premier relevé en arrêt en est un exemple. L’objet en mémoire contenait le bon historique, mais le journal omettait un événement et la validation en base aurait refusé le saut. Ensuite, un résultat exact sur des données reconstituées laisse ouverte la question du format des enregistrements du professeur. Les fichiers originaux et l’interface sous Windows sont donc des étapes de validation importantes.

Pour un prochain sprint, il serait préférable de disposer des fichiers réels et de vérifier l’accès en écriture à GitHub dès le départ. Une première PR très courte permettrait de valider le pipeline sur Windows. La lecture croisée des PR pourrait ensuite se concentrer sur les règles de calcul, les cas limites et les choix d’interface. Les membres de l’équipe doivent encore apporter leur propre bilan et consigner les modifications issues de leur revue. Aucun avis humain ni résultat GitHub Actions n’est présumé ici.
