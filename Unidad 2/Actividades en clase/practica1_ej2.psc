Algoritmo DivisionRestas
    Definir numCiclo, numDivisor, numDividendo, numResiduo Como Entero
    numCiclo <- 0
    
    Escribir "Introduce el divisor:"
    Leer numDivisor
    Escribir "Introduce el dividendo:"
    Leer numDividendo
    
    numResiduo <- numDividendo
    
    Mientras numResiduo >= numDivisor Hacer
        numResiduo <- numResiduo - numDivisor
        numCiclo <- numCiclo + 1
    FinMientras
    
    Escribir "Cociente: ", numCiclo, " Residuo: ", numResiduo
FinAlgoritmo
