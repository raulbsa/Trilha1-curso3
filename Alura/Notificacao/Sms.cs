namespace Alura.Notificacao;

internal class Sms : INotificavel
{
    public Sms()
    {
        Console.WriteLine("...");
    }
    public string EnviarNotificacao { get; set; }
    public void ExibirNotificacao()
    {
        Console.WriteLine("Você recebeu uma nova mensagem sms... ");
    }

}
