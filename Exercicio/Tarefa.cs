using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercicio
{
    public abstract class Tarefa
    {   
            public string Descricao { get; protected set; }
            public bool Concluida { get; protected set; }

            public Tarefa(string descricao)
            {
                Descricao = descricao;
                Concluida = false;
            }

            public void MarcarComoConcluida()
            {
                Concluida = true;
            }

            public virtual void ExibirDados()
            {
                Console.WriteLine($"Descrição: {Descricao}");
                Console.WriteLine($"Concluída: {Concluida}");
            }
        }
    }

