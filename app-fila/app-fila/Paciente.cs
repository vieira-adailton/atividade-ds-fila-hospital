using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace app_fila
{
    internal class Paciente
    {
        private string nome;
        private int idade;
        private string sexo;
        private string logradouro;
        private string telefone;
        private string email;
        private string categoria;
        private string grau;

        public void RecebeNome()
        {
            nome = this.nome;
            Console.ReadLine();
        }

        public void RecebeIdade()
        {
            idade = this.idade;
            Console.ReadLine();
        }
        public void RecebeSexo()
        {
            sexo = this.sexo;
            Console.ReadLine();
        }
        public void RecebeLogradouro()
        {
            logradouro = this.logradouro;
            Console.ReadLine();
        }

        public void RecebeTelefone()
        {
            telefone = this.telefone;
            Console.ReadLine();
        }

        public void RecebeEmail()
        {
            email = this.email;
            Console.ReadLine();
        }

        public void RecebeCategoria()
        {
            categoria = this.categoria;
            Console.ReadLine();
        }

        public void RecebeGrau()
        {
            grau = this.grau;
            Console.ReadLine();
        }
    }
}
