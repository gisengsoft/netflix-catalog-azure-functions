using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using NetflixCatalog.Models;

namespace NetflixCatalog.Functions;

// FUNCAO 3: "Criando uma Azure Function para Filtrar Registros no CosmosDB"
//
// Filtra os filmes por categoria usando a binding de ENTRADA do Cosmos DB.
// O parametro {categoria} da rota e injetado na SqlQuery de forma segura
// (parametrizada), evitando injecao de SQL.
//
// Exemplo de chamada:
//   GET /api/filmes/categoria/Acao
//
// Observacao: a comparacao e sensivel a maiusculas/minusculas.
public class FiltrarFilmesFunction
{
    private readonly ILogger<FiltrarFilmesFunction> _logger;

    public FiltrarFilmesFunction(ILogger<FiltrarFilmesFunction> logger)
    {
        _logger = logger;
    }

    [Function("FiltrarFilmes")]
    public async Task<HttpResponseData> Run(
        [HttpTrigger(AuthorizationLevel.Function, "get", Route = "filmes/categoria/{categoria}")]
        HttpRequestData req,
        string categoria,
        [CosmosDBInput(
            databaseName: "NetflixDB",
            containerName: "filmes",
            Connection = "CosmosDBConnection",
            SqlQuery = "SELECT * FROM c WHERE c.categoria = {categoria}")]
        IEnumerable<Filme> filmes)
    {
        _logger.LogInformation("Filtrando filmes da categoria: {categoria}", categoria);

        var resposta = req.CreateResponse();
        await resposta.WriteAsJsonAsync(filmes);
        return resposta;
    }
}
