Algoritmo MuroCastillos
    Definir valX, valY, valN, valP Como Real
    Definir valAL, valLL, valJH, valJV Como Real
    Definir AreaNeta, AreaLadrillo, TotalLadrillos Como Real
    
    Escribir "Introduce longitud y altura del muro:"
    Leer valX, valY
    Escribir "Introduce cantidad de castillos y su longitud:"
    Leer valN, valP
    Escribir "Introduce altura y longitud del ladrillo:"
    Leer valAL, valLL
    Escribir "Introduce junta horizontal y vertical:"
    Leer valJH, valJV
    
    AreaNeta <- (valX * valY) - (valN * valP * valY)
    AreaLadrillo <- (valAL + valJH) * (valLL + valJV)
    TotalLadrillos <- AreaNeta / AreaLadrillo
    
    Escribir "El total de ladrillos necesarios es: ", TotalLadrillos
FinAlgoritmo
