namespace Alura.Formas
{
    internal class Retangulo : IForma
    {
        public Retangulo()
        {
            Console.WriteLine("Criando um retângulo");
            Console.Write("Qual a altura do retângulo? ");
            Altura = double.Parse(Console.ReadLine()!);
            Console.Write("Qual a largura do retângulo? ");
            Largura = double.Parse(Console.ReadLine()!);
        }
        public double Altura { get; set; }
        public double Largura { get; set; }
        public double Area
        {
            get
            {
                double area = Altura * Largura;
                //Console.WriteLine($"Área: {area}");
                return area;
            }
        }
        public double Perimetro
        {
            get
            {
                double perimetro = (2 * Altura) + (2 * Largura);
                //Console.WriteLine($"Perímetro: {perimetro}\n");
                return perimetro;
            }
        }
    }
}
