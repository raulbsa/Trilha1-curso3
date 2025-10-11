using Alura.Funcionarios;

//namespace Alura.Funcionarios;

internal class FuncionarioAnalista : Funcionario
{
    public FuncionarioAnalista(string nome, int salario)
    {
        Nome = nome;
        Salario = salario;
    }
    public string Nome;
    public int Salario;
    public void Executar()
    {
        base.Executar(Nome, Salario);
        Console.WriteLine($"Função: Analista");
    }
}
