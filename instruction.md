Agis en tant qu'expert en architecture logicielle .NET et crée une application de gestion des ressources humaines (HRMS) complète en utilisant ASP.NET Core (dernière version stable). Tu dois utiliser une Clean Architecture (Architecture Oignon) découpée en plusieurs projets.

Voici les spécifications détaillées que tu dois implémenter directement dans mon dossier actuel :

1. STRUCTURE DE LA SOLUTION :
- Crée une solution globale nommée `MonProjetRH.sln`.
- Crée un projet Class Library `HR.Domain` (Contient les Entités de base : Employee, LeaveRequest, SalarySlip, Contract, Department, User, Role).
- Crée un projet Class Library `HR.Infrastructure` (Contient le DbContext Entity Framework Core, les configurations Fluid API, l'implémentation de la persistance avec SQL Server).
- Crée un projet Web (MVC ou API avec Razor Pages) `HR.WebUI` pour l'interface utilisateur.
- Lie correctement les projets entre eux (WebUI -> Infrastructure -> Domain) et ajoute les packages NuGet nécessaires (Microsoft.EntityFrameworkCore.SqlServer, Tools, Design, Identity).

2. FONCTIONNALITÉS LOGICIELLES À IMPLÉMENTER (CODE COMPLET) :
- MODULE CORE HR : CRUD complet pour la gestion des employés (Nom, prénom, email, poste, date d'embauche, département) avec validation des données.
- MODULE CONGÉS : Système de demande de congés (Date de début, fin, motif, statut : En attente, Approuvé, Rejeté) et logique pour qu'un manager puisse valider ou refuser.
- MODULE PAIE : Modèle pour les bulletins de salaire (Salaire de base, primes, retenues, salaire net, mois/année) avec génération d'un récapitulatif textuel ou HTML.
- SÉCURITÉ : Configure ASP.NET Core Identity pour gérer au moins deux rôles : "Admin/RH" (accès total) et "Employé" (accès restreint à ses propres données et demandes de congés).

3. EXÉCUTION DU TRAVAIL :
- Génère l'intégralité du code source (ne mets pas de commentaires de type "// À implémenter plus tard", écris tout le code nécessaire).
- Configure le fichier `appsettings.json` avec une chaîne de connexion locale standard pour SQL Server.
- Crée la migration initiale Entity Framework (`InitialCreate`).
- Une fois toutes les classes créées, exécute `dotnet build` pour t'assurer que l'application compile parfaitement sans aucune erreur.

Commence dès maintenant à créer l'arborescence et à générer le code.