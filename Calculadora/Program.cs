using System;
using System.Collections.Generic;

namespace Calculadora
{
    class Program
    {
        static void Main(string[] args)
        {
            Queue<Operacoes> filaOperacoes = new Queue<Operacoes>();
            Stack<decimal> pilhaResultados = new Stack<decimal>();

            // Use 'm' para indicar que os números são do tipo decimal
            filaOperacoes.Enqueue(new Operacoes { valorA = 14m, valorB = 8m, operador = '-' });
            filaOperacoes.Enqueue(new Operacoes { valorA = 5m, valorB = 6m, operador = '*' });
            filaOperacoes.Enqueue(new Operacoes { valorA = 2147483647m, valorB = 2m, operador = '+' });
            filaOperacoes.Enqueue(new Operacoes { valorA = 18m, valorB = 3m, operador = '/' });

            Calculadora calculadora = new Calculadora();

            while (filaOperacoes.Count > 0)
            {
                Operacoes operacao = filaOperacoes.Dequeue();
                calculadora.calcular(operacao);

                // imprime operação atual
                Console.WriteLine($"{operacao.valorA} {operacao.operador} {operacao.valorB} = {operacao.resultado}");

                // adiciona resultado na pilha
                pilhaResultados.Push(operacao.resultado);

                // imprime lista restante de operações
                if (filaOperacoes.Count > 0)
                {
                    Console.WriteLine("Próximas operações na fila:");
                    foreach (var op in filaOperacoes)
                    {
                        Console.WriteLine($"{op.valorA} {op.operador} {op.valorB}");
                    }
                    Console.WriteLine();
                }
            }

            // imprime pilha final
            Console.WriteLine("\nResultados armazenados na pilha:");
            foreach (var resultado in pilhaResultados)
            {
                Console.WriteLine(resultado);
            }
        }
    }
}
