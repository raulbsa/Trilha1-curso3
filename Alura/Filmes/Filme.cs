namespace Alura.Filmes;

internal class Filme
{
    public Filme(string filme, int duracao, List<string> elenco)
    {
        Titulo = filme;
        DuracaoEmMinutos = duracao;
        Elenco = elenco;
    }
    public string Titulo { get; set; }
    public int DuracaoEmMinutos { get; }
    public List<string> Elenco { get; set; }

    public void DetalhesDoFilme()
    {
        Console.WriteLine($"Título: {Titulo}");
        Console.WriteLine($"Duração: {DuracaoEmMinutos} minutos");
        Console.WriteLine("Elenco:");
        foreach (string personagem in Elenco)
        {
            Console.WriteLine($"- {personagem}");
        }
        Console.WriteLine();
    }

}
