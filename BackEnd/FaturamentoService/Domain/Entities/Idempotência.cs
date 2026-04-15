namespace FaturamentoService.Domain.Entities;

public class Idempotencia
{
    public int Id { get; set; }

    public string Chave { get; set; } = string.Empty;

    public DateTime Data { get; set; }
}