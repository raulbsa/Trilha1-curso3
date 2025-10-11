// Atividades do curso 3

//using Alura.Filmes;

//List<Filme> filmes = new List<Filme>();
//// .Split(", "): divide a string em partes, usando ", " como separador. Isso gera um array
//// .ToList(): converte esse array em uma List<string>
//Filme filme1 = new Filme("Shrek", 90, "Shrek, Burro, Fiona".Split(", ").ToList());
//Filme filme2 = new Filme("A maldição de Chucky", 100, "Chucky, Tiffany, Nica".Split(", ").ToList());
//Filme filme3 = new Filme("Kimetsu no yaiba", 150, "Tanjiro, Muzan, Tokito".Split(", ").ToList());

//filme1.DetalhesDoFilme();
//filme2.DetalhesDoFilme();
//filme3.DetalhesDoFilme();

///////////////////////////////////////////////////////////////////////////////////////////////
//using VideoA = VideoFlix.PlataformaA.Video;
//using VideoB = VideoFlix.PlataformaB.Video;

//VideoA video1 = new VideoA();
//VideoB video2 = new VideoB();

//video1.Retorno();
//video2.Retorno();

///////////////////////////////////////////////////////////////////////////////////////////////
//using Alura.Pet;

//Pet pet = new Pet();
//pet.DetalhesDoPet();

///////////////////////////////////////////////////////////////////////////////////////////////
//using Alura.Calculadora;

//Operacoes calculadora = new Operacoes();

///////////////////////////////////////////////////////////////////////////////////////////////
//FuncionarioAnalista funcionario1 = new FuncionarioAnalista("Raul", 1200);
//funcionario1.Executar();

//FuncionarioGerente funcionario2 = new FuncionarioGerente("Ana", 5000);
//funcionario2.Executar();

//FuncionarioProgramador funcionario3 = new FuncionarioProgramador("Pedro", 6000);
//funcionario3.Executar();

///////////////////////////////////////////////////////////////////////////////////////////////
//Ave passaro = new Ave();
//Mamifero cachorro = new Mamifero();
//Peixe peixe = new Peixe();
//passaro.EmitirSom();
//cachorro.EmitirSom();
//peixe.EmitirSom();

///////////////////////////////////////////////////////////////////////////////////////////////
//Laptop laptop = new Laptop();
//laptop.FichaTecnica(12, 512, 4000);
//Smartphone smartphone = new Smartphone();
//smartphone.FichaTecnica(8, 256, 2500);
//Tablet tablet = new Tablet();
//tablet.FichaTecnica(6, 128, 1500);

///////////////////////////////////////////////////////////////////////////////////////////////
//using Alura.Formas;

//Circulo circulo = new Circulo();
//Retangulo retangulo = new Retangulo();

///////////////////////////////////////////////////////////////////////////////////////////////
using Alura.Notificacao;

Email email = new Email();
email.ExibirNotificacao();

Sms sms = new Sms();
sms.ExibirNotificacao();
