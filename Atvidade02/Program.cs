using System;

public class Aluno
{
    public string nome;

    public static int totalAlunos = 0;

    public Aluno(string nome)
    {
        this.nome = nome;
        totalAlunos++;
    }

    public static void ExibirTotalAlunos()
    {
        Console.WriteLine("Total de alunos: " + totalAlunos);
    }
}

class Program
{
    static void Main(string[] args)
    {
        Aluno a1 = new Aluno("Jennie");
        Aluno a2 = new Aluno("Lisa");
        Aluno a3 = new Aluno("Rosé");

        Console.WriteLine("Alunos cadastrados:");
        Console.WriteLine(a1.nome);
        Console.WriteLine(a2.nome);
        Console.WriteLine(a3.nome);

        Aluno.ExibirTotalAlunos();
    }
}