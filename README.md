# TodoApi — ASP.NET Core 10 + MongoDB + JWT + Docker

## Description
API REST sécurisée avec gestion des rôles admin/user.
Réalisée dans le cadre du TD .NET — ESP DIC3 2025/2026.

**Technologies :**
- ASP.NET Core 10
- MongoDB 7
- JWT Authentication
- ASP.NET Core Identity
- Docker + Docker Compose

---

## Prérequis
- Docker Desktop installé et démarré
- Git installé
- Mongodb installé et demarré
- Postman 

---

## Installation et lancement

### 1. Cloner le dépôt
```bash
git clone https://github.com/VOTRE-USERNAME/TodoApi.git
cd TodoApi
```

### 2. Lancer l'application
```bash
docker-compose up --build
```

### 3. Accéder à l'API
```
http://localhost:8080
```

---

## Compte admin par défaut
| Champ | Valeur |
|-------|--------|
| Username | admin |
| Password | Admin@123 |

---

## Endpoints

| Méthode | Route | Accès | Description |
|---------|-------|-------|-------------|
| POST | /api/auth/register | Public | Créer un compte |
| POST | /api/auth/login | Public | Se connecter |
| GET | /api/todos | Authentifié | Lire tous les todos |
| GET | /api/todos/{id} | Authentifié | Lire un todo |
| POST | /api/todos | Admin | Créer un todo |
| PUT | /api/todos/{id} | Admin | Modifier un todo |
| DELETE | /api/todos/{id} | Admin | Supprimer un todo |

---

## Tests avec Postman

### Étape 1 — Login
```
POST http://localhost:8080/api/auth/login
Content-Type: application/json

{
  "username": "admin",
  "password": "Admin@123"
}
```
Copiez le token reçu.

### Étape 2 — Utiliser le token
Dans Postman, ajoutez dans Headers :
```
Authorization: Bearer VOTRE_TOKEN
```

### Étape 3 — Créer un Todo
```
POST http://localhost:8080/api/todos
Authorization: Bearer VOTRE_TOKEN
Content-Type: application/json

{
  "name": "Mon premier todo",
  "isComplete": false
}
```

---

## Sécurité
- Seul un utilisateur avec le rôle **admin** peut créer, modifier ou supprimer des todos
- Tous les utilisateurs **authentifiés** peuvent lire les todos
- Les requêtes sans token retournent **401 Unauthorized**
- Les requêtes avec un token sans le bon rôle retournent **403 Forbidden**
- Les tokens JWT ont une durée de validité de **120 heures**

---

## Structure du projet
```
TodoApi/
├── Controllers/
│   ├── AuthController.cs
│   └── TodosController.cs
├── Models/
│   ├── Todo.cs
│   ├── ApplicationUser.cs
│   └── ApplicationRole.cs
├── Services/
│   └── TodoService.cs
├── Settings/
│   └── MongoDbSettings.cs
├── appsettings.json
├── Program.cs
├── Dockerfile
└── docker-compose.yml
```


## Tester avec curl
\```bash
# 1. Login
curl -X POST http://localhost:8080/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"username":"admin","password":"Admin@123"}'

# 2. Utiliser le token reçu
curl http://localhost:8080/api/todos \
  -H "Authorization: Bearer VOTRE_TOKEN ( le token obtenu )"
\```
---
 
Chargé de cours : E. H. Ousmane Diallo