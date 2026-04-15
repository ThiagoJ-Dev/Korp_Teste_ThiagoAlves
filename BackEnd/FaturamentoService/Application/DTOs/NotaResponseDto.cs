namespace FaturamentoService.Application.DTOs
{
    public class NotaResponseDto
    {
        public int Id { get; set; }
        public int Numero { get; set; }
        public string Status { get; set; }

        public List<ItemNotaDto> Itens { get; set; }
    }
}
