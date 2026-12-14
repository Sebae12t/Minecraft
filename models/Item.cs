using System.Data.Common;
using System.Dynamic;

namespace models;

public enum TipoItem
{
    Bloque,
    Recurso,
    Herramienta,
    Arma,
    Armadura,
    Consumible,
    Mineral,
    MaterialDeFabricacion

}

public class Item
{
    public int Id { get; }
    public string Nombre { get; }
    public TipoItem Tipo { get; }
    public int MaxStackSize { get; }

    public bool EsStackeable => MaxStackSize > 1;

    public Item(int id, string nombre, TipoItem tipo, int maxStackSize)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre no puede estar vacío.");

        if (maxStackSize < 1)
            throw new ArgumentOutOfRangeException(nameof(maxStackSize), "El stack máximo debe ser al menos 1.");

        Id = id;
        Nombre = nombre.Trim();
        Tipo = tipo;
        MaxStackSize = maxStackSize;
    }

    public void MostrarInformacion()
    {
        string estado = EsStackeable
            ? $"Sí, hasta {MaxStackSize} por ranura"
            : "No, ocupa una ranura completa";

        Console.WriteLine($"{Id}. {Nombre}");
        Console.WriteLine($"   Tipo: {Tipo}");
        Console.WriteLine($"   Stack máximo: {MaxStackSize}");
        Console.WriteLine($"   ¿Se stackea?: {estado}");
    }
}

public class RanuraInventario
{
    public Item Item { get; }
    public int Cantidad { get; private set; }

    public RanuraInventario(Item item, int cantidad)
    {
        if (cantidad < 1)
            throw new ArgumentOutOfRangeException(nameof(cantidad));

        if (cantidad > item.MaxStackSize)
            throw new ArgumentException("La cantidad supera el stack máximo del ítem.");

        Item = item;
        Cantidad = cantidad;
    }

    public int Agregar(int cantidad)
    {
        if (cantidad < 1)
            throw new ArgumentOutOfRangeException(nameof(cantidad));

        int espacioDisponible = Item.MaxStackSize - Cantidad;
        int cantidadAgregada = Math.Min(cantidad, espacioDisponible);
        Cantidad += cantidadAgregada;

        return cantidad - cantidadAgregada;
    }

    public void Mostrar()
    {
        Console.WriteLine($"- {Item.Nombre} x{Cantidad} ({Item.Tipo})");
    }
}
