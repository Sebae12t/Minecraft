using System;
using models;
using MinecraftItem = models.Item;

public class Program
{
    public static void Main()
    {
        var catalogo = new List<MinecraftItem>
        {
            new Herramienta(1, "Pico de diamante"),
            new Arma(2, "Espada de hierro"),
            new Bloque(3, "Bloque de tierra"),
            new Armadura(4, "Pechera de Diamante"),
            new Bloque(5, "Escalera de Mano"),
            new Armadura(6, "Pantalones de Hierro"),
            new Consumible(7, "Manzana"),
            new Arrojable(8, "Ender Pearl"),
            new Mineral(9, "Diamante"),
            new MaterialDeFabricacion(10, "Palo"),
            new Mineral(11, "Hierro"),
            new Bloque(12, "Tronco de Roble"),
            new Bloque(13, "Tablon de Roble")
        };
 
        var inventario = new List<RanuraInventario>
        {
            new(catalogo[2], 32), // 32 Bloques de tierra
            new(catalogo[4], 12), // 12 Escaleras de Mano
            new(catalogo[0], 1)   // 1 Pico de diamante
        };

        var recetas = new List<Receta>
        {
            new(new[] { 9, 9, 9, 0, 10, 0, 0, 10, 0 }, catalogo[0], 1), // Crafteo de Pico de Diamante
            new(new[] { 0, 11, 0, 0, 11, 0, 0, 10, 0 }, catalogo[1], 1), // Crafteo de Espada de Hierro
            new(new[] { 9, 0, 9, 9, 9, 9, 9, 9, 9 }, catalogo[3], 1), // Crafteo de Pechera de diamante
            new(new[] { 10, 0, 10, 10, 10, 10, 10, 0, 10 }, catalogo[4], 3), // Crafteo de Escalera de Mano
            new(new[] { 11, 11, 11, 11, 0, 11, 11, 0, 11 }, catalogo[5], 1), // Craffteo de Pantalones de Hierro
            new(new[] { 13, 13, 0, 0, 0, 0, 0, 0, 0 }, catalogo[9], 4, esSinForma: true), // Crafteo de Palos
            new(new[] { 12, 0, 0, 0, 0, 0, 0, 0, 0 }, catalogo[12], 4, esSinForma: true) // Crafteo de Tablones de Roble
        };

        var mesa = new MesaDeCrafteo();

        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== INVENTARIO ESTILO MINECRAFT ===");
            Console.WriteLine("1. Ver inventario");
            Console.WriteLine("2. Consultar catálogo de ítems");
            Console.WriteLine("3. Agregar un ítem al inventario");
            Console.WriteLine("4. Usar la mesa de crafteo");
            Console.WriteLine("5. Usar un ítem");
            Console.WriteLine("6. Salir");
            Console.Write("Seleccione una opción: ");

            switch (Console.ReadLine())
            {
                case "1":
                    MostrarInventario(inventario);
                    break;
                case "2":
                    MostrarCatalogo(catalogo);
                    break;
                case "3":
                    AgregarItem(catalogo, inventario);
                    break;
                case "4":
                    UsarMesaDeCrafteo(inventario, recetas, mesa);
                    break;
                case "5":
                    UsarItem(catalogo);
                    break;
                case "6":
                    return;
                default:
                    Console.WriteLine("Opción no válida.");
                    break;
            }

            Console.WriteLine("\nPresione una tecla para continuar...");
            Console.ReadKey();
        }
    }

    static void MostrarInventario(List<RanuraInventario> inventario)
    {
        Console.WriteLine("\n--- Inventario actual ---");

        if (inventario.Count == 0)
        {
            Console.WriteLine("El inventario está vacío.");
            return;
        }

        foreach (var ranura in inventario)
            ranura.Mostrar();
    }

    static void UsarMesaDeCrafteo(List<RanuraInventario> inventario, List<Receta> recetas, MesaDeCrafteo mesa)
    {
        Console.WriteLine("\n--- Inventario actual ---");

        if (inventario.Count == 0)
        {
            Console.WriteLine("El inventario está vacío.");
            return;
        }

        foreach (var ranura in inventario)
            ranura.Mostrar();

        Console.WriteLine("\n--- Mesa de crafteo (3x3) ---");
        Console.WriteLine("Ingrese el ID del ítem para cada slot (0 para vacío):");

        int[] slotsMesa = new int[9];
        for (int i = 0; i < 9; i++)
        {
            Console.Write($"Slot {i}: ");
            if (int.TryParse(Console.ReadLine(), out int id))
                slotsMesa[i] = id;
        }

        mesa.IntentarCraftear(slotsMesa, recetas, inventario);
    }

    static void MostrarCatalogo(List<MinecraftItem> catalogo)
    {
        Console.WriteLine("\n--- Catálogo ---");

        foreach (var item in catalogo)
        {
            item.MostrarInformacion();
            Console.WriteLine();
        }
    }

    static void UsarItem(List<MinecraftItem> catalogo)
    {
        MostrarCatalogo(catalogo);
        Console.Write("Ingrese el ID del ítem: ");

        if (int.TryParse(Console.ReadLine(), out int id))
        {
            MinecraftItem? item = catalogo.Find(i => i.Id == id);
            if (item is not null)
                item.Usar();
            else
                Console.WriteLine("No existe un ítem con ese ID.");
        }
        else
        {
            Console.WriteLine("ID no válido.");
        }
    }

    static void AgregarItem(List<MinecraftItem> catalogo, List<RanuraInventario> inventario)
    {
        MostrarCatalogo(catalogo);
        Console.Write("Ingrese el ID del ítem: ");

        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("ID no válido.");
            return;
        }

        MinecraftItem? item = catalogo.Find(i => i.Id == id);
        if (item is null)
        {
            Console.WriteLine("No existe un ítem con ese ID.");
            return;
        }

        Console.Write("Ingrese la cantidad: ");
        if (!int.TryParse(Console.ReadLine(), out int cantidad) || cantidad < 1)
        {
            Console.WriteLine("Cantidad no válida.");
            return;
        }

        int cantidadOriginal = cantidad;
        while (cantidad > 0)
        {
            var ranura = inventario.Find(r =>
                r.Item.Id == item.Id && r.Cantidad < item.MaxStackSize);

            if (ranura is not null)
            {
                cantidad = ranura.Agregar(cantidad);
            }
            else
            {
                int cantidadEnRanura = Math.Min(cantidad, item.MaxStackSize);
                inventario.Add(new RanuraInventario(item, cantidadEnRanura));
                cantidad -= cantidadEnRanura;
            }
        }
                
        Console.WriteLine($"Se agregó {item.Nombre} x{cantidadOriginal}.");
    }
}
