namespace Program_mid;

public class Program
{
    static void Main(string[] args)
    {
        Apresentacao.apresentar();
        double n1 = Notas.ObterNota("Digite a Primeira Nota: ");
        double n2 = Notas.ObterNota("Digite a Segunda Nota: ");
        double n3 = Notas.ObterNota("Digite a Terceira Nota: ");

        double media = CalculandoMedia.calcularMedia(n1, n2, n3);

        string situacao = Verificacao.verificarStiuação(media);

        Exibicao.exibir(media, situacao);
        

    }
    
    
    
    
}
