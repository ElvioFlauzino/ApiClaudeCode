using System.Net;
using System.Net.Http.Json;
using System.Text;
using ApiClaudeCode.Application.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace ApiClaudeCode.Tests.Endpoints;

// O xUnit cria uma instância da classe por teste, então cada teste tem sua própria API e seu próprio banco.
public sealed class ProdutoEndpointsTests : IDisposable
{
    private const string Url = "/api/produtos";
    private static readonly ProdutoRequest Webcam = new("Webcam", "Full HD", 199.90m, 7);

    private readonly ApiFactory _factory = new();
    private readonly HttpClient _client;

    public ProdutoEndpointsTests() => _client = _factory.CreateClient();

    public void Dispose()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    [Fact]
    public async Task Get_RetornaOsProdutosDoSeedOrdenadosPorId()
    {
        var produtos = await ListarAsync();

        Assert.Equal(
            [
                new ProdutoResponse(1, "Mouse sem fio", "Mouse óptico 1600 DPI", 89.90m, 25),
                new ProdutoResponse(2, "Teclado mecânico", "Teclado mecânico padrão ABNT2", 249.90m, 15),
                new ProdutoResponse(3, "Monitor 24 polegadas", "Monitor Full HD com entrada HDMI", 799.90m, 10)
            ],
            produtos);
    }

    [Fact]
    public async Task GetPorId_Existente_Retorna200ComOProduto()
    {
        var response = await _client.GetAsync($"{Url}/2");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var produto = await response.Content.ReadFromJsonAsync<ProdutoResponse>();
        Assert.Equal(new ProdutoResponse(2, "Teclado mecânico", "Teclado mecânico padrão ABNT2", 249.90m, 15), produto);
    }

    [Theory]
    [InlineData("99")]
    [InlineData("abc")]
    public async Task GetPorId_InexistenteOuNaoNumerico_Retorna404(string id)
    {
        var response = await _client.GetAsync($"{Url}/{id}");

        await AssertProblemAsync(response, HttpStatusCode.NotFound, "Recurso não encontrado");
    }

    [Fact]
    public async Task Post_Valido_Retorna201ComLocationEPersiste()
    {
        var response = await _client.PostAsJsonAsync(Url, Webcam);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var criado = await response.Content.ReadFromJsonAsync<ProdutoResponse>();
        Assert.Equal(new ProdutoResponse(4, "Webcam", "Full HD", 199.90m, 7), criado);

        Assert.NotNull(response.Headers.Location);
        Assert.Equal(criado, await _client.GetFromJsonAsync<ProdutoResponse>(response.Headers.Location));
    }

    [Fact]
    public async Task Post_ComRegraDeNegocioViolada_Retorna400ComOMotivoENaoPersiste()
    {
        var response = await _client.PostAsJsonAsync(Url, Webcam with { Preco = 0 });

        await AssertProblemAsync(
            response, HttpStatusCode.BadRequest, "Dados inválidos", "O preço deve ser maior que zero.");
        Assert.Equal(3, (await ListarAsync()).Count);
    }

    [Fact]
    public async Task Post_ComJsonMalformado_Retorna400()
    {
        var response = await _client.PostAsync(Url, new StringContent("{invalido", Encoding.UTF8, "application/json"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Post_ComTipoDeMidiaErrado_Retorna415()
    {
        var response = await _client.PostAsync(Url, new StringContent("texto", Encoding.UTF8, "text/plain"));

        Assert.Equal(HttpStatusCode.UnsupportedMediaType, response.StatusCode);
    }

    [Fact]
    public async Task Put_Existente_Retorna200EPersisteApenasOProdutoInformado()
    {
        var antes = await ListarAsync();

        var response = await _client.PutAsJsonAsync($"{Url}/1", Webcam);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var atualizado = await response.Content.ReadFromJsonAsync<ProdutoResponse>();
        Assert.Equal(new ProdutoResponse(1, "Webcam", "Full HD", 199.90m, 7), atualizado);
        Assert.Equal([atualizado!, antes[1], antes[2]], await ListarAsync());
    }

    [Fact]
    public async Task Put_Inexistente_Retorna404ENaoCria()
    {
        var response = await _client.PutAsJsonAsync($"{Url}/99", Webcam);

        await AssertProblemAsync(response, HttpStatusCode.NotFound, "Recurso não encontrado");
        Assert.Equal(3, (await ListarAsync()).Count);
    }

    [Fact]
    public async Task Put_ComRegraDeNegocioViolada_Retorna400EMantemOOriginal()
    {
        var antes = await ListarAsync();

        var response = await _client.PutAsJsonAsync($"{Url}/1", Webcam with { Estoque = -1 });

        await AssertProblemAsync(
            response, HttpStatusCode.BadRequest, "Dados inválidos", "O estoque não pode ser negativo.");
        Assert.Equal(antes, await ListarAsync());
    }

    [Fact]
    public async Task Delete_Existente_Retorna204ERemoveApenasOProdutoInformado()
    {
        var response = await _client.DeleteAsync($"{Url}/2");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal([1, 3], (await ListarAsync()).Select(p => p.Id));
    }

    [Fact]
    public async Task Delete_Inexistente_Retorna404()
    {
        var response = await _client.DeleteAsync($"{Url}/99");

        await AssertProblemAsync(response, HttpStatusCode.NotFound, "Recurso não encontrado");
    }

    private async Task<List<ProdutoResponse>> ListarAsync() =>
        (await _client.GetFromJsonAsync<List<ProdutoResponse>>(Url))!;

    private static async Task AssertProblemAsync(
        HttpResponseMessage response, HttpStatusCode status, string title, string? detail = null)
    {
        Assert.Equal(status, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);

        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.Equal(title, problem!.Title);
        Assert.Equal(detail, problem.Detail);
    }
}
