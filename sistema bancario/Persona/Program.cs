using System;

namespace Persona
{
    internal class Persona
    {
        private string _nombre;
        private int _edad;

        public string Nombre
        {
            get { return _nombre; }
            set { _nombre = value; }
        }

        public int Edad
        {
            get { return _edad; }
            set
            {
                if (value >= 0 && value <= 150)
                    _edad = value;
                else
                    Console.WriteLine("Edad inválida.");
            }
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Persona p = new Persona();

            p.Nombre = "Ana";
            p.Edad = 25;

            Console.WriteLine("Nombre: " + p.Nombre);
            Console.WriteLine("Edad: " + p.Edad);

            p.Edad = 200;
        }
    }
}