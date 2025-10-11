namespace Alura.Pet;

internal class Consulta
{
    public Consulta()
    {
        int id = new Random().Next(1000, 9999);
        Id = id;
        DataConsulta = DateTime.Now;
    }
    public int Id { get; set; }
    public DateTime DataConsulta { get; set; }
    public void DetalhesDaConsulta()
    {
        Console.WriteLine($"ID da Consulta: {Id}");
        Console.WriteLine($"Data da Consulta: {DataConsulta}");
    }
}
