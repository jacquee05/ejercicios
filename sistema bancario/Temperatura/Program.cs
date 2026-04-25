using System;

namespace Temperatura
{
    internal class Temperatura
    {
        private double _valor;

        public double Valor
        {
            get { return _valor; }
            set
            {
                if (value > -273)
                    _valor = value;
                else
                    Console.WriteLine("Temperatura inválida (no puede ser menor a -273).");
            }
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Temperatura t = new Temperatura();

            t.Valor = 25;
            Console.WriteLine("Temperatura: " + t.Valor);

            t.Valor = -300; 
        }
    }
}
