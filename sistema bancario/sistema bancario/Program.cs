using System;

namespace sistema_bancario
{
    internal class CuentaBancaria
    {
        private decimal _saldo;
        public readonly int IdCuenta;

        public CuentaBancaria(int id)
        {
            IdCuenta = id;
            _saldo = 0;
        }

        public void Depositar(decimal monto)
        {
            if (monto > 0)
                _saldo += monto;
        }

        public void Retirar(decimal monto)
        {
            if (monto > 0 && monto <= _saldo)
                _saldo -= monto;
            else
                Console.WriteLine("Saldo insuficiente.");
        }

        public decimal VerSaldo()
        {
            return _saldo;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            CuentaBancaria cuenta = new CuentaBancaria(1);

            cuenta.Depositar(1000);
            cuenta.Retirar(300);

            Console.WriteLine("Saldo actual: " + cuenta.VerSaldo());
        }
    }
}
