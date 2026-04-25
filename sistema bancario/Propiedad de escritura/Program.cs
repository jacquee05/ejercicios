using System;

namespace Propiedad_de_escritura
{
    internal class SoloEscritura
    {
        private string _dato;

        public string Dato
        {
            set { _dato = value; }
        }
        public void Mostrar()
        {
            Console.WriteLine("Dato guardado: " + _dato);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            SoloEscritura obj = new SoloEscritura();

            obj.Dato = "Hola mundo"; 

            obj.Mostrar(); 
        }
    }
}