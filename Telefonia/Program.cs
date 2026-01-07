using System.Globalization;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace Telefonia
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CartaoPrePago cartao;


            Console.Write("Digite o numero do titular: ");
            long numero = long.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            Console.Write("Digite o nome do titular: ");
            string nome = Console.ReadLine();
            Console.Write("Digite o saldo que deseja adicionar: ");
            double saldo = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            Console.Write("Deseja verificar seu saldo antes de ligar? (1 para sim/ 0 para nao) ");
            int resp = int.Parse(Console.ReadLine());
            cartao = new CartaoPrePago(numero, nome, saldo);

            if (resp == 1)
            {
                Console.Write(cartao);
            }
            Console.WriteLine();
            Console.Write("Deseja adicionar algum saldo? (1 para sim/ 0 para nao) ");
            resp = int.Parse(Console.ReadLine());

            if (resp == 1)
            {
                Console.Write("Digite o saldo que deseja adicionar: ");
                double vlr = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
                cartao.Recarregar(vlr);
                Console.Write("Dados atualizados: ");
                Console.Write(cartao);
            }
            Console.WriteLine();
            Console.Write("Quanto tempo voce fez de ligação? (minutos): ");
            double minutos = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            if (cartao.Consumir(minutos))
            {
                Console.WriteLine("Ligação efetuada com sucesso!");
                Console.WriteLine("Custo da ligação: R$ " + cartao.ValorLig(minutos).ToString("F2", CultureInfo.InvariantCulture));
            }
            else
            {

                Console.WriteLine("ERRO: Saldo insuficiente para realizar essa ligação.");
            }
            Console.WriteLine();
            Console.WriteLine("Dados finais do cartão:");
            Console.WriteLine(cartao);
        }
    }
}
