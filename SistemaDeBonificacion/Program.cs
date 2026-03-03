using System;

namespace SistemaDeBonificacion
{
    class Program
    {
        static void Main(string[] args)
        {
            //declarar variables
            double salario, bonoPorCalificacion, bonoAntiguedad, bonoTotal, antiguedad;
            int calificacion;
            string nombreApellido;

            bonoPorCalificacion = 0;

            Console.WriteLine("¿Cual es su nombre y apellido");
            nombreApellido = Console.ReadLine();

            Console.WriteLine("¿Cual es su salario mensual");
            salario = double.Parse(Console.ReadLine());

            Console.WriteLine("¿Cual es su calificacion de desempeño del 1-5?");
            calificacion = int.Parse(Console.ReadLine());

            Console.WriteLine("¿Que tiempo tiene laborando en la empresa?");
            antiguedad = double.Parse(Console.ReadLine());

            switch (calificacion)
            {
                case 5:
                    bonoPorCalificacion = salario * 0.25;
                    break;
                case 4:
                    bonoPorCalificacion = salario * 0.15;
                    break;
                case 3:
                    bonoPorCalificacion = salario * 0.10;
                    break;
                case 2:
                    bonoPorCalificacion = salario * 0;
                    break;
                case 1:
                    bonoPorCalificacion = salario * 0;
                    break;
            }

            if (antiguedad < 5)
            {
                antiguedad = 0;
            }


            bonoAntiguedad = (antiguedad / 5) * salario * 0.05;
            bonoTotal = bonoPorCalificacion + bonoAntiguedad;

            Console.WriteLine("Nombre: " + nombreApellido);
            Console.WriteLine("Salario mensual: " + salario);
            Console.WriteLine("Bono de desempeño: " + bonoPorCalificacion);
            Console.WriteLine("Bono de antiguedad: " + bonoAntiguedad);
            Console.WriteLine("Bonificacion total: " + bonoTotal);

            Console.ReadKey();
        }

    }
}