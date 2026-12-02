Algoritmo Ejercicio1
    Definir ciclo, divisor, dividendo, residuo Como Entero
    ciclo <- 0
    Escribir "introduce el valor de divisor"
    Leer divisor
    Escribir "indroduce el valor del dividendo"
    Leer dividendo
    residuo <- dividendo
    
    Mientras residuo >= divisor Hacer
        residuo <- residuo - divisor
        ciclo <- ciclo + 1
    FinMientras
    
    Escribir "el cociente ", ciclo, " residuo ", residuo
FinAlgoritmo
