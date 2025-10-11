using Alura.ProdutosEletronicos;

internal class Laptop : Eletronico
{
    public void FichaTecnica(int ram, int ssd, int preco)
    {
        base.FichaTecnica("Laptop", ram, ssd, preco);
    }
}
