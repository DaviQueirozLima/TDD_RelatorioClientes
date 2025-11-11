using TDD_RelatorioClientes.Entities;

namespace TDD_RelatorioClientes.Services
{
    public class RelatorioService
    {
        public List<Cliente> ObterTop3ClientesMaisRentaveis(
            List<Cliente> clientes,
            List<Venda> vendas,
            DateTime inicio,
            DateTime fim)
        {
            var vendasNoPeriodo = vendas
                .Where(v => v.Data >= inicio && v.Data <= fim)
                .ToList();

            var totalPorCliente = vendasNoPeriodo
                .GroupBy(v => v.ClienteId)
                .Select(g => new
                {
                    ClienteId = g.Key,
                    Total = g.Sum(v => v.Valor)
                })
                .ToList();

            var top3 = totalPorCliente
                .OrderByDescending(c => c.Total)
                .Take(3)
                .ToList();

            var clientesTop3 = clientes
                .Where(c => top3.Any(t => t.ClienteId == c.Id))
                .OrderByDescending(c =>
                    top3.First(t => t.ClienteId == c.Id).Total)
                .ToList();

            return clientesTop3;
        }
    }
}
