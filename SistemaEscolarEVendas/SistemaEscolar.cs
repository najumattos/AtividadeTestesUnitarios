namespace SistemaEscolarEVendas;

public class SistemaEscolar
{
    public string VerificarSituacao(double media)
    {
        return media >= 7.0 ? "Aprovado" : "Reprovado";
    }
}
