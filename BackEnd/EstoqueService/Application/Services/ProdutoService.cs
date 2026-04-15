using EstoqueService.Application.DTOs;
using EstoqueService.Application.Interfaces;
using EstoqueService.Domain.Entities;
using EstoqueService.Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EstoqueService.Application.Services;

public class ProdutoService : IProdutoService
{
    private readonly IProdutoRepository _repository;

    public ProdutoService(IProdutoRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<ProdutoResponseDto>> GetAll()
    {
        var produtos = await _repository.GetAll();

        return produtos.Select(p => new ProdutoResponseDto
        {
            Id = p.Id,
            Codigo = p.Codigo,
            Descricao = p.Descricao,
            Saldo = p.Saldo
        }).ToList();
    }

    public async Task<ProdutoResponseDto> Create(ProdutoCreateDto dto)
    {
        if (dto.Saldo < 0)
            throw new Exception("Saldo inicial não pode ser negativo");

        if (string.IsNullOrWhiteSpace(dto.Codigo))
            throw new Exception("Código do produto é obrigatório");

        if (string.IsNullOrWhiteSpace(dto.Descricao))
            throw new Exception("Descrição do produto é obrigatória");

        var produto = new Produto
        {
            Codigo = dto.Codigo,
            Descricao = dto.Descricao,
            Saldo = dto.Saldo
        };

        await _repository.Add(produto);

        return new ProdutoResponseDto
        {
            Id = produto.Id,
            Codigo = produto.Codigo,
            Descricao = produto.Descricao,
            Saldo = produto.Saldo
        };
    }

    public async Task BaixarEstoque(int produtoId, int quantidade)
    {
        if (quantidade <= 0)
            throw new Exception("Quantidade inválida");

        var produto = await _repository.GetById(produtoId);

        if (produto == null)
            throw new Exception("Produto não encontrado");

        if (produto.Id == 1)
        {
            throw new Exception("Simulação de falha no estoque");
        }

        if (produto.Saldo < quantidade)
            throw new Exception($"Saldo insuficiente. Disponível: {produto.Saldo}");

        produto.Saldo -= quantidade;

        try
        {
            await _repository.Update(produto);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new Exception("O estoque foi alterado por outro processo. Tente novamente.");
        }
    }

        public async Task<ProdutoResponseDto> Update(int id, ProdutoCreateDto dto)
    {
        var produto = await _repository.GetById(id);

        if (produto == null)
            throw new Exception("Produto não encontrado");

        if (dto.Saldo < 0)
            throw new Exception("Saldo não pode ser negativo");

        produto.Codigo = dto.Codigo;
        produto.Descricao = dto.Descricao;
        produto.Saldo = dto.Saldo;

        await _repository.Update(produto);

        return new ProdutoResponseDto
        {
            Id = produto.Id,
            Codigo = produto.Codigo,
            Descricao = produto.Descricao,
            Saldo = produto.Saldo
        };

    }

    public async Task<ProdutoResponseDto> GetById(int id)
    {
        var produto = await _repository.GetById(id);

        if (produto == null)
            throw new Exception("Produto não encontrado");

        return new ProdutoResponseDto
        {
            Id = produto.Id,
            Codigo = produto.Codigo,
            Descricao = produto.Descricao,
            Saldo = produto.Saldo
        };
    }
}
