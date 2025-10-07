using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;


/*
 Utilizando os conceitos e práticas apresentadas até o momento, 
 desenvolva um software para controlar fila de 15 pacientes de um hospital usando somente um array. 
 O sistema deve colocar os pacientes preferenciais em primeiro na fila.


Seus software deve ter um menu de opções para:


Cadastrar o paciente na fila.

Listar os pacientes da fila.

Atender os pacientes da fila.

Alterar os dados cadastrais do paciênte.


E para sair do software deve ser digitado a letra q para sair. 

Entrega individual. código no git com repositório publico. 

Postar o link do repositório na atividade.

Apresentação no dia 02/10/2025
 
 */
namespace app_fila
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string opc;
            string q;
            Paciente[] fila = new Paciente[15];
            Console.WriteLine("Bem vindo(a) ao sistema. Selecione uma das opções: \n1- Cadastro\n 2-Listar pacientes\n 3-Atender Paciente\n 4-Alterar dados\n q-Sair do programa");
             opc = Console.ReadLine();
            //q = Console.ReadLine();
            //do {
                switch (opc)
                {
                    case "1":
                    string nome;
                    string idade;
                    string sexo;
                    string logradouro;  
                    string telefone;
                   
                    Console.WriteLine("Vamos realizar seu cadastro, siga as instruções:");
                    Console.WriteLine("Digite seu nome:");
                    nome = Console.ReadLine();
                    Console.WriteLine("Digite sua idade:");
                    idade = Console.ReadLine();
                    Console.WriteLine("Digite seu sexo:");
                    sexo = Console.ReadLine();
                    Console.WriteLine("Digite seu logradouro:");
                    logradouro = Console.ReadLine();
                    Console.WriteLine("Digite seu telefone:");
                    telefone = Console.ReadLine();
                    Console.WriteLine("Prioridade?");

                    fila[fila.Length - 1] = new Paciente();

                    break;

                    case "2":
                        Console.WriteLine();
                    int pacientes = fila.Length;
                           // for (int pacientes] = 0; pacientes <= 15; pacientes++)
                        //{
                         Console.WriteLine(pacientes);
                        //};
                        break;

                    case "3":
                        break;
                    case "4":
                        break;
                    case "q":
                        break;
                }
            //} while(opc != q);











            fila[0] = new Paciente();
            fila[1] = new Paciente();
            fila[2] = new Paciente();
            fila[3] = new Paciente();
            fila[4] = new Paciente();
            fila[5] = new Paciente();
            fila[6] = new Paciente();
            fila[7] = new Paciente();
            fila[8] = new Paciente();
            fila[9] = new Paciente();
            fila[10] = new Paciente();
            fila[11] = new Paciente();
            fila[12] = new Paciente();
            fila[13] = new Paciente();
            fila[14] = new Paciente();

            Paciente paciente = new Paciente();
            
            
            
        }
    }
}
