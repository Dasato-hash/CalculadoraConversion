
using System;
namespace CalculadoraConversion
{
    class Program
    {
        static void Main(string[] args)
        {

            //declaracion de variables
            double altura;
            string nombre;

            //bool estudiante;

            Console.WriteLine("\tBienvenido a su programa numero uno");
            Console.Write("Por favor coloque su nombre: ");

            nombre = Console.ReadLine();

            Console.Write("por favor indique su edad: ");
            var edad = int.Parse(Console.ReadLine());

            Console.Write("por favor indique su altura en metro: ");

            //uso del TryParse para convertir de string a un double
            altura = double.Parse(Console.ReadLine());
            //double.TryParse(altura, out double alt);


            // Convierta la respuesta de estudiante (string) a bool TryParse devolvera un false si no se colococa un 'true' y 'false'.

            Console.Write("indicar con 'true' (verdadero) o 'false' (falso) si usted es estudiante: ");
            string estudiante = Console.ReadLine();
            bool funciono = bool.TryParse(estudiante, out bool esEstudiante);

            Console.WriteLine("funciono la conversion de bool: " + funciono);

            //

            Console.WriteLine($"Su nombre es: {nombre}");
            Console.WriteLine($"Su edad es: {edad}");
            Console.WriteLine($"Su altura es: {altura}");
            Console.WriteLine($"Es estudiante: {esEstudiante}");


            //conversiones de edad (int) a double

            double valor = edad;


            Console.WriteLine("el tipo de dato valor ahora es un topo de dato: " + valor.GetType());

            //Console.WriteLine("el tipo de dato string de altura ahora es un tipo de dato: "+ altura.GetType());

            Console.WriteLine("su edad en meses es = " + (edad * 12));


        }
    }
}