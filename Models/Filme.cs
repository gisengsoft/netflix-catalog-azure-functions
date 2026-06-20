using System.Text.Json.Serialization;

namespace NetflixCatalog.Models;

// Representa um filme/serie do catalogo.
// O campo "id" (minusculo) e obrigatorio no Cosmos DB e e usado como chave de particao (/id).
public class Filme
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = Guid.NewGuid().ToString();

    [JsonPropertyName("titulo")]
    public string Titulo { get; set; } = string.Empty;

    [JsonPropertyName("ano")]
    public int Ano { get; set; }

    [JsonPropertyName("categoria")]
    public string Categoria { get; set; } = string.Empty;

    [JsonPropertyName("sinopse")]
    public string Sinopse { get; set; } = string.Empty;

    // URL da imagem (capa) salva no Blob Storage. Opcional.
    [JsonPropertyName("urlImagem")]
    public string? UrlImagem { get; set; }
}
