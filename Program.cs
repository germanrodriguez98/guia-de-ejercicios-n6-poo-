using System;

// Clase Base
public class Producto
{
    // Atributos privados según el diagrama
    private int id;
    private string nombre;
    private double precio;

    // Constructor
    public Producto(int id, string nombre, double precio)
    {
        this.id = id;
        this.nombre = nombre;
        this.precio = precio;
    }

    // Propiedades para respetar la encapsulación (Getters/Setters)
    public int Id { get => id; set => id = value; }
    public string Nombre { get => nombre; set => nombre = value; }
    public double Precio { get => precio; set => precio = value; }

    // Método mostrarInfo (Virtual para poder sobreescribirlo en las subclases)
    public virtual void mostrarInfo()
    {
        Console.WriteLine($"ID: {id} | Nombre: {nombre} | Precio: ${precio}");
    }

    // Sobreescritura de ToString
    public override string ToString()
    {
        return $"Producto [ID={id}, Nombre={nombre}, Precio={precio}]";
    }

    // Sobreescritura de Equals
    public override bool Equals(object obj)
    {
        if (obj == null || GetType() != obj.GetType()) return false;
        Producto p = (Producto)obj;
        return id == p.id && nombre == p.nombre && precio == p.precio;
    }
}

// Subclase ProductoAlimenticio
public class ProductoAlimenticio : Producto
{
    // Atributos privados específicos
    private string fechaVencimiento;
    private int calorias;

    // Constructor que llama al constructor de la clase base
    public ProductoAlimenticio(int id, string nombre, double precio, string fechaVencimiento, int calorias)
        : base(id, nombre, precio)
    {
        this.fechaVencimiento = fechaVencimiento;
        this.calorias = calorias;
    }

    public string FechaVencimiento { get => fechaVencimiento; set => fechaVencimiento = value; }
    public int Calorias { get => calorias; set => calorias = value; }

    // Sobreescritura de mostrarInfo para agregar los datos específicos
    public override void mostrarInfo()
    {
        base.mostrarInfo();
        Console.WriteLine($"   -> Vencimiento: {fechaVencimiento} | Calorías: {calorias} kcal");
    }

    public override string ToString()
    {
        return base.ToString() + $" - Alimenticio [Vencimiento={fechaVencimiento}, Calorías={calorias}]";
    }

    public override bool Equals(object obj)
    {
        if (!base.Equals(obj)) return false;
        ProductoAlimenticio p = (ProductoAlimenticio)obj;
        return fechaVencimiento == p.fechaVencimiento && calorias == p.calorias;
    }
}

// Subclase ProductoElectronico
public class ProductoElectronico : Producto
{
    // Atributos privados específicos
    private string marca;
    private int mesesGarantia;

    // Constructor que llama al constructor de la clase base
    public ProductoElectronico(int id, string nombre, double precio, string marca, int mesesGarantia)
        : base(id, nombre, precio)
    {
        this.marca = marca;
        this.mesesGarantia = mesesGarantia;
    }

    public string Marca { get => marca; set => marca = value; }
    public int MesesGarantia { get => mesesGarantia; set => mesesGarantia = value; }

    // Sobreescritura de mostrarInfo para agregar los datos específicos
    public override void mostrarInfo()
    {
        base.mostrarInfo();
        Console.WriteLine($"   -> Marca: {marca} | Garantía: {mesesGarantia} meses");
    }

    public override string ToString()
    {
        return base.ToString() + $" - Electrónico [Marca={marca}, Garantía={mesesGarantia} meses]";
    }

    public override bool Equals(object obj)
    {
        if (!base.Equals(obj)) return false;
        ProductoElectronico p = (ProductoElectronico)obj;
        return marca == p.marca && mesesGarantia == p.mesesGarantia;
    }
}

// Clase Principal para probar el código
class Program
{
    static void Main(string[] args)
    {
        // Creación de objetos concretos
        ProductoAlimenticio arroz = new ProductoAlimenticio(101, "Arroz Blanco", 1200.50, "15/12/2027", 130);
        ProductoElectronico teclado = new ProductoElectronico(205, "Teclado Mecánico", 45000.00, "Logitech", 12);

        Console.WriteLine("=== SISTEMA DE PRODUCTOS ===");

        Console.WriteLine("\n--- Producto 1 ---");
        arroz.mostrarInfo();

        Console.WriteLine("\n--- Producto 2 ---");
        teclado.mostrarInfo();
    }
}