#!/usr/bin/env bash
# ============================================================
#  Criando a Infraestrutura em Cloud (Azure CLI)
#  Gerenciador de Catalogos da Netflix - Azure Functions
#
#  Pre-requisitos:
#    - Azure CLI instalado:  https://learn.microsoft.com/cli/azure/install-azure-cli
#    - Logado:  az login
#
#  Como rodar (no Git Bash ou terminal):
#    bash infra/criar-infraestrutura.sh
# ============================================================
set -e

# ---- Variaveis (ajuste se quiser) ----
RESOURCE_GROUP="rg-netflix-catalog"
LOCATION="brazilsouth"
SUFFIX=$RANDOM                              # garante nomes unicos
STORAGE_ACCOUNT="stnetflix${SUFFIX}"        # 3-24 chars, minusculas/numeros
COSMOS_ACCOUNT="cosmos-netflix-${SUFFIX}"   # precisa ser unico no mundo
COSMOS_DB="NetflixDB"
COSMOS_CONTAINER="filmes"
FUNCTION_APP="func-netflix-${SUFFIX}"       # precisa ser unico no mundo

echo ">> 1/8 Criando o Resource Group..."
az group create --name "$RESOURCE_GROUP" --location "$LOCATION"

echo ">> 2/8 Criando o Storage Account..."
az storage account create \
  --name "$STORAGE_ACCOUNT" \
  --resource-group "$RESOURCE_GROUP" \
  --location "$LOCATION" \
  --sku Standard_LRS

echo ">> 3/8 Criando o container de imagens no Blob Storage..."
STORAGE_KEY=$(az storage account keys list \
  --account-name "$STORAGE_ACCOUNT" \
  --resource-group "$RESOURCE_GROUP" \
  --query "[0].value" -o tsv)
az storage container create \
  --name imagens \
  --account-name "$STORAGE_ACCOUNT" \
  --account-key "$STORAGE_KEY"

echo ">> 4/8 Criando a conta do Cosmos DB (API NoSQL)..."
az cosmosdb create \
  --name "$COSMOS_ACCOUNT" \
  --resource-group "$RESOURCE_GROUP" \
  --kind GlobalDocumentDB \
  --default-consistency-level Session

echo ">> 5/8 Criando o banco de dados no Cosmos..."
az cosmosdb sql database create \
  --account-name "$COSMOS_ACCOUNT" \
  --resource-group "$RESOURCE_GROUP" \
  --name "$COSMOS_DB"

echo ">> 6/8 Criando o container no Cosmos (particao /id)..."
az cosmosdb sql container create \
  --account-name "$COSMOS_ACCOUNT" \
  --resource-group "$RESOURCE_GROUP" \
  --database-name "$COSMOS_DB" \
  --name "$COSMOS_CONTAINER" \
  --partition-key-path "/id" \
  --throughput 400

echo ">> 7/8 Criando a Function App (.NET 8 isolated)..."
az functionapp create \
  --name "$FUNCTION_APP" \
  --resource-group "$RESOURCE_GROUP" \
  --storage-account "$STORAGE_ACCOUNT" \
  --consumption-plan-location "$LOCATION" \
  --runtime dotnet-isolated \
  --runtime-version 8.0 \
  --functions-version 4 \
  --os-type Linux

echo ">> 8/8 Configurando a connection string do Cosmos na Function App..."
COSMOS_CONNECTION=$(az cosmosdb keys list \
  --name "$COSMOS_ACCOUNT" \
  --resource-group "$RESOURCE_GROUP" \
  --type connection-strings \
  --query "connectionStrings[0].connectionString" -o tsv)
az functionapp config appsettings set \
  --name "$FUNCTION_APP" \
  --resource-group "$RESOURCE_GROUP" \
  --settings "CosmosDBConnection=$COSMOS_CONNECTION"

echo ""
echo "============================================================"
echo " Infraestrutura criada com sucesso!"
echo "   Resource Group : $RESOURCE_GROUP"
echo "   Storage Account: $STORAGE_ACCOUNT"
echo "   Cosmos Account : $COSMOS_ACCOUNT"
echo "   Function App   : $FUNCTION_APP"
echo ""
echo " Proximo passo - publicar o codigo das functions:"
echo "   func azure functionapp publish $FUNCTION_APP"
echo "============================================================"
