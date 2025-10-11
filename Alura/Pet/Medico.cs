namespace Alura.Pet;

internal class Medico
{
    public Medico()
    {
        Console.Write("Qual o nome do médico? ");
        NomeMedico = Console.ReadLine()!;
        Console.Write("Qual a especialidade do médico? ");
        Especialidade = Console.ReadLine()!;
        Console.Write("Qual o CRMV do médico? ");
        CRMV = int.Parse(Console.ReadLine()!);
    }
    public string NomeMedico { get; set; }
    public string Especialidade { get; set; }
    public int CRMV { get; set; }
    public void DetalhesDoMedico()
    {
        Console.WriteLine($"Nome do Médico: {NomeMedico}");
        Console.WriteLine($"Especialidade do Médico: {Especialidade}");
        Console.WriteLine($"CRMV do Médico: {CRMV}");
    }
}
