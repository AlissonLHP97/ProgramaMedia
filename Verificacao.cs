public class Verificacao
{
    public static string verificarStiuação (double media){
        string situacao = (media > 6)
        ? "Passou!."
        : "Reprovou.";
        return situacao;

    }
}