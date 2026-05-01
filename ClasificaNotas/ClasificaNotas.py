totalNotas = 0
sumaNotas = 0
maxNota = -21
minNota = 21

contExcelente = 0
contBueno = 0
contAprobado = 0
contDesaprobado = 0

while True:
    nota = int(input("Ingrese una nota entre 0 y 20 (o -1 para terminar): "))
    if nota < 0 or nota > 20:
        print("Error: La nota debe estar entre 0 y 20.")
    else:
        totalNotas += 1
        sumaNotas += nota

        if nota > maxNota:
            maxNota = nota
        if nota < minNota:
            minNota = nota

        if nota >= 17:
            contExcelente += 1
        elif nota >= 14:
            contBueno += 1
        elif nota >= 11:
            contAprobado += 1
        else:
            contDesaprobado += 1
    if nota == -1:
        break

if totalNotas > 0:
    print("Total de notas:", totalNotas)
    print("Promedio:", sumaNotas / totalNotas)
    print("Nota más alta:", maxNota)
    print("Nota más baja:", minNota)
    print("Conteo de notas excelentes:", contExcelente)
    print("Conteo de notas buenas:", contBueno)
    print("Conteo de notas aprobadas:", contAprobado)
    print("Conteo de notas desaprobadas:", contDesaprobado)

