namespace SistemaEscolarEVendas;

public class SistemaVendas
{
    public decimal CalcularDesconto(decimal valorCompra)
    {
        if (valorCompra >= 100.00m)
        {
            return valorCompra * 0.10m;
        }
        return 0.00m;
    }
}