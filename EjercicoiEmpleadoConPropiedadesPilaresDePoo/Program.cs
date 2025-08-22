using System;

namespace EjerciciosPOO
{
    public class Empleado
    {
        public string Nombre { get; set; }
        public decimal Salario { get; set; }

        public Empleado(string nombre, decimal salario)
        {
            Nombre = nombre;
            Salario = salario;
        }
    }

    public class Gerente : Empleado
    {
        public Gerente(string nombre, decimal salario) : base(nombre, salario) { }

        public void TomarDecision()
        {
            Console.WriteLine($"{Nombre} (Gerente) está tomando una decisión importante.");
        }
    }

    public class Desarrollador : Empleado
    {
        public Desarrollador(string nombre, decimal salario) : base(nombre, salario) { }

        public void Programar()
        {
            Console.WriteLine($"{Nombre} (Desarrollador) está programando una nueva funcionalidad.");
        }
    }

    public class Vehiculo
    {
        public string Marca { get; set; }

        public Vehiculo(string marca)
        {
            Marca = marca;
        }

        public virtual void Avanzar()
        {
            Console.WriteLine($"{Marca} avanza por la carretera.");
        }
    }

    public class Auto : Vehiculo
    {
        public Auto(string marca) : base(marca) { }

        public void EncenderRadio()
        {
            Console.WriteLine($"{Marca} ha encendido la radio.");
        }

        public override void Avanzar()
        {
            Console.WriteLine($"{Marca} (Auto) está avanzando con comodidad.");
        }
    }

    public class Motocicleta : Vehiculo
    {
        public Motocicleta(string marca) : base(marca) { }

        public void HacerCaballito()
        {
            Console.WriteLine($"{Marca} está haciendo un caballito.");
        }

        public override void Avanzar()
        {
            Console.WriteLine($"{Marca} (Motocicleta) avanza rápidamente entre los autos.");
        }
    }

    public class Cuenta
    {
        public decimal Saldo { get; protected set; }

        public void Depositar(decimal monto)
        {
            Saldo += monto;
            Console.WriteLine($"Depósito de Q{monto:0.00} realizado. Saldo actual: Q{Saldo:0.00}");
        }

        public virtual void CalcularIntereses()
        {
            Console.WriteLine("Intereses base: Q0.00");
        }
    }

    public class CuentaAhorro : Cuenta
    {
        public override void CalcularIntereses()
        {
            decimal interes = Saldo * 0.03m;
            Saldo += interes;
            Console.WriteLine($"Cuenta Ahorro - Intereses aplicados: Q{interes:0.00}. Nuevo saldo: Q{Saldo:0.00}");
        }
    }

    public class CuentaCorriente : Cuenta
    {
        public override void CalcularIntereses()
        {
            Console.WriteLine("Cuenta Corriente - No se aplican intereses.");
        }
    }

    class Program
    {
        static void Main()
        {
            var gerente = new Gerente("Laura", 8000);
            var dev = new Desarrollador("Carlos", 5000);

            gerente.TomarDecision();
            dev.Programar();

            var auto = new Auto("Toyota");
            var moto = new Motocicleta("Yamaha");

            auto.Avanzar();
            auto.EncenderRadio();

            moto.Avanzar();
            moto.HacerCaballito();

            var cuentaAhorro = new CuentaAhorro();
            cuentaAhorro.Depositar(1000);
            cuentaAhorro.CalcularIntereses();

            var cuentaCorriente = new CuentaCorriente();
            cuentaCorriente.Depositar(1000);
            cuentaCorriente.CalcularIntereses();

            Console.WriteLine("\nPresiona una tecla para salir...");
            Console.ReadKey();
        }
    }
}
