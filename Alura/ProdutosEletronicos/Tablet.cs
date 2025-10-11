using Alura.ProdutosEletronicos;

internal class Tablet : Eletronico
{
    public void FichaTecnica(int ram, int ssd, int preco)
    {
        Eletronico eletronico = new Eletronico();
        eletronico.FichaTecnica("Tablet", ram, ssd, preco);
    }
}
