namespace Alura.ProdutosEletronicos;

internal class Eletronico
{
    public void FichaTecnica(string tipo, int ram, int ssd, int preco)
    {
        Console.WriteLine($"Produto: {tipo}");
        Console.WriteLine($"Memória RAM: {ram}GB");
        Console.WriteLine($"Armazenamento: {ssd}GB");
        Console.WriteLine($"Preço: R${preco},00\n");
    }
}
