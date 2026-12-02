Algoritmo PrismaPentagonalEjercicio10
    Definir per, apo, alt, ab, al, at Como Real
    
    Escribir "Ingrese el perímetro de la base: "
    Leer per
    Escribir "Ingrese la apotema: "
    Leer apo
    Escribir "Ingrese la altura del prisma: "
    Leer alt
    
    // Fórmulas
    ab <- (per * apo) / 2
    al <- per * alt
    at <- (2 * ab) + al
    
    Escribir "----------------------------------------"
    Escribir "Área de la base: ", ab
    Escribir "Área lateral: ", al
    Escribir "Área total: ", at
FinAlgoritmo
