using System;
using models;
using MinecraftItem = models.Item;

public abstract class Item
{
    public string Nombre { get; set; }
    public int MaxStack { get; set; }
    
    // Si MaxStack es mayor a 1 automáticamente sabemos que es stackeable
    public bool EsStackeable => MaxStack > 1;

    protected Item(string nombre, int maxStack)
    {
        Nombre = nombre;
        MaxStack = maxStack;
    }

    // Método base que cada tipo de ítem puede personalizar al usarse
    public virtual void Usar()
    {
        Console.WriteLine($"Usando {Nombre}.");
    }
}

public class Program
{
    public static void Main()
    {
        var catalogo = new List<MinecraftItem>
        {   //Aca son objetos fabricables
            new(1, "Pico de diamante", TipoItem.Herramienta, 1),
            new(2, "Espada de hierro", TipoItem.Arma, 1),
            new(3, "Bloque de tierra", TipoItem.Bloque, 64),
            new(4, "Pechera de Diamante" , TipoItem.Armadura, 1),
            new(5, "Escalera de Mano" , TipoItem.Bloque, 64),
            new(6, "Pantalones de Hierro" , TipoItem.Armadura, 1),
            //Apartir de aca son consubibles y arrojables no son crafteables
            new(7, "Manzana", TipoItem.Consumible, 64),
            new(8, "Ender Pearl", TipoItem.Recurso, 16),
            //Apartir de aca son Materiales para construir items
            new(9, "Diamante" , TipoItem.Mineral, 64),
            new(10, "Palo" , TipoItem.MaterialDeFabricacion, 64),
            new(11, "Hierro" , TipoItem.Mineral, 64),
            new(12, "Tronco de Roble" , TipoItem.Bloque, 64),
            new(13, "Tablon de Roble" , TipoItem.Bloque, 64)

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
            Console.WriteLine("5. Salir");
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
