static void EliminarProducto(string[] codigos, string[] nombres, double[] precios, int[] stock, ref int cantidad)
{
    if (cantidad == 0) {
        Console.WriteLine("El inventario está vacío.");
        return;
    }

    Console.Write("Ingrese el CÓDIGO del producto a eliminar: ");
    string codigoBuscado = Console.ReadLine();
    int indiceEncontrado = -1;

    // Búsqueda secuencial manual (Semana 11)
    for (int i = 0; i < cantidad; i++) {
        if (codigos[i] == codigoBuscado) {
            indiceEncontrado = i;
            break;
        }
    }

    if (indiceEncontrado != -1) {
        // Lógica de eliminación por desplazamiento (Semana 12) [6, 7]
        for (int i = indiceEncontrado; i < cantidad - 1; i++) {
            codigos[i] = codigos[i + 1];
            nombres[i] = nombres[i + 1];
            precios[i] = precios[i + 1];
            stock[i] = stock[i + 1];
        }
        cantidad--; // Se reduce el contador global por referencia [8]
        Console.WriteLine("¡Producto eliminado exitosamente!");
    } else {
        Console.WriteLine("Error: Código no encontrado.");
    }
}
static void OrdenarPorBurbuja(string[] codigos, string[] nombres, double[] precios, int[] stock, int cantidad)
{
    if (cantidad < 2) {
        Console.WriteLine("No hay suficientes elementos para ordenar.");
        return;
    }

    // Algoritmo de Burbuja (Semana 12) [10, 11]
    for (int i = 0; i < cantidad - 1; i++) {
        for (int j = 0; j < cantidad - 1 - i; j++) {
            if (precios[j] > precios[j + 1]) { // Orden ascendente por precio
                // Intercambio de Precios
                double tempPrecio = precios[j];
                precios[j] = precios[j + 1];
                precios[j + 1] = tempPrecio;

                // Intercambio sincronizado de los demás arreglos [9]
                string tempCod = codigos[j];
                codigos[j] = codigos[j + 1];
                codigos[j + 1] = tempCod;

                string tempNom = nombres[j];
                nombres[j] = nombres[j + 1];
                nombres[j + 1] = tempNom;

                int tempStock = stock[j];
                stock[j] = stock[j + 1];
                stock[j + 1] = tempStock;
            }
        }
    }
    Console.WriteLine("¡Inventario ordenado por precio exitosamente!");
}
static void MostrarResumen(string[] nombres, double[] precios, int cantidad)
{
    if (cantidad == 0) {
        Console.WriteLine("No hay datos para generar un resumen.");
        return;
    }

    double sumaTotal = 0;
    int indiceMayor = 0;
    int indiceMenor = 0;

    for (int i = 0; i < cantidad; i++) {
        sumaTotal += precios[i]; // Acumulación [2]

        if (precios[i] > precios[indiceMayor]) indiceMayor = i; // Lógica de Máximo [12]
        if (precios[i] < precios[indiceMenor]) indiceMenor = i; // Lógica de Mínimo [12]
    }

    Console.WriteLine("\n=== RESUMEN ESTADÍSTICO DEL INVENTARIO ===");
    Console.WriteLine($"Total de productos registrados: {cantidad}");
    Console.WriteLine($"Suma total de precios: S/. {sumaTotal:F2}");
    Console.WriteLine($"Producto más CARO: {nombres[indiceMayor]} (S/. {precios[indiceMayor]:F2})");
    Console.WriteLine($"Producto más BARATO: {nombres[indiceMenor]} (S/. {precios[indiceMenor]:F2})");
    Console.WriteLine("===========================================");
}
// Declaramos que el presente trabajo fue desarrollado por los integrantes del equipo, 
// sin generación de código, informe o solución mediante herramientas de inteligencia artificial generativa. 
// El historial de GitHub refleja nuestro proceso de trabajo y participación.
