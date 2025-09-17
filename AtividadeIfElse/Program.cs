using System;

class Program
{
    static void Main(string[] args)
    {
        // --- Entrada em balada ---
        Console.WriteLine("=== Entrada em Balada ===");
        Console.Write("Digite sua idade: ");
        int idade = int.Parse(Console.ReadLine());

        Console.Write("Digite seu sexo (M/F): ");
        string sexo = Console.ReadLine().ToUpper();

        Console.Write("Possui ingresso? (true/false): ");
        bool ingresso = bool.Parse(Console.ReadLine());

        if ((ingresso && idade >= 18) || (sexo == "F" && idade >= 18))
        {
            Console.WriteLine("Pode entrar na balada!");
        }
        else
        {
            Console.WriteLine("Não pode entrar na balada.");
        }

        // --- Desconto no cinema ---
        Console.WriteLine("\n=== Desconto no Cinema ===");
        Console.Write("Digite sua idade: ");
        int idadeCinema = int.Parse(Console.ReadLine());

        Console.Write("É estudante? (true/false): ");
        bool estudante = bool.Parse(Console.ReadLine());

        if (idadeCinema < 12 || estudante || idadeCinema > 60)
        {
            Console.WriteLine("Você paga meia entrada.");
        }
        else
        {
            Console.WriteLine("Você paga inteira.");
        }

        // --- Acesso ao jogo online ---
        Console.WriteLine("\n=== Acesso ao Jogo Online ===");
        Console.Write("Digite sua idade: ");
        int idadeJogo = int.Parse(Console.ReadLine());

        Console.Write("Possui assinatura? (true/false): ");
        bool assinatura = bool.Parse(Console.ReadLine());

        if ((assinatura && idadeJogo > 16) || (!assinatura && idadeJogo > 18))
        {
            Console.WriteLine("Pode jogar!");
        }
        else
        {
            Console.WriteLine("Acesso negado.");
        }

        // --- Notas do aluno ---
        Console.WriteLine("\n=== Situação do Aluno ===");
        Console.Write("Digite a primeira nota: ");
        double nota1 = double.Parse(Console.ReadLine());

        Console.Write("Digite a segunda nota: ");
        double nota2 = double.Parse(Console.ReadLine());

        Console.Write("Digite a terceira nota: ");
        double nota3 = double.Parse(Console.ReadLine());

        double media = (nota1 + nota2 + nota3) / 3;

        if (media >= 7)
        {
            Console.WriteLine("Aluno aprovado!");
        }
        else if (media >= 5 && media < 7)
        {
            Console.WriteLine("Aluno em recuperação.");
        }
        else
        {
            Console.WriteLine("Aluno reprovado.");
        }
    }
}
