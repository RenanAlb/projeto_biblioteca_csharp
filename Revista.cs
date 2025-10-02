using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaBiblioteca
{
    public class Revista : ItemBiblioteca
    {
        public int Edicao { get; set; }
        public string MesPublicacao { get; set; }

        public Revista(string titulo, int anoPublicacao, int edicao, string mesPublicacao) : base(titulo, anoPublicacao)
        {
            Edicao = edicao;
            MesPublicacao = mesPublicacao;
        }

        public override void ExibirDetalhes()
        {
            base.ExibirDetalhes();
            Console.WriteLine($"Edição: {Edicao}");
            Console.WriteLine($"Mês de Publicação: {MesPublicacao}");
            Console.WriteLine($"Tipo: Revista");
        }
    }
}
