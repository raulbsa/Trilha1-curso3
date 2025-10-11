namespace Alura.Notificacao;

internal class Email : INotificavel
{
    public Email()
    {
        Console.WriteLine("...");
    }
    public string EnviarNotificacao { get; set; }
    public void ExibirNotificacao()
    {
        Console.WriteLine("Você recebeu um novo email... ");
    }

}
