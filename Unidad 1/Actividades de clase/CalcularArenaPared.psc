Algoritmo CalcularArenaPared
    Definir largo, alto, area, arenaTotal Como Real
    
    Escribir "Ingrese el largo de la pared (en metros): "
    Leer largo
    
    Escribir "Ingrese el alto de la pared (en metros): "
    Leer alto
    
    area <- largo * alto
    arenaTotal <- area * 0.5
    
    Escribir "----------------------------------------"
    Escribir "Área total de la pared: ", area, " m²"
    Escribir "Cantidad de arena necesaria: ", arenaTotal, " m³"
FinAlgoritmo
