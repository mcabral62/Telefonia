

namespace Telefonia
{
    internal class CartaoPrePago
    {
        public long Numero { get; private set; }
        public string Titular { get; set; }
        public double Saldo { get; private set; }

        private const double CustoMin = 0.90;

        public CartaoPrePago(long numero, string titular)
        {
            Numero = numero;
            Titular = titular;
        }

        public CartaoPrePago(long numero, string titular, double saldo) : this(numero, titular)
        {
            Saldo = saldo;
        }

        public double Recarregar(double quantia)
        {
            if (quantia > 0)
            {
                return Saldo += quantia;
            }
            return Saldo;
        }
        public bool Consumir(double min)
        {
            double valorReal = min * CustoMin;

            if (Saldo >= valorReal)
            {
                Saldo -= valorReal;
                return true;
            }
            else
            {
                return false;
            }
        }
        public double ValorLig(double duracao)
        {
            return duracao * CustoMin;
        }
        public override string ToString()
        {
            return $"Numero: {Numero} , Titular: {Titular} , Saldo: R$  {Saldo:F2}";
        }
    }
}
