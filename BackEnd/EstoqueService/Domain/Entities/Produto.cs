using System.ComponentModel.DataAnnotations;

namespace EstoqueService.Domain.Entities
{
    public class Produto
    {
        public int Id { get; set; }
        public string Codigo { get; set; }
        public string Descricao { get; set; }
        public int Saldo { get; set; }
        [Timestamp]
        public byte[] RowVersion { get; set; }
    }
}
