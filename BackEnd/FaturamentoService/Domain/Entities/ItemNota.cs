namespace FaturamentoService.Domain.Entities
{
    public class ItemNota
    {
    public int Id { get; set; }

        public int ProdutoId { get; set; }
        public int Quantidade { get; set; }

        public int NotaFiscalId { get; set; }
        public NotaFiscal NotaFiscal { get; set; }

        public string DescricaoProduto { get; set; }
    }
}
