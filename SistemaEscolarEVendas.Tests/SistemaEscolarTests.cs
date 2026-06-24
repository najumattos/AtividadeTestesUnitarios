namespace SistemaEscolarEVendas.Tests;


public class SistemaEscolarTests
{
    [Theory]
    [InlineData(8.5, "Aprovado")]
    [InlineData(7.0, "Aprovado")]
    [InlineData(6.9, "Reprovado")]
    [InlineData(0.0, "Reprovado")]
    public void VerificarSituacao_DeveRetornarResultadoEsperado(double media, string resultadoEsperado)
    {
        // Arrange
        var sistema = new SistemaEscolar();

        // Act
        string resultadoObtido = sistema.VerificarSituacao(media);

        // Assert
        Assert.Equal(resultadoEsperado, resultadoObtido);
    }
}
