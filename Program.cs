using System;
using System.Runtime.Serialization.Formatters;

class Program
{
    static void Main()
    {
        // Arrays del inventario
        string[] codigos = new string[100];
        string[] nombres = new string[100];
        double[] precios = new double[100];
        int[] stock = new int[100];

        int cantidadProductos = 0;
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

            // Aquí irán las opciones
            if (opcion == 1)
            {
                if (cantidadProductos < 100)
                {
                     Console.Write("Ingrese codigo del producto: ");
                     codigos[cantidadProductos] = Console.ReadLine();
                     while (codigos[cantidadProductos] == "")
                    {
                        Console.Write("El codigo no puede estar vacio. Ingrese codigo: ");
                        codigos[cantidadProductos] = Console.ReadLine();
                    }
                    Console.Write("Ingrese nombre del producto: ");
                    nombres[cantidadProductos] = Console.ReadLine();

                    Console.Write("Ingrese precio del producto: ");
                    precios[cantidadProductos] = double.Parse(Console.ReadLine());

                    while (precios[cantidadProductos] < 0)
                    {
                        Console.Write("El precio no puede ser negativo. Ingrese precio: ");
                        precios[cantidadProductos] = double.Parse(Console.ReadLine());
                    }

                    Console.Write("Ingrese stock del producto: ");
                    stock[cantidadProductos] = int.Parse(Console.ReadLine());
                    
                    while (stock[cantidadProductos] < 0)
                    {
                        Console.Write("El stock no puede ser negativo. Ingrese stock: ");
                        stock[cantidadProductos] = int.Parse(Console.ReadLine());
                    }
                    
                    cantidadProductos++;

                    Console.WriteLine("Producto registrado correctamente.");
                }
                else
                {
                    Console.WriteLine("No se pueden registrar mas productos.");
                }
            }
            else if (opcion == 2)
            {
                if (cantidadProductos == 0)
                {
                    Console.WriteLine("No hay productos registrados.");
                }
                else
                {
                    Console.WriteLine("=== LISTA DE PRODUCTOS ===");

                    for (int i = 0; i < cantidadProductos; i++)
                    {
                         Console.WriteLine("Codigo: " + codigos[i]);
                         Console.WriteLine("Nombre: " + nombres[i]);
                         Console.WriteLine("Precio: " + precios[i]);
                         Console.WriteLine("Stock: " + stock[i]);
                         Console.WriteLine("--------------------------");
                    }
                }
                
            }
            else if (opcion == 3)
            {
                System.Console.WriteLine("ingrese el codigo del producto a buscar:");
                string codigoBuscado = Console.ReadLine();
                int indiceEncontrado = -1;
                for (int i = 0; i < cantidadProductos ; i++)
                {
                    if (codigos[i]==codigoBuscado)
                    {
                        indiceEncontrado = i;
                        break;
                    }
                }
                if (indiceEncontrado != -1)
                {
                    System.Console.WriteLine("=== Producto Encontrado ===");
                    System.Console.WriteLine(" Codigo: " + codigos[indiceEncontrado]);
                    System.Console.WriteLine(" Nombre: " + nombres[indiceEncontrado]);
                    System.Console.WriteLine(" Precio: " + precios[indiceEncontrado]);
                    System.Console.WriteLine(" Stock: " + stock[indiceEncontrado]);
                    System.Console.WriteLine("---------------------------");
                }
                else
                {
                    System.Console.WriteLine("Producto no encontrado");
                }
            }
            else if (opcion == 4)
            {
                System.Console.WriteLine("Ingrese el codigo del producto a modificar: ");
                string codigoBuscado = Console.ReadLine();
                int indiceEncontrado = -1;
                
                for (int i = 0; i < cantidadProductos; i++)
                {
                    if (codigos[i] == codigoBuscado)
                    {
                        indiceEncontrado = i;
                        break;
                    }
                }
                if (indiceEncontrado != -1)
                {
                    System.Console.WriteLine("Producto encontrado: " + nombres[indiceEncontrado]);
                    nombres[indiceEncontrado] = Console.ReadLine();
                    Console.Write("Ingrese nuevo nombre del producto: ");
                    nombres[indiceEncontrado] = Console.ReadLine();

                    Console.Write("Ingrese nuevo precio del producto: ");
                    precios[indiceEncontrado] = double.Parse(Console.ReadLine());
                    while (precios[indiceEncontrado] < 0)
                    {
                        Console.Write("El precio no puede ser negativo. Ingrese precio: ");
                        precios[indiceEncontrado] = double.Parse(Console.ReadLine());
                    }
                    Console.Write("Ingrese nuevo stock del producto: ");
                    stock[indiceEncontrado] = int.Parse(Console.ReadLine());
                    while (stock[indiceEncontrado] < 0)
                    {
                        Console.Write("El stock no puede ser negativo. Ingrese stock: ");
                        stock[indiceEncontrado] = int.Parse(Console.ReadLine());
                    }

                    Console.WriteLine("Producto modificado correctamente.");
                }
                    else
                    {
                    Console.WriteLine("Producto no encontrado. No se puede modificar.");
                    }
                
            }
            else if (opcion == 5)
            {
                if (cantidadProductos < 100)
                {
                    Console.Write("Ingrese la posicion donde desea insertar (0 a " + cantidadProductos + "): ");
                    int posicion = int.Parse(Console.ReadLine());

                    if (posicion >= 0 && posicion <= cantidadProductos)
                    {
                        for (int i = cantidadProductos; i > posicion; i--)
                        {
                            codigos[i] = codigos[i - 1];
                            nombres[i] = nombres[i - 1];
                            precios[i] = precios[i - 1];
                            stock[i] = stock[i - 1];
                        }
                        Console.Write("Ingrese codigo del producto a insertar: ");
                        codigos[posicion] = Console.ReadLine();
                        while (codigos[posicion] == "")
                        {
                            Console.Write("El codigo no puede estar vacio. Ingrese codigo: ");
                            codigos[posicion] = Console.ReadLine();
                        }
                        Console.Write("Ingrese nombre del producto a insertar: ");
                        nombres[posicion] = Console.ReadLine();

                        Console.Write("Ingrese precio del producto a insertar: ");
                        precios[posicion] = double.Parse(Console.ReadLine());
                        while (precios[posicion] < 0)
                        {
                            Console.Write("El precio no puede ser negativo. Ingrese precio: ");
                            precios[posicion] = double.Parse(Console.ReadLine());
                        }
                        Console.Write("Ingrese stock del producto a insertar: ");
                        stock[posicion] = int.Parse(Console.ReadLine());
                        while (stock[posicion] < 0)
                        {
                            Console.Write("El stock no puede ser negativo. Ingrese stock: ");
                            stock[posicion] = int.Parse(Console.ReadLine());
                        }
                        cantidadProductos++;
                        Console.WriteLine("Producto insertado correctamente en la posicion " + posicion + ".");
                    }
                    else
                    {
                        Console.WriteLine("Posicion fuera de rango permitido.");
                    }
                }
                else
                {
                    Console.WriteLine("No se pueden insertar mas productos. Capacidad maxima alcanzada.");
                }
            }
            else if (opcion == 9)
            {
                Console.WriteLine("Saliendo del sistema...");
            }
            else
            {
                Console.WriteLine("Opcion aun no implementada");
            }

        } while (opcion != 9);
    }
}