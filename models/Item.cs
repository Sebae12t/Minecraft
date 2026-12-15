using System.Data.Common;
using System.Dynamic;

namespace models;
public enum RefTipo
{
    Herramienta,
    Arma,
    Armadura,
    Bloque,
    Recursos,
    Mineral,
    Consumible,
    MaterialDeFabricacion,
    Arrojable        
}

public abstract class Item
{
    public int Id { get; }
    public string Nombre { get; }
  
    public RefTipo Tipo {get; }

    public int MaxStackSize { get; }

    public bool EsStackeable => MaxStackSize > 1;

    public Item(int id, string nombre, int maxStackSize, RefTipo tipo)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre no puede estar vacío.");   
        if (maxStackSize != 1 || maxStackSize != 16 || maxStackSize != 64 )
            throw new ArgumentOutOfRangeException(nameof(maxStackSize), "El stack máximo debe ser 1 o 16 o 64.");

        Id = id;
        Nombre = nombre.Trim();
        MaxStackSize = maxStackSize;
        Tipo = tipo;
    }

// Clases Hijas

    public class Herramienta : Item // 1- Clase hija de Herramientas
    {
        public Herramienta(int id, string nombre ,RefTipo tipo ) : base(id, nombre , 1, tipo)
        {
            
        }
    }
    public class Armadura : Item // 2- Clase hija de Armaduras
    {
        public Armadura(int id, string nombre, RefTipo tipo ) : base(id, nombre , 1, tipo)
        {
            
        }
    }
    public class Arma : Item // 3- Clase hija de Armas
    {
        public Arma(int id, string nombre, RefTipo tipo ) : base(id, nombre , 1, tipo)
        {
            
        }
    }
    public class Bloque : Item // 4- Clase hija de Bloques
    {
        public Bloque(int id, string nombre, RefTipo tipo ) : base(id, nombre , 64, tipo)
        {
            
        }
    }
    public class Recursos : Item // 5- Clase hija de Recursos
    {
        public Recursos(int id, string nombre, RefTipo tipo ) : base(id, nombre , 64, tipo)
        {
            
        }
    }
    public class Mineral : Item // 6- Clase hija de Minerales
    {
        public Mineral(int id, string nombre, RefTipo tipo ) : base(id, nombre , 64, tipo)
        {
            
        }
    }
    public class Consumible : Item // 7- Clase hija de Consumibles 
    {
        public Consumible(int id, string nombre, RefTipo tipo ) : base(id, nombre , 64, tipo)
        {
            
        }
    }
    public class MaterialDeFabricacion : Item // 8- Clase hija de Materiales para craftear 
    {
        public MaterialDeFabricacion(int id, string nombre, RefTipo tipo ) : base(id, nombre , 64, tipo)
        {
            
        }
    }
    public class Arrojable : Item // 9- Clase hija de Arrojale - tirarlos a 

    {
        public Arrojable(int id, string nombre, RefTipo tipo ) : base(id, nombre , 16, tipo)
        {

        }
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

    public void Quitar(int cantidad)
    {
        if (cantidad < 1 || cantidad > Cantidad)
            throw new ArgumentOutOfRangeException(nameof(cantidad));

        Cantidad -= cantidad;
    }

    public void Mostrar()
    {
        Console.WriteLine($"- {Item.Nombre} x{Cantidad} ({Item.Tipo})");
    }
}

public class Receta
{
    public int[] Slots { get; }
    public Item Resultado { get; }
    public int CantidadResultado { get; }
    public bool EsSinForma { get; }

    public Receta(int[] slots, Item resultado, int cantidadResultado = 1, bool esSinForma = false)
    {
        Slots = slots;
        Resultado = resultado;
        CantidadResultado = cantidadResultado;
        EsSinForma = esSinForma;
    }
}

public class MesaDeCrafteo
{
    public Receta? BuscarReceta(int[] slotsMesa, List<Receta> recetas)
    {
        var ingredientesEnMesa = slotsMesa.Where(id => id != 0).OrderBy(id => id);

        foreach (var receta in recetas)
        {
            if (receta.EsSinForma)
            {
                var ingredientesReceta = receta.Slots.Where(id => id != 0).OrderBy(id => id);
                if (ingredientesEnMesa.SequenceEqual(ingredientesReceta))
                    return receta;
            }
            else
            {
                if (receta.Slots.SequenceEqual(slotsMesa))
                    return receta;
            }
        }
        return null;
    }

    public bool IntentarCraftear(int[] slotsMesa, List<Receta> recetas, List<RanuraInventario> inventario)
    {
        Receta? receta = BuscarReceta(slotsMesa, recetas);
        if (receta == null)
        {
            Console.WriteLine("No hay ninguna receta válida en la mesa.");
            return false;
        }

        var materialesNecesarios = receta.Slots
            .Where(id => id != 0)
            .GroupBy(id => id)
            .ToDictionary(grupo => grupo.Key, grupo => grupo.Count());

        foreach (var material in materialesNecesarios)
        {
            int cantidadEnInventario = inventario
                .Where(ranura => ranura.Item.Id == material.Key)
                .Sum(ranura => ranura.Cantidad);

            if (cantidadEnInventario < material.Value)
            {
                Console.WriteLine($"Faltan materiales (ID: {material.Key}). Necesitás {material.Value} y tenés {cantidadEnInventario}.");
                return false;
            }
        }

        foreach (var material in materialesNecesarios)
        {
            ConsumirDelInventario(inventario, material.Key, material.Value);
        }

        AgregarAlInventario(inventario, receta.Resultado, receta.CantidadResultado);
        Console.WriteLine($"¡Crafteaste {receta.CantidadResultado}x {receta.Resultado.Nombre}!");
        return true;
    }

    private void ConsumirDelInventario(List<RanuraInventario> inventario, int idItem, int cantidadAConsumir)
    {
        int restante = cantidadAConsumir;
        for (int i = inventario.Count - 1; i >= 0 && restante > 0; i--)
        {
            if (inventario[i].Item.Id == idItem)
            {
                if (inventario[i].Cantidad <= restante)
                {
                    restante -= inventario[i].Cantidad;
                    inventario.RemoveAt(i);
                }
                else
                {
                    inventario[i].Quitar(restante);
                    restante = 0;
                }
            }
        }
    }

    private void AgregarAlInventario(List<RanuraInventario> inventario, Item item, int cantidad)
    {
        int restante = cantidad;
        while (restante > 0)
        {
            var ranura = inventario.Find(r => r.Item.Id == item.Id && r.Cantidad < item.MaxStackSize);
            if (ranura is not null)
            {
                restante = ranura.Agregar(restante);
            }
            else
            {
                int cantidadEnRanura = Math.Min(restante, item.MaxStackSize);
                inventario.Add(new RanuraInventario(item, cantidadEnRanura));
                restante -= cantidadEnRanura;
            }
        }
    }
}
