using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaBiblioteca
{
    public class Membro
    {
        public int IDMembro { get; private set; }
        public string Nome { get; set; }
        public List<ItemBiblioteca> ItensEmprestados { get; private set; }

        private static int _nextIDMembro = 1;

        public Membro(string nome)
        {
            IDMembro = _nextIDMembro++;
            Nome = nome;
            ItensEmprestados = new List<ItemBiblioteca>();
        }

        public void EmprestarItem(ItemBiblioteca item)
        {
            if (item.Disponivel)
            {
                ItensEmprestados.Add(item);
                item.Disponivel = false;
                Console.WriteLine($"\n{Nome} emprestou '{item.Titulo}'");
            } else
            {
                Console.WriteLine($"\n'{item.Titulo}' não está disponível para empréstimo");
            }
        }

        public void DevolverItem(ItemBiblioteca item)
        {
            if (ItensEmprestados.Remove(item))
            {
                item.Disponivel = true;
                Console.WriteLine($"\n{Nome} devolveu '{item.Titulo}'.");
            }
            else
            {
                Console.WriteLine($"\n{Nome} não possui '{item.Titulo}' emprestado.");
            }
        }

        public void ExibirItensEmprestados()
        {
            Console.WriteLine($"\n--- Itens Emprestados por {Nome} (ID: {IDMembro})");

            if (ItensEmprestados.Count == 0)
            {
                Console.WriteLine("Nenhum item emprestado.");
            } else
            {
                foreach (var item in ItensEmprestados)
                {
                    item.ExibirDetalhes();
                }
            }
        }
    }
}
