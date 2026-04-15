using FaturamentoService.Application.DTOs;

namespace FaturamentoService.Application.Interfaces
{
    public interface INotaService
    {
        Task<NotaResponseDto> CriarNota(NotaCreateDto dto);
        Task ImprimirNota(int id, string chaveIdempotencia);
        Task<List<NotaResponseDto>> GetNotas();
    }
}
