using System;

public class Curso
{
    public string nome;
    public int cargaHoraria;

    // Construtor 1
    public Curso(string nome)
    {
        this.nome = nome;
        this.cargaHoraria = 40;
    }

    // Construtor 2
    public Curso(string nome, int cargaHoraria)
    {
        this.nome = nome;
        this.cargaHoraria = cargaHoraria;
    }

    public void ExibirDados()
    {
        Console.WriteLine("Curso: " + nome);
        Console.WriteLine("Carga Horária: " + cargaHoraria);
        Console.WriteLine();
    }

    ~Curso()
    {
        Console.WriteLine("Curso " + nome + " removido da memória.");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Curso c1 = new Curso("Dança com Lisa");
        Curso c2 = new Curso("Vocal com Rosé", 60);

        c1.ExibirDados();
        c2.ExibirDados();

        Console.WriteLine("Cursos criados com sucesso!");
    }
}