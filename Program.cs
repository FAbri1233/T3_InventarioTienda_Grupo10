using System;

class Program
{
    static void Main()
    {
        int opcion = 0;

        do
        {
            Console.WriteLine("=== SISTEMA DE INVENTARIO ===");
            Console.WriteLine("1. Registrar producto");
            Console.WriteLine("2. Mostrar productos");
            Console.WriteLine("3. Buscar producto");
            Console.WriteLine("4. Modificar producto");
            Console.WriteLine("5. Insertar producto");
            Console.WriteLine("6. Eliminar producto");
            Console.WriteLine("7. Ordenar productos");
            Console.WriteLine("8. Resumen");
            Console.WriteLine("9. Salir");
            Console.Write("Seleccione una opcion: ");

            opcion = int.Parse(Console.ReadLine());

            if (opcion == 1)
            {
                Console.WriteLine("Registrar producto");
            }
            else if (opcion == 2)
            {
                Console.WriteLine("Mostrar productos");
            }
            else if (opcion == 9)
            {
                Console.WriteLine("Saliendo del sistema...");
            }
            else
            {
                Console.WriteLine("Opcion aun no implementada");
            }

            Console.WriteLine();
        }
        while (opcion != 9);
    }
}