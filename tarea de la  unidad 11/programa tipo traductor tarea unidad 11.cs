using System;
using System.Collections.Generic;

class Traductor
{
    static void Main(string[] args)
    {
        // Diccionario español -> inglés
        Dictionary<string, string> diccionario = new Dictionary<string, string>();

        // Palabras iniciales
        diccionario.Add("tiempo", "time");
        diccionario.Add("persona", "person");
        diccionario.Add("año", "year");
        diccionario.Add("día", "day");
        diccionario.Add("cosa", "thing");
        diccionario.Add("hombre", "man");
        diccionario.Add("mundo", "world");
        diccionario.Add("vida", "life");
        diccionario.Add("mano", "hand");
        diccionario.Add("parte", "part");
        diccionario.Add("niño", "child");
        diccionario.Add("ojo", "eye");
        diccionario.Add("mujer", "woman");
        diccionario.Add("lugar", "place");
        diccionario.Add("trabajo", "work");
        diccionario.Add("semana", "week");
        diccionario.Add("caso", "case");
        diccionario.Add("punto", "point");
        diccionario.Add("gobierno", "government");
        diccionario.Add("empresa", "company");

        int opcion;

        do
        {
            Console.WriteLine("\n==================== MENÚ ====================");
            Console.WriteLine("1. Traducir una frase");
            Console.WriteLine("2. Agregar palabras al diccionario");
            Console.WriteLine("0. Salir");
            Console.Write("Seleccione una opción: ");

            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    TraducirFrase(diccionario);
                    break;

                case 2:
                    AgregarPalabra(diccionario);
                    break;

                case 0:
                    Console.WriteLine("Saliendo del programa...");
                    break;

                default:
                    Console.WriteLine("Opción inválida.");
                    break;
            }

        } while (opcion != 0);
    }

    static void TraducirFrase(Dictionary<string, string> diccionario)
    {
        Console.Write("\nIngrese una frase en español: ");
        string frase = Console.ReadLine().ToLower();

        string[] palabras = frase.Split(' ');
        string traduccion = "";

        foreach (string palabra in palabras)
        {
            string palabraLimpia = palabra.Replace(".", "")
                                          .Replace(",", "")
                                          .Replace(";", "")
                                          .Replace(":", "");

            if (diccionario.ContainsKey(palabraLimpia))
            {
                traduccion += diccionario[palabraLimpia] + " ";
            }
            else
            {
                traduccion += palabra + " ";
            }
        }

        Console.WriteLine("\nTraducción parcial:");
        Console.WriteLine(traduccion);
    }

    static void AgregarPalabra(Dictionary<string, string> diccionario)
    {
        Console.Write("\nIngrese la palabra en español: ");
        string espanol = Console.ReadLine().ToLower();

        Console.Write("Ingrese la traducción en inglés: ");
        string ingles = Console.ReadLine().ToLower();

        if (!diccionario.ContainsKey(espanol))
        {
            diccionario.Add(espanol, ingles);
            Console.WriteLine("Palabra agregada correctamente.");
        }
        else
        {
            Console.WriteLine("La palabra ya existe en el diccionario.");
        }
    }
}