using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercicio
{
    internal class Program
    {
            static void Main(string[] args)
            {
                Tarefa tarefa1 = new TarefaPessoal(
                    "Arrumar o quarto",
                    "Casa"
                );

                Tarefa tarefa2 = new TarefaEscolar(
                    "Entregar trabalho",
                    "História",
                    new DateTime(2026, 12, 10)
                );

                Console.WriteLine("--- TAREFA PESSOAL ---");
                tarefa1.ExibirDados();

                Console.WriteLine();

                Console.WriteLine("--- TAREFA ESCOLAR ---");
                tarefa2.ExibirDados();

                tarefa1.MarcarComoConcluida();

                Console.WriteLine();
                Console.WriteLine("--- APÓS CONCLUIR ---");

                tarefa1.ExibirDados();
            }
        }
    }

