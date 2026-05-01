        int nota;
        int totalNotas = 0;
        int sumaNotas = 0;
        int maxNota = -21;
        int minNota = 21;

        int contExcelente = 0;
        int contBueno = 0;
        int contAprobado = 0;
        int contDesaprobado = 0;

        do
        {
            Console.Write("Ingrese una nota entre 0 y 20 (o -1 para terminar): ");
            nota = int.Parse(Console.ReadLine());
             if (nota < 0 || nota > 20)
            {
                Console.WriteLine("Error: La nota debe estar entre 0 y 20.");
            }
            else
            {
                totalNotas++;
                sumaNotas += nota;

                if (nota > maxNota)
                    {maxNota = nota;}

                if (nota < minNota)
                    {minNota = nota;}

                if (nota >= 17)
                {
                    contExcelente++;
                }
                else if (nota >= 14)
                {
                     contBueno++;
                }
                else if (nota >= 11)
                {
                    contAprobado++;
                }
                else
                {
                    contDesaprobado++;
                }
            }
        } while (nota != -1);

        if (totalNotas > 0)
        {
            Console.WriteLine("Total de notas: " + totalNotas);
            Console.WriteLine("Promedio: " + (sumaNotas / (double)totalNotas));
            Console.WriteLine("Nota más alta: " + maxNota);
            Console.WriteLine("Nota más baja: " + minNota);
            Console.WriteLine("Conteo de notas excelentes: " + contExcelente);
            Console.WriteLine("Conteo de notas buenas: " + contBueno);
            Console.WriteLine("Conteo de notas aprobadas: " + contAprobado);
            Console.WriteLine("Conteo de notas desaprobadas: " + contDesaprobado);
        }
