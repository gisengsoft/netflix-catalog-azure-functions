# Guia Completo — Deploy do Gerenciador de Catálogos da Netflix

Passo a passo para criar a infraestrutura no Azure, publicar as Azure Functions e testar tudo na nuvem. Projeto da trilha **AZ-204**.

> 💡 Os nomes de menus/botões da Azure podem mudar com o tempo. Se não achar com o nome exato, procure a opção equivalente.

---

## Pré-requisitos

Instale e configure:

1. **.NET 8 SDK** — https://dotnet.microsoft.com/download/dotnet/8.0
2. **Azure CLI** — https://learn.microsoft.com/cli/azure/install-azure-cli
3. **Azure Functions Core Tools v4** — https://learn.microsoft.com/azure/azure-functions/functions-run-local
   (no Windows: `npm i -g azure-functions-core-tools@4 --unsafe-perm true`)
4. Conta no **Azure** com créditos (ex.: **Azure for Students**, via seu e-mail da UFS).

Confirme que está tudo ok:

```bash
dotnet --version        # deve mostrar 8.x
az version              # mostra a versao do Azure CLI
func --version          # deve mostrar 4.x
```

---

## PARTE 1 — Criar a Infraestrutura em Cloud

Você pode criar tudo de duas formas. A **forma automática (script)** é a mais rápida.

### Opção A — Script automático (recomendado)

```bash
# 1. Faça login no Azure (abre o navegador)
az login

# 2. Rode o script que cria tudo
bash infra/criar-infraestrutura.sh
```

O script cria, em sequência:
1. **Resource Group** (`rg-netflix-catalog`)
2. **Storage Account** (para a Function App e para as imagens)
3. **Container "imagens"** no Blob Storage
4. **Conta do Cosmos DB** (API NoSQL)
5. **Banco de dados** `NetflixDB`
6. **Container** `filmes` (partição `/id`)
7. **Function App** (.NET 8 isolated, Linux, plano consumo)
8. Configura a **connection string do Cosmos** na Function App

No final, ele mostra os nomes gerados. **Anote o nome da Function App** (algo como `func-netflix-12345`).

### Opção B — Pelo portal (manual, se preferir clicar)

No https://portal.azure.com, crie nesta ordem:
1. **Resource Group**.
2. **Storage Account** (Standard LRS) → dentro dele, um **Container** chamado `imagens`.
3. **Azure Cosmos DB** → escolha **Azure Cosmos DB for NoSQL** → crie um **Database** `NetflixDB` e um **Container** `filmes` com Partition key `/id`.
4. **Function App** → Runtime stack **.NET 8 Isolated**, versão **4**, SO **Linux**, plano **Consumption**.
5. Na Function App → **Configuration** → **Application settings** → adicione `CosmosDBConnection` com a connection string do Cosmos (pega em Cosmos DB → **Keys** → *Primary Connection String*).

---

## PARTE 2 — Testar localmente (opcional, mas recomendado)

```bash
# Copie o modelo de configuração
cp local.settings.json.example local.settings.json
```

Edite o `local.settings.json` e cole a **connection string do Cosmos** em `CosmosDBConnection`
(pegue no portal: Cosmos DB → **Keys** → *Primary Connection String*).

Depois:

```bash
# (Opcional) Storage local para o upload de imagem
azurite --silent &

# Rode as functions
func start
```

Teste pelo arquivo `testes.http` (extensão REST Client no VS Code) ou via `curl`:

```bash
curl -X POST http://localhost:7071/api/filmes \
  -H "Content-Type: application/json" \
  -d '{"titulo":"Matrix","ano":1999,"categoria":"Acao","sinopse":"..."}'

curl http://localhost:7071/api/filmes
```

---

## PARTE 3 — Publicar no Azure

Com a infraestrutura pronta, publique o código (troque pelo nome da **sua** Function App):

```bash
func azure functionapp publish func-netflix-12345
```

Ao terminar, o comando lista as URLs das suas functions, com uma chave (`?code=...`) no final. **Copie essas URLs.**

> Alternativa: dá para publicar pelo **VS Code** com a extensão *Azure Functions* (botão *Deploy to Function App...*).

---

## PARTE 4 — Testar na nuvem

Use as URLs que o publish mostrou. Exemplos (a chave `?code=...` vem na URL real):

```bash
# Salvar um filme
curl -X POST "https://func-netflix-12345.azurewebsites.net/api/filmes?code=SUA_CHAVE" \
  -H "Content-Type: application/json" \
  -d '{"titulo":"Matrix","ano":1999,"categoria":"Acao","sinopse":"..."}'

# Listar todos
curl "https://func-netflix-12345.azurewebsites.net/api/filmes?code=SUA_CHAVE"

# Filtrar por categoria
curl "https://func-netflix-12345.azurewebsites.net/api/filmes/categoria/Acao?code=SUA_CHAVE"

# Upload de imagem
curl -X POST "https://func-netflix-12345.azurewebsites.net/api/filmes/imagem/matrix.jpg?code=SUA_CHAVE" \
  -H "Content-Type: image/jpeg" \
  --data-binary "@matrix.jpg"
```

✅ Confira os dados gravados no portal: **Cosmos DB → Data Explorer → NetflixDB → filmes**.
✅ Confira as imagens em: **Storage Account → Containers → imagens**.

🎉 Pronto! O gerenciador de catálogos está rodando na nuvem com Azure Functions, Cosmos DB e Blob Storage.

---

## PARTE 5 — Subir o projeto para o GitHub

```bash
git init
git add .
git commit -m "Gerenciador de Catalogos da Netflix com Azure Functions e Cosmos DB"
git branch -M main
git remote add origin https://github.com/gisengsoft/NOME-DO-REPOSITORIO.git
git push -u origin main
```

> O `.gitignore` já garante que o `local.settings.json` (com segredos) **não** seja enviado.

---

## Problemas comuns

| Problema | Solução |
|----------|---------|
| `func` não é reconhecido | Instale o Core Tools v4 (veja Pré-requisitos) e reabra o terminal. |
| Erro de conexão com Cosmos | Confirme a `CosmosDBConnection` (local e na Function App). |
| Lista/filtro retorna vazio ou erro de container | Salve um filme primeiro — a primeira gravação cria o banco e o container. |
| Upload falha localmente | O Azurite precisa estar rodando (`azurite --silent &`). |
| 401 Unauthorized no Azure | Inclua a chave `?code=...` na URL (nível de autorização Function). |
| Nome de Storage/Cosmos já existe | São nomes globais; rode o script de novo (ele gera um sufixo aleatório). |
