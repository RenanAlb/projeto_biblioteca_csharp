using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaBiblioteca
{
    public abstract class ItemBiblioteca
    {
        public int ID { get; private set; }
        public string Titulo { get; set; }
        public int AnoPublicacao { get; set; }
        public bool Disponivel { get; set; }

        private static int _nextID = 1;

        public ItemBiblioteca(string titulo, int anoPublicacao)
        {
            ID = _nextID++;
            Titulo = titulo;
            AnoPublicacao = anoPublicacao;
            Disponivel = true;
        }

        public virtual void ExibirDetalhes()
        {
            Console.WriteLine($"\n--- Detalhes do Item ---");
            Console.WriteLine($"ID: {ID}");
            Console.WriteLine($"Título: {Titulo}");
            Console.WriteLine($"Ano de Publicação: {AnoPublicacao}");
            Console.WriteLine($"Disponível: {(Disponivel ? "Sim" : "Não")}");
        }
    }
}
