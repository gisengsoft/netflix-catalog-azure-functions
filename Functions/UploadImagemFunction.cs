using System.Net;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;

namespace NetflixCatalog.Functions;

// FUNCAO 1: "Criando uma Azure Function para salvar arquivos no Storage Account"
//
// Recebe um arquivo (imagem) no corpo da requisicao e grava no Blob Storage,
// no container "imagens", usando a binding de SAIDA de Blob.
//
// Exemplo de chamada:
//   POST /api/filmes/imagem/matrix.jpg   (corpo = bytes da imagem)
public class UploadImagemFunction
{
    private readonly ILogger<UploadImagemFunction> _logger;

    public UploadImagemFunction(ILogger<UploadImagemFunction> logger)
    {
        _logger = logger;
    }

    [Function("UploadImagem")]
    public async Task<UploadImagemOutput> Run(
        [HttpTrigger(AuthorizationLevel.Function, "post", Route = "filmes/imagem/{nomeArquivo}")]
        HttpRequestData req,
        string nomeArquivo)
    {
        _logger.LogInformation("Recebendo upload da imagem: {nome}", nomeArquivo);

        // Le todo o corpo da requisicao (os bytes da imagem)
        var conteudo = await BinaryData.FromStreamAsync(req.Body);

        var resposta = req.CreateResponse(HttpStatusCode.OK);
        await resposta.WriteAsJsonAsync(new
        {
            mensagem = $"Imagem '{nomeArquivo}' salva no Storage com sucesso.",
            container = "imagens",
            arquivo = nomeArquivo
        });

        // A propriedade Imagem (com [BlobOutput]) e gravada no blob;
        // a propriedade Resposta (HttpResponseData) volta para quem chamou.
        return new UploadImagemOutput
        {
            Imagem = conteudo.ToArray(),
            Resposta = resposta
        };
    }
}

// Saida multipla: grava no Blob E retorna uma resposta HTTP.
public class UploadImagemOutput
{
    [BlobOutput("imagens/{nomeArquivo}", Connection = "AzureWebJobsStorage")]
    public byte[] Imagem { get; set; } = Array.Empty<byte>();

    public HttpResponseData Resposta { get; set; } = default!;
}
