Algoritmo InversionBanco
    Definir capital, ganancia, total Como Real
    
    Escribir "Ingrese la cantidad de capital a invertir: "
    Leer capital
    
    // Cálculo de la ganancia (2% de interés mensual)
    ganancia <- capital * 0.02
    total <- capital + ganancia
    
    Escribir "----------------------------------------"
    Escribir "Dinero ganado de intereses: $", ganancia
    Escribir "Dinero total en la cuenta después de un mes: $", total
FinAlgoritmo
