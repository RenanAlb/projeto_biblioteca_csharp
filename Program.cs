namespace SistemaBiblioteca
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("\n--- Inicializando Sistema de Biblioteca ---");
            Biblioteca minhaBiblioteca = new Biblioteca();

            Livro livro1 = new Livro("O Senhor dos Anéis", 1954, "J.R.R. Tolkien", "978-0618053267");
            Livro livro2 = new Livro("1984", 1949, "George Orwell", "978-0451524935");
            Revista revista1 = new Revista("National Geographic", 2023, 10, "Outubro");

            minhaBiblioteca.AdicionarItem(livro1);
            minhaBiblioteca.AdicionarItem(livro2);
            minhaBiblioteca.AdicionarItem(revista1);

            minhaBiblioteca.ExibirTodosItens();

            Membro membro1 = new Membro("Alice Silva");
            Membro membro2 = new Membro("Bruno Costa");

            minhaBiblioteca.RegistrarMembro(membro1);
            minhaBiblioteca.RegistrarMembro(membro2);

            minhaBiblioteca.ExibirTodosMembros();

            Console.WriteLine("\n--- Realizando Empréstimos ---");
            minhaBiblioteca.RealizarEmprestimo(membro1.IDMembro, livro1.ID);
            minhaBiblioteca.RealizarEmprestimo(membro2.IDMembro, revista1.ID);
            minhaBiblioteca.RealizarEmprestimo(membro1.IDMembro, livro1.ID);

            minhaBiblioteca.ExibirTodosItens();
            minhaBiblioteca.ExibirTodosMembros();

            Console.WriteLine("\n--- Realizando Devoluções ---");
            minhaBiblioteca.RealizarDevolucao(membro1.IDMembro, livro1.ID);

            minhaBiblioteca.ExibirTodosItens();
            minhaBiblioteca.ExibirTodosMembros();

            Console.WriteLine("\n--- Fim do Sistema de Biblioteca ---");
        }
    }
}
