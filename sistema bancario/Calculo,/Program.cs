using System;

namespace calculo_persona
{
    class Rectangulo
    {
        public double Ancho { get; set; }
        public double Alto { get; set; }

        public double Perimetro
        {
            get { return 2 * (Ancho + Alto); }
        }
    }
    class Persona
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
                    Console.WriteLine("Edad inválida");
            }
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Rectangulo r = new Rectangulo();
            r.Ancho = 4;
            r.Alto = 2;

            Console.WriteLine("Perímetro: " + r.Perimetro);

            Persona p = new Persona();
            p.Nombre = "Ana";
            p.Edad = 30;

            Console.WriteLine("Nombre: " + p.Nombre);
            Console.WriteLine("Edad: " + p.Edad);
        }
    }
}