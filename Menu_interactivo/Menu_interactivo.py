opcion = 0

while opcion != 5:
    print("===== MENÚ CALCULADORA =====")
    print("1. Suma")
    print("2. Resta")
    print("3. Multiplicación")
    print("4. División")
    print("5. Salir")
    opcion = int(input("Seleccione una opción (1-5): "))

    if opcion == 1:
        num1 = int(input("Ingrese el primer número: "))
        num2 = int(input("Ingrese el segundo número: "))
        resultado = num1 + num2
        print("Resultado de la suma:", resultado)

    elif opcion == 2:
        num1 = int(input("Ingrese el primer número: "))
        num2 = int(input("Ingrese el segundo número: "))
        resultado = num1 - num2
        print("Resultado de la resta:", resultado)

    elif opcion == 3:
        num1 = int(input("Ingrese el primer número: "))
        num2 = int(input("Ingrese el segundo número: "))
        resultado = num1 * num2
        print("Resultado de la multiplicación:", resultado)

    elif opcion == 4:
        num1 = int(input("Ingrese el primer número: "))
        num2 = int(input("Ingrese el segundo número: "))
        if num2 != 0:
            resultado = num1 / num2
            print("Resultado de la división:", resultado)
        else:
            print("Error: No se puede dividir entre cero.")

    elif opcion == 5:
        print("Gracias por usar la calculadora. ¡Hasta luego!")

    else:
        print("Error: opción inválida. Intente nuevamente.")

    print("--------------------------------------------")  # Línea en blanco para separar iteraciones