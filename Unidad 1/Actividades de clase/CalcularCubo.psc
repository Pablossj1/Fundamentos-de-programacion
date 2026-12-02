Algoritmo CalcularCubo
    Definir lado, ab, al, at, v Como Real
    
    Escribir "Ingrese la longitud del lado del cubo: "
    Leer lado
    
    // Fórmulas
    ab <- lado * lado
    al <- 4 * (lado * lado)
    at <- 6 * (lado * lado)
    v <- lado * lado * lado
    
    Escribir "----------------------------------------"
    Escribir "Área de la base (AB): ", ab
    Escribir "Área lateral (AL): ", al
    Escribir "Área total (AT): ", at
    Escribir "Volumen (V): ", v
FinAlgoritmo