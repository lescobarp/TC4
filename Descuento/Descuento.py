print("Ingrese tipo de cliente:")
print("1 = VIP")
print("2 = Regular")
print("----------")
tipoCliente = int(input("Opción: "))

montoCompra = float(input("Ingrese el monto de la compra: "))

descuento = 0
montoFinal = 0

if montoCompra > 0:
    match tipoCliente:
        case 1:  # Cliente VIP
            if montoCompra > 100:
                descuento = montoCompra * 0.20
            else:
                descuento = montoCompra * 0.10
            montoFinal = montoCompra - descuento

        case 2:  # Cliente Regular
            if montoCompra > 200:
                descuento = montoCompra * 0.10
            else:
                descuento = montoCompra * 0.05
            montoFinal = montoCompra - descuento

        case _:  # Otro tipo de cliente
            print("Tipo de cliente inválido.")

    # if tipoCliente in (1, 2):
    print("Descuento aplicado: S/", descuento)
    print("Monto final a pagar: S/", montoFinal)
else:
    print("Monto de compra inválido.")
