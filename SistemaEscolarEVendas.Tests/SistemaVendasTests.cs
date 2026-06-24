namespace SistemaEscolarEVendas.Tests;

using Xunit;

public class SistemaVendasTests
{
    [Theory]
    [InlineData(150.00, 15.00)]
    [InlineData(100.00, 10.00)]
    [InlineData(99.99, 0.00)]
    [InlineData(250.00, 25.00)]
    public void CalcularDesconto_DeveRetornarDescontoCorreto(decimal valorCompra, decimal descontoEsperado)
    {
        // Arrange
        var sistema = new SistemaVendas();

        // Act
        decimal descontoObtido = sistema.CalcularDesconto(valorCompra);

        // Assert
        Assert.Equal(descontoEsperado, descontoObtido);
    }
}