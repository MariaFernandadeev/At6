using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividade6
{
    using System;


    namespace AtividadeUsuario
    {
        // Classe pública Usuario
        public class Usuario
        {

            // Atributos privados

            private string nome;
            private int altura;
            private string rg;

            // Construtor
            public Usuario(string nomeUsuario, int alturaUsuario, string rgUsuario)
            {
                nome = nomeUsuario;
                altura = alturaUsuario;
                rg = rgUsuario;
            }

            // Método público que retorna o nome formatado
            public string RetornaNome()
            {
                return "O nome do usuário é: " + nome;
            }

            // Método para exibir informações completas
            public void ExibirInformacoes()
            {
                Console.WriteLine("Nome: " + nome);
                Console.WriteLine("Altura: " + altura + " cm");
                Console.WriteLine("RG: " + rg);
            }
        }

        // Classe principal para testar
        internal class Program
        {
            static void Main(string[] args)
            {

                // Criando um objeto Usuario
                Usuario usuario1 = new Usuario("Thiago", 172, "123456789");

                // Chamando o método para exibir o nome
                Console.WriteLine(usuario1.RetornaNome());

                // Chamando o novo método para exibir todas as informações
                usuario1.ExibirInformacoes();

                Console.ReadKey();
            }
        }
    }
}