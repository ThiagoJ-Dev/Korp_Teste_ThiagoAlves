using FaturamentoService.Application.DTOs;
using FaturamentoService.Application.Interfaces;
using FaturamentoService.Domain.Entities;
using FaturamentoService.Infrastructure.Clients;
using FaturamentoService.Infrastructure.Data;
using FaturamentoService.Migrations;
using Microsoft.EntityFrameworkCore;

namespace FaturamentoService.Application.Services
{
    public class NotaService : INotaService
    {
        private readonly AppDbContext _context;
        private readonly EstoqueClient _estoqueClient;

        public NotaService(AppDbContext context, EstoqueClient estoqueClient)
        {
            _context = context;
            _estoqueClient = estoqueClient;
        }

        public async Task<NotaResponseDto> CriarNota(NotaCreateDto dto)
        {
            var numero = await _context.Notas.CountAsync() + 1;

            var itens = new List<ItemNota>();

            foreach (var item in dto.Itens)
            {
                var produto = await _estoqueClient.ObterProduto(item.ProdutoId);

                if (produto == null)
                    throw new Exception("Produto não encontrado");

                itens.Add(new ItemNota
                {
                    ProdutoId = item.ProdutoId,
                    Quantidade = item.Quantidade,
                    DescricaoProduto = produto.Descricao
                });
            }

            var nota = new NotaFiscal
            {
                Numero = numero,
                Status = "Aberta",
                Itens = itens
            };

            _context.Notas.Add(nota);
            await _context.SaveChangesAsync();

            return new NotaResponseDto
            {
                Id = nota.Id,
                Numero = nota.Numero,
                Status = nota.Status,
                Itens = nota.Itens.Select(i => new ItemNotaDto
                {
                    ProdutoId = i.ProdutoId,
                    Quantidade = i.Quantidade,
                    Descricao = i.DescricaoProduto
                }).ToList()
            };
        }

        public async Task ImprimirNota(int id, string chaveIdempotencia)
        {
            var jaExecutado = await _context.Idempotencias
                .AsNoTracking()
                .AnyAsync(x => x.Chave == chaveIdempotencia);

            if (jaExecutado)
                throw new Exception("Requisição já processada");

            var nota = await _context.Notas
                .Include(n => n.Itens)
                .FirstOrDefaultAsync(n => n.Id == id);

            if (nota == null)
                throw new Exception("Nota não encontrada");

            if (nota.Status != "Aberta")
                throw new Exception("Nota já está fechada");

            try
            {
                foreach (var item in nota.Itens)
                {
                    await _estoqueClient.BaixarEstoque(item.ProdutoId, item.Quantidade);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao imprimir nota: {ex.Message}");
            }

            nota.Status = "Fechada";

            _context.Idempotencias.Add(new FaturamentoService.Domain.Entities.Idempotencia
            {
                Chave = chaveIdempotencia,
                Data = DateTime.UtcNow
            });

            await _context.SaveChangesAsync();
        }

        public async Task<List<NotaResponseDto>> GetNotas()
        {
            var notas = await _context.Notas
                .Include(n => n.Itens)
                .ToListAsync();

            return notas.Select(n => new NotaResponseDto
            {
                Id = n.Id,
                Numero = n.Numero,
                Status = n.Status,
                Itens = n.Itens.Select(i => new ItemNotaDto
                {
                    ProdutoId = i.ProdutoId,
                    Quantidade = i.Quantidade,
                    Descricao = i.DescricaoProduto 
                }).ToList()
            }).ToList();
        }
    }
}