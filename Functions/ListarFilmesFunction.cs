using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using NetflixCatalog.Models;

namespace NetflixCatalog.Functions;

// FUNCAO 4: "Criando uma Azure Function para Listar Registros no CosmosDB"
//
// Lista TODOS os filmes do catalogo usando a binding de ENTRADA do Cosmos DB
// com a query "SELECT * FROM c".
//
// Exemplo de chamada:
//   GET /api/filmes
public class ListarFilmesFunction
{
    private readonly ILogger<ListarFilmesFunction> _logger;

    public ListarFilmesFunction(ILogger<ListarFilmesFunction> logger)
    {
        _logger = logger;
    }

    [Function("ListarFilmes")]
    public async Task<HttpResponseData> Run(
        [HttpTrigger(AuthorizationLevel.Function, "get", Route = "filmes")]
        HttpRequestData req,
        [CosmosDBInput(
            databaseName: "NetflixDB",
            containerName: "filmes",
            Connection = "CosmosDBConnection",
            SqlQuery = "SELECT * FROM c")]
        IEnumerable<Filme> filmes)
    {
        _logger.LogInformation("Listando todos os filmes do catalogo.");

        var resposta = req.CreateResponse();
        await resposta.WriteAsJsonAsync(filmes);
        return resposta;
    }
}
