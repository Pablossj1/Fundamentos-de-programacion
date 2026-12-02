Algoritmo CalcularEsfera
    Definir radio, area, volumen Como Real
    
    Escribir "Ingrese el radio de la esfera: "
    Leer radio
    
    // Fórmulas
    area <- 4 * PI * (radio * radio)
    volumen <- (4 / 3) * PI * (radio * radio * radio)
    
    Escribir "----------------------------------------"
    Escribir "Área de la esfera: ", area
    Escribir "Volumen de la esfera: ", volumen
FinAlgoritmo