namespace Alura.Pet;

internal class Dono
{
    public Dono()
    {
        Console.Write("Qual o nome do dono? ");
        NomeDono = Console.ReadLine()!;
        TelefoneDono = new Random().Next(100000000, 999999999);
    }
    public string NomeDono { get; set; }
    public int TelefoneDono { get; set; }
    public void DetalhesDoDono()
    {
        Console.WriteLine($"Nome do Dono: {NomeDono}");
        Console.WriteLine($"Telefone do Dono: {TelefoneDono}");
    }
}
