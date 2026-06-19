using System;

internal class Persona
{
    public string Nombre { get; set; }
    public int Edad { get; set; }

    public Persona(string nombre, int edad)
    {
        Nombre = nombre;
        Edad = edad;
    }
}

internal class Cuenta
{
    protected Persona titular;
    protected double cantidad;

    public Cuenta(Persona titular, double cantidad)
    {
        this.titular = titular;
        this.cantidad = cantidad;
    }

    public virtual void Retirar(double cantidad)
    {
        if (cantidad <= this.cantidad)
        {
            this.cantidad -= cantidad;
            Console.WriteLine($"Retiro exitoso. Nuevo saldo: {this.cantidad}");
        }
        else
        {
            Console.WriteLine("Fondos insuficientes.");
        }
    }

    public virtual string Mostrar()
    {
        return $"Titular: {titular.Nombre} | Cantidad: {cantidad}";
    }
}

internal class CuentaJoven : Cuenta
{
    private double _bonificacion;

    public CuentaJoven(Persona titular, double cantidad, double bonificacion)
        : base(titular, cantidad)
    {
        Bonificacion = bonificacion;
    }

    public double Bonificacion
    {
        get { return _bonificacion; }
        set
        {
            if (value >= 0)
                _bonificacion = value;
            else
                Console.WriteLine("La bonificación no puede ser negativa.");
        }
    }

    public bool EsTitularValido()
    {
        return titular.Edad >= 18 && titular.Edad < 25;
    }

    public override void Retirar(double cantidad)
    {
        if (EsTitularValido())
        {
            base.Retirar(cantidad);
        }
        else
        {
            Console.WriteLine("Retiro denegado: El titular no cumple con los requisitos de edad para una Cuenta Joven.");
        }
    }

    public override string Mostrar()
    {
        return $"Cuenta Joven | Titular: {titular.Nombre} | Bonificación: {_bonificacion}% | Saldo: {cantidad}";
    }
}

internal static class Program
{
    private static void Main(string[] args)
    {
        var p = new Persona("Prueba", 20);
        var cuenta = new Cuenta(p, 1000);
        Console.WriteLine(cuenta.Mostrar());

        var cj = new CuentaJoven(p, 500, 10);
        Console.WriteLine(cj.Mostrar());
    }
}