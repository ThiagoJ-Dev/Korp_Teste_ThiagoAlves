namespace FaturamentoService.Application.DTOs
{
    public class ResponseDto<T>
    {
        public bool Sucesso { get; set; }
        public string Mensagem { get; set; }
        public T Dados { get; set; }
    }
}
