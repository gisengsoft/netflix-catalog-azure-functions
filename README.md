# Gerenciador de Catálogos da Netflix — Azure Functions + Cosmos DB

Projeto do desafio da **DIO** — *"Criando um Gerenciador de Catálogos da Netflix com Azure Functions e Banco de Dados"* — da trilha **Microsoft Certification Challenge #2 (AZ-204)**. GILSON INACIO DA SILVA

Uma API **serverless** feita com **Azure Functions (.NET 8, modelo isolated worker)** que gerencia um catálogo de filmes, salvando imagens no **Azure Blob Storage** e os dados no **Azure Cosmos DB**.

```
Cliente HTTP
     │
     ▼
Azure Functions (.NET 8 isolated)
     ├── UploadImagem   → Azure Blob Storage (container "imagens")
     ├── SalvarFilme    → Azure Cosmos DB (NetflixDB/filmes)
     ├── FiltrarFilmes  ← Azure Cosmos DB (por categoria)
     └── ListarFilmes   ← Azure Cosmos DB (todos)
```

---

## 🧱 Tecnologias

- **.NET 8** + **Azure Functions v4** (modelo **isolated worker**)
- **Azure Cosmos DB** (API NoSQL) — banco dos filmes
- **Azure Blob Storage** — imagens (capas)
- **Azure CLI** — criação da infraestrutura

---

## 🔌 As 4 Functions (uma por etapa do laboratório)

| # | Function | Método | Rota | O que faz |
|---|----------|--------|------|-----------|
| 1 | `UploadImagem` | POST | `/api/filmes/imagem/{nomeArquivo}` | Salva um arquivo no Blob Storage |
| 2 | `SalvarFilme` | POST | `/api/filmes` | Grava um filme no Cosmos DB |
| 3 | `FiltrarFilmes` | GET | `/api/filmes/categoria/{categoria}` | Filtra filmes por categoria |
| 4 | `ListarFilmes` | GET | `/api/filmes` | Lista todos os filmes |

> As bindings de Cosmos DB usam `CreateIfNotExists = true`: o banco **NetflixDB** e o container **filmes** (partição `/id`) são criados automaticamente na primeira gravação.

### Exemplo de filme (JSON)

```json
{
  "titulo": "Matrix",
  "ano": 1999,
  "categoria": "Acao",
  "sinopse": "Um hacker descobre a verdade sobre a realidade."
}
```

---

## 📁 Estrutura do projeto

```
netflix-catalog-azure-functions/
├── NetflixCatalog.csproj
├── Program.cs                     # Ponto de entrada (isolated worker)
├── host.json                      # Config do host (routePrefix = api)
├── local.settings.json.example    # Modelo das variáveis locais (copie p/ local.settings.json)
├── README.md
├── GUIA-DEPLOY.md                 # Passo a passo completo
├── testes.http                    # Testes dos endpoints
├── .gitignore
├── Models/
│   └── Filme.cs
├── Functions/
│   ├── UploadImagemFunction.cs
│   ├── SalvarFilmeFunction.cs
│   ├── FiltrarFilmesFunction.cs
│   └── ListarFilmesFunction.cs
└── infra/
    └── criar-infraestrutura.sh    # Cria toda a infra no Azure (Azure CLI)
```

---

## ▶️ Rodando localmente

Pré-requisitos:
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Azure Functions Core Tools v4](https://learn.microsoft.com/azure/azure-functions/functions-run-local)
- [Azurite](https://learn.microsoft.com/azure/storage/common/storage-use-azurite) (emulador de Storage local) — para o upload de imagem
- Um **Cosmos DB** (pode ser o emulador ou uma conta no Azure) para as functions de banco

Passos:

```bash
# 1. Copie o modelo de configuração e preencha a connection string do Cosmos
cp local.settings.json.example local.settings.json
#    edite local.settings.json e cole a CosmosDBConnection

# 2. (Opcional) Inicie o Azurite para o Blob Storage local
azurite --silent &

# 3. Rode as functions
func start
```

As functions sobem em `http://localhost:7071`. Use o arquivo `testes.http` para testar.

---

## ☁️ Publicando no Azure

O passo a passo completo (criar a infraestrutura, configurar e publicar) está em **[GUIA-DEPLOY.md](GUIA-DEPLOY.md)**.

Resumo:

```bash
# 1. Logar no Azure
az login

# 2. Criar toda a infraestrutura (Resource Group, Storage, Cosmos, Function App)
bash infra/criar-infraestrutura.sh

# 3. Publicar o código (use o nome da Function App que o script mostrou no final)
func azure functionapp publish func-netflix-XXXXX
```

---

## ⚠️ Observações importantes

- O arquivo `local.settings.json` **não vai para o Git** (contém segredos). Por isso existe o `local.settings.json.example`.
- As versões dos pacotes NuGet foram baseadas no repositório oficial `Azure/azure-functions-dotnet-worker` (.NET 8 / v4).
- A função de filtro compara a categoria de forma **sensível a maiúsculas/minúsculas** (ex.: `Acao` ≠ `acao`).
- As functions de banco usam o nível de autorização **Function** (precisam da chave da function). Para testes locais isso é ignorado; no Azure, a chave vem na URL (`?code=...`).
