namespace TDD_RelatorioClientes.Entities
{
    public class Venda
    {
        public int ClienteId { get; set; }
        public decimal Valor { get; set; }
        public DateTime Data { get; set; } = DateTime.Now;
    }
}
