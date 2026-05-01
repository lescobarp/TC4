int tipoCliente;
double montoCompra, descuento = 0, montoFinal = 0;

Console.WriteLine("Ingrese tipo de cliente:");
Console.WriteLine("1 = VIP");
Console.WriteLine("2 = Regular");
Console.WriteLine("----------");
tipoCliente = int.Parse(Console.ReadLine());

Console.Write("Ingrese el monto de la compra: ");
montoCompra = double.Parse(Console.ReadLine());

if (montoCompra > 0)
{
    switch (tipoCliente)
    {
        case 1: // Cliente VIP
            if (montoCompra > 100)
            {
                descuento = montoCompra * 0.20;
            }
            else
            {
                descuento = montoCompra * 0.10;
            }
            montoFinal = montoCompra - descuento;
            break;

        case 2: // Cliente Regular
            if (montoCompra > 200)
            {
                descuento = montoCompra * 0.10;
            }
            else
            {
                descuento = montoCompra * 0.05;
            }
            montoFinal = montoCompra - descuento;
            break;

        default:
            Console.WriteLine("Tipo de cliente inválido.");
            break;
    }
    Console.WriteLine("Descuento aplicado: S/ " + descuento);
    Console.WriteLine("Monto final a pagar: S/ " + montoFinal);
}
else
{
    Console.WriteLine("Monto de compra inválido.");
}
