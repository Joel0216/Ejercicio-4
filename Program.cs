using System;

class Program
{
    static void Main()
    {
        // Denominaciones en centavos
        int[] denominaciones = { 10000, 5000, 2000, 1000, 500, 100, 50, 20, 1 };
        string[] nombres = {
            "100 pesos", "50 pesos", "20 pesos", "10 pesos", "5 pesos", "1 peso", "50 centavos", "20 centavos", "1 centavo"
        };

        Console.Write("Ingrese el monto de la compra: ");
        decimal montoCompra = decimal.Parse(Console.ReadLine());
        Console.Write("Ingrese el monto pagado: ");
        decimal montoPagado = decimal.Parse(Console.ReadLine());

        decimal cambio = montoPagado - montoCompra;
        if (cambio < 0)
        {
            Console.WriteLine("El monto pagado es insuficiente.");
            return;
        }

        Console.WriteLine($"\nCambio a devolver: {cambio:F2} pesos\n");

        int cambioCentavos = (int)Math.Round(cambio * 100);
        for (int i = 0; i < denominaciones.Length; i++)
        {
            int cantidad = cambioCentavos / denominaciones[i];
            cambioCentavos %= denominaciones[i];
            Console.WriteLine($"{cantidad} moneda(s) de {nombres[i]}");
        }
    }
}
