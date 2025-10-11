namespace Alura.Formas
{
    internal class Circulo : IForma
    {
        public Circulo() { 
            Console.WriteLine("Criando um círculo");
            Console.Write("Qual o raio do circulo? ");
            Raio = double.Parse(Console.ReadLine()!);
        }
        public double Raio { get; set; }
        public double Area {
            get
            {
                double area = 3.14 * (Raio * Raio);
                //Console.WriteLine($"Área: {area}");
                return area;
            }
        }
        public double Perimetro
        {
            get
            {
                double perimetro = 2 * 3.14 * Raio;
                //Console.WriteLine($"Perímetro: {perimetro}\n");
                return perimetro;
            }
        } 
    }
}
