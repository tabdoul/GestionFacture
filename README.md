# Projet GestionFacture

Application de gestion de factures , développée en **C# (.NET 10)** avec une base de données **PostgreSQL**.

## Fonctionnalités Principales

### 1. API REST Complète
Une API backend robuste permettant de gérer :
- **Factures** : Création, lecture et gestion des échéances.
- **Clients & Émetteurs** : Gestion des tiers.
- **Articles & Caractéristiques** : Catalogue produits avec gestion des prix par période.

### 2. Interface de Commande (`index.html`)
Une interface web simple pour :
- Sélectionner des articles depuis le catalogue.
- Gérer un panier.
- Passer une commande qui génère automatiquement une facture en base de données.

### 3. Exécution SQL Dynamique (`commandes.html`)
Un outil pédagogique et pratique permettant de :
- Écrire des requêtes SQL brutes dans un fichier local (`wwwroot/commandes_exemple.sql`).
- Voir le résultat s'afficher **en temps réel** sur une page web.

## Technologies Utilisées

- **Backend** : ASP.NET Core Web API
- **ORM** : Entity Framework Core
- **Base de données** : PostgreSQL (Npgsql)
- **Frontend** : HTML5, JavaScript (Fetch API)

## Comment Lancer le Projet

1. Assurez-vous d'avoir une base de données PostgreSQL accessible.
2. Configurez la chaîne de connexion dans `appsettings.json`.
3. Accédez aux interfaces :
   - Commande : [http://localhost:5142/index.html](http://localhost:5142/index.html)
   - SQL Dynamique : [http://localhost:5142/commandes.html](http://localhost:5142/commandes.html)
   - Documentation API : [http://localhost:5142/swagger](http://localhost:5142/swagger) (si activé)
