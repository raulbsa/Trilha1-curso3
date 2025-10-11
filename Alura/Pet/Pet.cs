namespace Alura.Pet;

internal class Pet
{
    public Pet()
    {
        Console.Write("Qual o nome do Pet? ");
        Nome = Console.ReadLine()!;
        Console.Write("Qual a espécie do Pet? ");
        Especie = Console.ReadLine()!;
        Console.Write("Qual a idade do Pet? ");
        Idade = int.Parse(Console.ReadLine()!);
        Console.Write("Qual a cor do Pet? ");
        Cor = Console.ReadLine()!;
    }
    public string Nome { get; set; }
    public string Especie { get; set; }
    public int Idade { get; set; }
    public string Cor { get; set; }
    public void DetalhesDoPet()
    {
        Console.WriteLine($"Nome do Pet: {Nome}");
        Console.WriteLine($"Espécie do Pet: {Especie}");
        Console.WriteLine($"Idade do Pet: {Idade}");
        Console.WriteLine($"Cor do Pet: {Cor}");
        Console.WriteLine();

        Dono dono = new Dono();
        dono.DetalhesDoDono();
        Console.WriteLine();

        Medico medico = new Medico();
        medico.DetalhesDoMedico();
        Console.WriteLine();

        Consulta consulta = new Consulta();
        consulta.DetalhesDaConsulta();
        Console.WriteLine();
    }
}
