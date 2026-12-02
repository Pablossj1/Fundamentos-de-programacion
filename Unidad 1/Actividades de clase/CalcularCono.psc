Algoritmo CalcularCono
    Definir radio, generatriz, altura, areaBase, areaLateral, areaTotal, volumen Como Real
    
    Escribir "Ingrese el radio del cono: "
    Leer radio
    Escribir "Ingrese la generatriz del cono: "
    Leer generatriz
    Escribir "Ingrese la altura del cono: "
    Leer altura
    
    // Fórmulas
    areaBase <- PI * (radio * radio)
    areaLateral <- PI * radio * generatriz
    areaTotal <- areaBase + areaLateral
    volumen <- (areaBase * altura) / 3
    
    Escribir "----------------------------------------"
    Escribir "Área de la base: ", areaBase
    Escribir "Área lateral: ", areaLateral
    Escribir "Área total: ", areaTotal
    Escribir "Volumen del cono: ", volumen
FinAlgoritmo
