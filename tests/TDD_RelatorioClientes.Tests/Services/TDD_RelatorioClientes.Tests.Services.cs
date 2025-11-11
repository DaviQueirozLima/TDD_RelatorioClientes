using Xunit;
using TDD_RelatorioClientes.Entities;
using TDD_RelatorioClientes.Services;

namespace TDD_RelatorioClientes.Tests.Services
{
    public class RelatorioServiceTests
    {
        [Fact]
        public void DeveRetornarTop3ClientesMaisRentaveis()
        {
            // Arrange - prepara os dados
            var clientes = new List<Cliente>
            {
                new Cliente { Id = 1, Nome = "Ana" },
                new Cliente { Id = 2, Nome = "Bruno" },
                new Cliente { Id = 3, Nome = "Carla" },
                new Cliente { Id = 4, Nome = "Diego" }
            };

            var vendas = new List<Venda>
            {
                new Venda { ClienteId = 1, Valor = 1000 },
                new Venda { ClienteId = 2, Valor = 3000 },
                new Venda { ClienteId = 3, Valor = 2000 },
                new Venda { ClienteId = 4, Valor = 500 },
                new Venda { ClienteId = 2, Valor = 1000 }
            };

            var service = new RelatorioService();

            // Act - executa a ação
            var resultado = service.ObterTop3ClientesMaisRentaveis(
                clientes, vendas, DateTime.MinValue, DateTime.MaxValue);

            // Assert - verifica o resultado
            Assert.Equal(3, resultado.Count);
            Assert.Equal("Bruno", resultado[0].Nome);
            Assert.Equal("Carla", resultado[1].Nome);
            Assert.Equal("Ana", resultado[2].Nome);
        }
    }
}
