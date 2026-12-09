# 🐳 BikeShopManager : Docker

![Docker Compose](https://img.shields.io/badge/Docker%20Compose-2496ED?logo=docker&logoColor=white)
![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927?logo=microsoftsqlserver&logoColor=white)
![OpenBao](https://img.shields.io/badge/OpenBao-F5A800?logo=vault&logoColor=white)
![Dev Containers](https://img.shields.io/badge/Dev%20Containers-007ACC?logo=visualstudiocode&logoColor=white)

Environnement Docker Compose composé de :
 
- 🌐 un conteneur **ASP.NET Web API**
- 🗄️ un conteneur **SQL Server** (base de données)
- 🛠️ un conteneur d'**initialisation SQL** (création du schéma)
- 🔑 un conteneur **OpenBao** (gestion des secrets)
- 🎨 un conteneur **client Angular**, servi par Nginx sur le port `8080`
  
> [!NOTE]
> Projet de formation : les clés, tokens et identifiants ci-dessous ne servent qu'au développement local.

> [!IMPORTANT]
> Si vous réutilisez ce projet, initialisez votre propre instance OpenBao : les clés, le root token, le `role_id` et le `secret_id` seront différents. Mettez à jour les valeurs dans votre configuration et ne les ajoutez pas aux fichiers de documentation.

## 📑 Sommaire
 
- [🚀 Docker Compose](#-docker-compose)
- [🔐 Générer les certificats](#-générer-les-certificats)
- [🔑 OpenBao](#-openbao)
- [💻 Travailler avec un DevContainer](#-travailler-avec-un-devcontainer)
- [💾 Importer une sauvegarde du volume OpenBao (PowerShell)](#-importer-une-sauvegarde-du-volume-openbao-powershell)
- [🔧 Paramètres utilisateur VS Code](#-paramètres-utilisateur-vs-code)

## 🚀 Docker Compose
```bash
# Construire et démarrer les conteneurs
docker compose up --build -d

# Arrêter les conteneurs
docker compose down

# Lister les conteneurs en cours d'exécution
docker compose ps

# Afficher la configuration
docker compose config
```

<a id="generer-certificats"></a>

## 🔐 Générer les certificats
```bash
dotnet dev-certs https -ep ./certs/aspnetapp.pfx -p <Password>
dotnet dev-certs https --trust
```

## 🔑 OpenBao

### 🔓 1. Initialiser et desceller (unseal)

```bash
docker compose exec bikeshopmanager-vault bao operator init
docker compose exec bikeshopmanager-vault bao operator unseal
```
`operator init` affiche 5 clés d'unseal et un root token. Relancez `operator unseal` avec une clé différente à chaque fois, jusqu'à ce que le coffre soit descellé (3 clés suffisent avec la configuration par défaut).

| Élément            | Valeur                                          |
|--------------------|-------------------------------------------------|
| Unseal Key 1       | `kV99kZi/b/kmPsm/zu6iRXzutrOeWFtnc5PtOrBegEFI`  |
| Unseal Key 2       | `GJz6OrXwceyYxRFhYZiLfv2riNaOLSwKftTBBoT8YoiJ`  |
| Unseal Key 3       | `70mBF3Rj9+frOnF06SdihkY77IvgKsPPTktgaHWC95/8`  |
| Unseal Key 4       | `YBhGsHtXJAv6vHRGYEMg+tgnUEWA1it2qxOEY23LMqeu`  |
| Unseal Key 5       | `487BomMe0hq1AxIx0davL2LbiFYjqP/y/yaooTuK4WP6`  |
| Initial Root Token | `s.gn1bj6Q3RYC073vUNCYoZatM`                    |

```bash
docker compose exec bikeshopmanager-vault bao operator unseal kV99kZi/b/kmPsm/zu6iRXzutrOeWFtnc5PtOrBegEFI
docker compose exec bikeshopmanager-vault bao operator unseal GJz6OrXwceyYxRFhYZiLfv2riNaOLSwKftTBBoT8YoiJ
docker compose exec bikeshopmanager-vault bao operator unseal 70mBF3Rj9+frOnF06SdihkY77IvgKsPPTktgaHWC95/8
```

<a id="unseal-script"></a>

#### ⚡ Script de descellement

OpenBao se rescelle à chaque redémarrage de son conteneur. Pour le desceller rapidement, le script [`unseal_vault.sh`](unseal_vault.sh), à la racine du dépôt, lance les trois commandes ci-dessus. Exécutez-le depuis la racine, sur la machine hôte et non dans un DevContainer :

```bash
./unseal_vault.sh
```

Sous Windows, utilisez Git Bash ou WSL, ou lancez `bash unseal_vault.sh`.

> [!WARNING]
> Le script contient les clés d'unseal de **cette** instance OpenBao de développement. Si les clés changent, par exemple après un nouvel `operator init` ou sur une autre instance, mettez à jour les clés dans `unseal_vault.sh`, sinon le descellement échouera.

### 🗃️ 2. Activer le moteur KV

```bash
docker compose exec -e BAO_TOKEN=s.gn1bj6Q3RYC073vUNCYoZatM bikeshopmanager-vault \
  bao secrets enable -path=secret kv-v2
```

### 📜 3. Créer la policy

La policy [`openbao/policies/bikeshopmanager-vault-read.hcl`](openbao/policies/bikeshopmanager-vault-read.hcl) donne à l'API un accès en lecture seule à ses secrets :

```bash
docker compose exec -T -e BAO_TOKEN=s.gn1bj6Q3RYC073vUNCYoZatM bikeshopmanager-vault bao policy write bikeshopmanager-vault-read - < ./openbao/policies/bikeshopmanager-vault-read.hcl
```

### 🤖 4. Configurer AppRole
```bash
docker compose exec -e BAO_TOKEN=s.gn1bj6Q3RYC073vUNCYoZatM bikeshopmanager-vault sh -c '
bao auth enable approle &&
bao write auth/approle/role/bikeshopmanager-api token_policies=bikeshopmanager-vault-read token_ttl=1h token_max_ttl=4h &&
bao read auth/approle/role/bikeshopmanager-api/role-id &&
bao write -f auth/approle/role/bikeshopmanager-api/secret-id'
```
La sortie fournit les valeurs à configurer dans la Web API :

| Clé                  | Valeur                                 |
|----------------------|----------------------------------------|
| `role_id`            | `64d20d3a-b597-f9f8-9004-45b741a18d33` |
| `secret_id`          | `a99f076b-bbda-dc84-9118-3034e83ed99e` |
| `secret_id_accessor` | `edcfb806-b604-9d3a-6ad5-e9fa9842d4d5` |
| `secret_id_num_uses` | `0`                                    |
| `secret_id_ttl`      | `0s`                                   |

## 💻 Travailler avec un DevContainer

1. Dans VS Code, lancez **Reopen in Container** (ou **Rebuild and Reopen in Container**).
2. Démarrez ensuite l'application :

```bash
dotnet watch run --project BikeShopManager.WebApi --no-launch-profile
```

## 💾 Importer une sauvegarde du volume OpenBao (PowerShell)

1. Placez le fichier de sauvegarde `bikeshopmanager-vault-data.tar.gz` dans `C:\Temp`.
2. Créez le volume puis restaurez la sauvegarde :

```powershell
docker volume create bikeshopmanager-vault-data

docker run --rm `
  -v bikeshopmanager-vault-data:/data `
  -v "C:\Temp:/backup" `
  alpine tar xzf /backup/bikeshopmanager-vault-data.tar.gz -C /data
```

## 🔧 Paramètres utilisateur VS Code

```json
{
  "dev.containers.executeInWSL": false,
  "dev.containers.mountWaylandSocket": false
}
```
