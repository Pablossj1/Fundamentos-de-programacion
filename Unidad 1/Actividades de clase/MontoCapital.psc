Algoritmo MontoCapital
    Definir capital, tasa, interes, total Como Real
    
    Escribir "Ingrese la cantidad de capital inicial: "
    Leer capital
    Escribir "Ingrese la tasa de interés vigente (en porcentaje, ej. 5 para 5%): "
    Leer tasa
    
    interes <- capital * (tasa / 100)
    total <- capital + interes
    
    Escribir "----------------------------------------"
    Escribir "Interés ganado: $", interes
    Escribir "Monto total acumulado: $", total
FinAlgoritmo