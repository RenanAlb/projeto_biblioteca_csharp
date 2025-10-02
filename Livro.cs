using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaBiblioteca
{
    public class Livro : ItemBiblioteca
    {
        public string Autor {  get; set; }
        public string ISBN { get; set; }
        public Livro(string titulo, int anoPublicacao, string autor, string isbn) : base(titulo, anoPublicacao)
        {
            Autor = autor;
            ISBN = isbn;
        }

        public override void ExibirDetalhes() {
            base.ExibirDetalhes();
            Console.WriteLine($"Autor: {Autor}");
            Console.WriteLine($"ISBN : {ISBN}");
            Console.WriteLine($"Tipo: Livro");
        }
    }
}
