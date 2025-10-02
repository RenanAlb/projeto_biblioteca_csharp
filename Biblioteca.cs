using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaBiblioteca
{
    public class Biblioteca
    {
        private List<ItemBiblioteca> _itens;
        private List<Membro> _membros;

        public Biblioteca()
        {
            _itens = new List<ItemBiblioteca>();
            _membros = new List<Membro>();
        }

        public void AdicionarItem(ItemBiblioteca item)
        {
            _itens.Add(item);
            Console.WriteLine($"\nItem adicionado à biblioteca: {item.Titulo}");
        }

        public void RemoverItem(int idItem)
        {
            ItemBiblioteca item = _itens.FirstOrDefault(i => i.ID == idItem);
            if (item != null)
            {
                _itens.Remove(item);
                Console.WriteLine($"\nItem removido da biblioteca: {item.Titulo}");
            }
            else
            {
                Console.WriteLine($"\nItem com ID {idItem} não encontrado");
            }
        }

        public void RegistrarMembro(Membro membro)
        {
            _membros.Add(membro);
            Console.WriteLine($"\nMembro registrado: {membro.Nome}");
        }

        public void RealizarEmprestimo(int idMembro, int idItem)
        {
            Membro membro = _membros.FirstOrDefault(m => m.IDMembro == idMembro);
            ItemBiblioteca item = _itens.FirstOrDefault(i => i.ID == idItem);

            if (membro != null && item != null)
            {
                membro.EmprestarItem(item);
            }
            else
            {
                Console.WriteLine($"\nErro: Membro (ID: {idMembro}) ou Item (ID: {idItem}) não encotrado");
            }
        }

        public void RealizarDevolucao(int idMembro, int idItem)
        {
            Membro membro = _membros.FirstOrDefault(m => m.IDMembro == idMembro);
            ItemBiblioteca item = _itens.FirstOrDefault(i => i.ID == idItem);

            if (membro != null && item != null)
            {
                membro.DevolverItem(item);
            }
            else
            {
                Console.WriteLine($"\nErro: Membro (ID: {idMembro}) ou Item (ID: {idItem}) não encontrado.");
            }
        }

        public void ExibirTodosItens()
        {
            Console.WriteLine($"\n--- Todos os Itens da Biblioteca ---");
            if (_itens.Count == 0)
            {
                Console.WriteLine("Nenhum item na biblioteca.");
            } 
            else
            {
                foreach (var item in _itens)
                {
                    item.ExibirDetalhes();
                }
            }
        }

        public void ExibirTodosMembros()
        {
            Console.WriteLine($"\n--- Todos os Membros da Biblioteca");

            if (_membros.Count == 0)
            {
                Console.WriteLine("Nenhum membro registrado.");
            }
            else
            {
                foreach (var membro in _membros)
                {
                    Console.WriteLine($"ID: {membro.IDMembro}, Nome: {membro.Nome}");
                    membro.ExibirItensEmprestados();
                }
            }
        }
    }
}
