using System.Net;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using NetflixCatalog.Models;

namespace NetflixCatalog.Functions;

// FUNCAO 2: "Criando uma Azure Functions para salvar em CosmosDB"
//
// Recebe um filme em JSON e grava no Cosmos DB usando a binding de SAIDA.
// CreateIfNotExists = true: cria o banco "NetflixDB" e o container "filmes"
// automaticamente na primeira gravacao (chave de particao /id).
//
// Exemplo de chamada:
//   POST /api/filmes
//   Body: { "titulo": "Matrix", "ano": 1999, "categoria": "Acao", "sinopse": "..." }
public class SalvarFilmeFunction
{
    private readonly ILogger<SalvarFilmeFunction> _logger;

    public SalvarFilmeFunction(ILogger<SalvarFilmeFunction> logger)
    {
        _logger = logger;
    }

    [Function("SalvarFilme")]
    public async Task<SalvarFilmeOutput> Run(
        [HttpTrigger(AuthorizationLevel.Function, "post", Route = "filmes")]
        HttpRequestData req)
    {
        var filme = await req.ReadFromJsonAsync<Filme>();
        filme ??= new Filme();

        // Garante um id valido (o Cosmos exige o campo "id")
        if (string.IsNullOrWhiteSpace(filme.Id))
            filme.Id = Guid.NewGuid().ToString();

        _logger.LogInformation("Salvando filme {titulo} (id {id})", filme.Titulo, filme.Id);

        var resposta = req.CreateResponse(HttpStatusCode.Created);
        await resposta.WriteAsJsonAsync(filme);

        // A propriedade Filme (com [CosmosDBOutput]) e gravada no Cosmos;
        // a propriedade Resposta volta para quem chamou.
        return new SalvarFilmeOutput
        {
            Filme = filme,
            Resposta = resposta
        };
    }
}

// Saida multipla: grava no Cosmos DB E retorna uma resposta HTTP.
public class SalvarFilmeOutput
{
    [CosmosDBOutput(
        databaseName: "NetflixDB",
        containerName: "filmes",
        Connection = "CosmosDBConnection",
        CreateIfNotExists = true,
        PartitionKey = "/id")]
    public Filme Filme { get; set; } = default!;

    public HttpResponseData Resposta { get; set; } = default!;
}
