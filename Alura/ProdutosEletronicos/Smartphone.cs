using Alura.ProdutosEletronicos;

internal class Smartphone : Eletronico
{
    public void FichaTecnica(int ram, int ssd, int preco)
    {
        base.FichaTecnica("Smartphone", ram, ssd, preco);
    }
}
