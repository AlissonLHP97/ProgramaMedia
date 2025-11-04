public class Notas
{
    public static double ObterNota(string msg)
    {
        Console.Write(msg);
        double valor = Convert.ToDouble(Console.ReadLine());
        return valor;
    }
}