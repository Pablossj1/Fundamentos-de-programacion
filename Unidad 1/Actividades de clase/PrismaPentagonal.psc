Algoritmo PrismaPentagonal
    Definir per, apo, alt, ab, al, at, vol Como Real
    
    Escribir "Ingrese el perímetro de la base (PER): "
    Leer per
    Escribir "Ingrese la apotema (APO): "
    Leer apo
    Escribir "Ingrese la altura del prisma (ALT): "
    Leer alt
    
    // Fórmulas
    ab <- (per * apo) / 2
    al <- per * alt
    at <- (2 * ab) + al
    vol <- ab * alt
    
    Escribir "----------------------------------------"
    Escribir "Área de la base (AB): ", ab
    Escribir "Área lateral (AL): ", al
    Escribir "Área total (AT): ", at
    Escribir "Volumen (VOL): ", vol
FinAlgoritmo