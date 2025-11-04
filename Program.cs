using System;
using System.Collections.Generic;

namespace EjerciciosClase4
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("\n===== Ejercicios Clase 4 (1-10) =====");
                Console.WriteLine("1) Promedio de 10 exámenes");
                Console.WriteLine("2) Mayores y menores de edad (20 personas)");
                Console.WriteLine("3) Nombre más corto y más largo");
                Console.WriteLine("4) Lista de supermercado");
                Console.WriteLine("5) Matriz 5x5 con 'I' y 'P'");
                Console.WriteLine("6) Cabina de pago: temperaturas mayo (5x7)");
                Console.WriteLine("7) Tablas del 0 al 9 (cabeceras)");
                Console.WriteLine("8) Busca las 'X' (10x10)");
                Console.WriteLine("9) Diccionario de calificaciones");
                Console.WriteLine("10) Cola de atención bancaria");
                Console.WriteLine("0) Salir");
                Console.Write("Elegí una opción: ");

                string opcionElegida = Console.ReadLine();
                Console.WriteLine();

                if (opcionElegida == "0") break;

                if (opcionElegida == "1") EjecutarEjercicio1_PromedioDeDiezExamenes();
                else if (opcionElegida == "2") EjecutarEjercicio2_MayoresYMenoresDeEdad();
                else if (opcionElegida == "3") EjecutarEjercicio3_NombreMasCortoYMasLargo();
                else if (opcionElegida == "4") EjecutarEjercicio4_ListaDeSupermercado();
                else if (opcionElegida == "5") EjecutarEjercicio5_MatrizIPCincoPorCinco();
                else if (opcionElegida == "6") EjecutarEjercicio6_TemperaturasDeMayoCincoSemanas();
                else if (opcionElegida == "7") EjecutarEjercicio7_TablasDeMultiplicarConCabeceras();
                else if (opcionElegida == "8") EjecutarEjercicio8_BuscarLasXDiezPorDiez();
                else if (opcionElegida == "9") EjecutarEjercicio9_DiccionarioDeCalificaciones();
                else if (opcionElegida == "10") EjecutarEjercicio10_ColaDeAtencionBancaria();
                else Console.WriteLine("Opción no válida.");

                Console.WriteLine("\nEnter para volver al menú...");
                Console.ReadLine();
                Console.Clear();
            }
        }

        // 1) Promedio de 10 exámenes
        static void EjecutarEjercicio1_PromedioDeDiezExamenes()
        {
            double sumaDeNotas = 0;
            for (int indiceNota = 1; indiceNota <= 10; indiceNota++)
            {
                Console.Write("Ingresá la nota " + indiceNota + ": ");
                double notaIngresada = Convert.ToDouble(Console.ReadLine());
                sumaDeNotas = sumaDeNotas + notaIngresada;
            }
            double promedioDeNotas = sumaDeNotas / 10;
            Console.WriteLine("El promedio es: " + promedioDeNotas);
        }

        // 2) Mayores y menores de edad (20 personas)
        static void EjecutarEjercicio2_MayoresYMenoresDeEdad()
        {
            int cantidadDeMayores = 0;
            int cantidadDeMenores = 0;
            for (int numeroPersona = 1; numeroPersona <= 20; numeroPersona++)
            {
                Console.Write("Ingresá la edad de la persona " + numeroPersona + ": ");
                int edadIngresada = Convert.ToInt32(Console.ReadLine());
                if (edadIngresada >= 18)
                {
                    cantidadDeMayores = cantidadDeMayores + 1;
                }
                else
                {
                    cantidadDeMenores = cantidadDeMenores + 1;
                }
            }
            Console.WriteLine("Mayores de edad: " + cantidadDeMayores);
            Console.WriteLine("Menores de edad: " + cantidadDeMenores);
        }

        // 3) Nombre más corto y más largo
        static void EjecutarEjercicio3_NombreMasCortoYMasLargo()
        {
            string nombreMasCorto = "";
            string nombreMasLargo = "";
            bool esElPrimerNombre = true;

            while (true)
            {
                Console.Write("Ingresá un nombre (o 'fin' para terminar): ");
                string nombreIngresado = Console.ReadLine();
                if (nombreIngresado.ToLower() == "fin") break;
                if (string.IsNullOrWhiteSpace(nombreIngresado)) continue;

                if (esElPrimerNombre)
                {
                    nombreMasCorto = nombreIngresado;
                    nombreMasLargo = nombreIngresado;
                    esElPrimerNombre = false;
                }
                else
                {
                    if (nombreIngresado.Length < nombreMasCorto.Length)
                    {
                        nombreMasCorto = nombreIngresado;
                    }
                    if (nombreIngresado.Length > nombreMasLargo.Length)
                    {
                        nombreMasLargo = nombreIngresado;
                    }
                }
            }

            if (esElPrimerNombre)
            {
                Console.WriteLine("No se ingresaron nombres.");
            }
            else
            {
                Console.WriteLine("El nombre más corto es: " + nombreMasCorto);
                Console.WriteLine("El nombre más largo es: " + nombreMasLargo);
            }
        }

        // 4) Lista de supermercado
        static void EjecutarEjercicio4_ListaDeSupermercado()
        {
            List<string> listaDeComprasBase = new List<string>() { "leche", "pan", "arroz", "huevos", "aceite" };
            List<string> productosExtraComprados = new List<string>();

            Console.WriteLine("Lista base: " + string.Join(", ", listaDeComprasBase));
            while (true)
            {
                Console.Write("Ingresá un producto comprado (o 'fin' para terminar): ");
                string productoComprado = Console.ReadLine().ToLower();
                if (productoComprado == "fin") break;
                if (string.IsNullOrWhiteSpace(productoComprado)) continue;

                if (listaDeComprasBase.Contains(productoComprado))
                {
                    listaDeComprasBase.Remove(productoComprado);
                }
                else
                {
                    productosExtraComprados.Add(productoComprado);
                }
            }

            Console.WriteLine("Productos que no se compraron (quedaron pendientes): " + (listaDeComprasBase.Count > 0 ? string.Join(", ", listaDeComprasBase) : "—"));
            Console.WriteLine("Productos extra que no estaban en la lista: " + (productosExtraComprados.Count > 0 ? string.Join(", ", productosExtraComprados) : "—"));
        }

        // 5) Matriz 5x5 con 'I' en posiciones impares y 'P' en pares (según suma de fila+columna, 1-based)
        static void EjecutarEjercicio5_MatrizIPCincoPorCinco()
        {
            char[,] matrizIP = new char[5, 5];
            for (int indiceFila = 0; indiceFila < 5; indiceFila++)
            {
                for (int indiceColumna = 0; indiceColumna < 5; indiceColumna++)
                {
                    int sumaDePosiciones = (indiceFila + 1) + (indiceColumna + 1);
                    if (sumaDePosiciones % 2 == 0)
                    {
                        matrizIP[indiceFila, indiceColumna] = 'P';
                    }
                    else
                    {
                        matrizIP[indiceFila, indiceColumna] = 'I';
                    }
                }
            }

            for (int indiceFila = 0; indiceFila < 5; indiceFila++)
            {
                for (int indiceColumna = 0; indiceColumna < 5; indiceColumna++)
                {
                    Console.Write(matrizIP[indiceFila, indiceColumna] + " ");
                }
                Console.WriteLine();
            }
        }

        // 6) Temperaturas de mayo en una matriz 5x7 (lunes a domingo)
        static void EjecutarEjercicio6_TemperaturasDeMayoCincoSemanas()
        {
            int[,] temperaturasDeMayo = new int[5, 7];
            Random generadorAleatorio = new Random();
            int contadorDeDias = 1;

            for (int numeroSemana = 0; numeroSemana < 5; numeroSemana++)
            {
                for (int numeroDia = 0; numeroDia < 7; numeroDia++)
                {
                    if (contadorDeDias <= 31)
                    {
                        temperaturasDeMayo[numeroSemana, numeroDia] = generadorAleatorio.Next(10, 40);
                        contadorDeDias = contadorDeDias + 1;
                    }
                    else
                    {
                        temperaturasDeMayo[numeroSemana, numeroDia] = -1; // fuera de mayo
                    }
                }
            }

            for (int numeroSemana = 0; numeroSemana < 5; numeroSemana++)
            {
                Console.Write("Semana " + (numeroSemana + 1) + ": ");
                for (int numeroDia = 0; numeroDia < 7; numeroDia++)
                {
                    if (temperaturasDeMayo[numeroSemana, numeroDia] != -1)
                    {
                        Console.Write(temperaturasDeMayo[numeroSemana, numeroDia].ToString().PadLeft(3) + " ");
                    }
                    else
                    {
                        Console.Write(" -- ");
                    }
                }
                Console.WriteLine();
            }
        }

        // 7) Tablas de multiplicar con cabeceras 0..9
        static void EjecutarEjercicio7_TablasDeMultiplicarConCabeceras()
        {
            for (int numeroFila = 0; numeroFila <= 9; numeroFila++)
            {
                for (int numeroColumna = 0; numeroColumna <= 9; numeroColumna++)
                {
                    int resultado = numeroFila * numeroColumna;
                    Console.Write(resultado.ToString().PadLeft(4));
                }
                Console.WriteLine();
            }
        }

        // 8) Busca las 'X' en una matriz 10x10 (muestra dónde quedaron)
        static void EjecutarEjercicio8_BuscarLasXDiezPorDiez()
        {
            char[,] tableroDiezPorDiez = new char[10, 10];
            Random generador = new Random();

            for (int posicionFila = 0; posicionFila < 10; posicionFila++)
            {
                for (int posicionColumna = 0; posicionColumna < 10; posicionColumna++)
                {
                    int numeroSuerte = generador.Next(0, 5); // 1 de cada 5 aprox será X
                    if (numeroSuerte == 0)
                    {
                        tableroDiezPorDiez[posicionFila, posicionColumna] = 'X';
                    }
                    else
                    {
                        tableroDiezPorDiez[posicionFila, posicionColumna] = '*';
                    }
                }
            }

            for (int posicionFila = 0; posicionFila < 10; posicionFila++)
            {
                for (int posicionColumna = 0; posicionColumna < 10; posicionColumna++)
                {
                    Console.Write(tableroDiezPorDiez[posicionFila, posicionColumna] + " ");
                }
                Console.WriteLine();
            }
        }

        // 9) Diccionario de calificaciones (alumno -> nota). Muestra promedio y mejor alumno.
        static void EjecutarEjercicio9_DiccionarioDeCalificaciones()
        {
            Dictionary<string, double> calificacionesPorAlumno = new Dictionary<string, double>();

            while (true)
            {
                Console.Write("Ingresá el nombre del alumno (o 'fin' para terminar): ");
                string nombreDelAlumno = Console.ReadLine();
                if (nombreDelAlumno.ToLower() == "fin") break;
                if (string.IsNullOrWhiteSpace(nombreDelAlumno)) continue;

                Console.Write("Ingresá la nota (0 a 10): ");
                double notaDelAlumno = Convert.ToDouble(Console.ReadLine());

                if (!calificacionesPorAlumno.ContainsKey(nombreDelAlumno))
                {
                    calificacionesPorAlumno.Add(nombreDelAlumno, notaDelAlumno);
                }
                else
                {
                    calificacionesPorAlumno[nombreDelAlumno] = notaDelAlumno; // actualiza si ya existía
                }
            }

            if (calificacionesPorAlumno.Count == 0)
            {
                Console.WriteLine("No se cargaron calificaciones.");
            }
            else
            {
                double sumaDeNotas = 0;
                string nombreDelMejorAlumno = "";
                double mejorNotaDelCurso = -1;

                foreach (var parAlumnoNota in calificacionesPorAlumno)
                {
                    sumaDeNotas = sumaDeNotas + parAlumnoNota.Value;
                    if (parAlumnoNota.Value > mejorNotaDelCurso)
                    {
                        mejorNotaDelCurso = parAlumnoNota.Value;
                        nombreDelMejorAlumno = parAlumnoNota.Key;
                    }
                }

                double promedioDelCurso = sumaDeNotas / calificacionesPorAlumno.Count;
                Console.WriteLine("Promedio del curso: " + promedioDelCurso);
                Console.WriteLine("Mejor alumno: " + nombreDelMejorAlumno + " con nota " + mejorNotaDelCurso);
            }
        }

        // 10) Simulador de cola de atención bancaria
        static void EjecutarEjercicio10_ColaDeAtencionBancaria()
        {
            Queue<string> colaDeClientes = new Queue<string>();
            while (true)
            {
                Console.Write("Ingresá el nombre del cliente (o 'fin' para atender): ");
                string nombreDelCliente = Console.ReadLine();
                if (nombreDelCliente.ToLower() == "fin") break;
                if (!string.IsNullOrWhiteSpace(nombreDelCliente)) colaDeClientes.Enqueue(nombreDelCliente);
            }

            if (colaDeClientes.Count == 0)
            {
                Console.WriteLine("No hay clientes en la cola.");
            }
            else
            {
                while (colaDeClientes.Count > 0)
                {
                    string clienteAtendido = colaDeClientes.Dequeue();
                    Console.WriteLine("Atendiendo a: " + clienteAtendido + ". Quedan: " + colaDeClientes.Count);
                }
                Console.WriteLine("No quedan clientes en la cola.");
            }
        }
    }
}
