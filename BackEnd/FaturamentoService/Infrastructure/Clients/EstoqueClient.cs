using System.Net.Http.Json;
using FaturamentoService.Application.DTOs;

namespace FaturamentoService.Infrastructure.Clients;

public class EstoqueClient
{
    private readonly HttpClient _httpClient;

    public EstoqueClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task BaixarEstoque(int produtoId, int quantidade)
    {
        var response = await _httpClient.PostAsync(
            $"api/produtos/baixar?produtoId={produtoId}&quantidade={quantidade}",
            null
        );

        if (!response.IsSuccessStatusCode)
        {
            throw new Exception("Erro ao baixar estoque");
        }
    }

    public async Task<ProdutoDto?> ObterProduto(int id)
    {
        var response = await _httpClient.GetAsync($"api/produtos/{id}");

        if (!response.IsSuccessStatusCode)
            throw new Exception("Erro ao buscar produto no estoque");

        var result = await response.Content.ReadFromJsonAsync<ResponseDto<ProdutoDto>>();

        return result?.Dados;
    }
}