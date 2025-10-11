namespace Alura.Calculadora;

internal class Operacoes
{
    public Operacoes()
    {
        Console.Write("Digite o primeiro número: ");
        A = int.Parse(Console.ReadLine()!);
        Console.Write("Digite o segundo número: ");
        B = int.Parse(Console.ReadLine()!);

        Console.WriteLine("Somar:       1");
        Console.WriteLine("Subtrair:    2");
        Console.WriteLine("Multiplicar: 3");
        Console.WriteLine("Dividir:     4");
        Console.WriteLine("Potência:    5");
        Console.WriteLine("Raiz:        6");
        Console.Write("Escolha a opção que deseja: ");
        Oper = int.Parse(Console.ReadLine()!);

        Operar();
    }
    public int A { get; set; }
    public int B { get; set; }
    public int Oper { get; set; }
    public int Somar(int a, int b) => a + b;
    public int Subtrair(int a, int b) => a - b;
    public int Multiplicar(int a, int b) => a * b;
    public int Dividir(int a, int b) => a / b;
    public int Potencia(int a, int b) => (int)Math.Pow(a, b);
    public int Raiz(int a) => (int)Math.Sqrt(a);

    public void Operar()
    {
        int resultado = 0;
        switch (Oper)
        {
            case 1: // soma
                resultado = Somar(A, B);
                break;
            case 2: // subtração
                resultado = Subtrair(A, B);
                break;
            case 3: // multiplicação
                resultado = Multiplicar(A, B);
                break;
            case 4: // divisão
                resultado = Dividir(A, B);
                break;
            case 5: // potência
                resultado = Potencia(A, B);
                break;
            case 6: // raiz
                resultado = Raiz(A);
                break;
        }
        Console.WriteLine(resultado);
    }
}
