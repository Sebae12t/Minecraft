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
        {
            new(1, "Pico de diamante", TipoItem.Herramienta, 1),
            new(2, "Espada de hierro", TipoItem.Arma, 1),
            new(3, "Bloque de tierra", TipoItem.Bloque, 64),
            new(4, "Manzana", TipoItem.Consumible, 64),
            new(5, "Ender Pearl", TipoItem.Recurso, 16)
        };

        var inventario = new List<RanuraInventario>
        {
            new(catalogo[2], 32),
            new(catalogo[3], 12),
            new(catalogo[0], 1)
        };

        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== INVENTARIO ESTILO MINECRAFT ===");
            Console.WriteLine("1. Ver inventario");
            Console.WriteLine("2. Consultar catálogo de ítems");
            Console.WriteLine("3. Agregar un ítem al inventario");
            Console.WriteLine("4. Salir");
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