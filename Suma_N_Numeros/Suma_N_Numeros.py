print("¿Cuántos números desea sumar?")
N = int(input(""))
if N > 0:
    print("Ingrese un número:")
    numero = int(input(""))

    suma = numero
    mayor = numero
    menor = numero
    contador = 1

    while contador < N:
        print("Ingrese un número:")
        numero = int(input(""))
        suma += numero
        if numero > mayor:
            mayor = numero
        if numero < menor:
            menor = numero
        contador += 1

    promedio = suma / N

    print("Cantidad de números:", N)
    print("Suma total:", suma)
    print("Promedio:", promedio)
    print("El número mayor es:", mayor)
    print("El número menor es:", menor)
else:
    print("La cantidad de números es inválida.")