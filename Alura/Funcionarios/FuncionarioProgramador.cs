using Alura.Funcionarios;

//namespace Alura.FormasGeometricos;

internal class FuncionarioProgramador : Funcionario
{
    public FuncionarioProgramador(string nome, int salario)
    {
        Nome = nome;
        Salario = salario;
    }
    public string Nome;
    public int Salario;
    public void Executar()
    {
        base.Executar(Nome, Salario);
        Console.WriteLine($"Função: Programador");
    }
}
