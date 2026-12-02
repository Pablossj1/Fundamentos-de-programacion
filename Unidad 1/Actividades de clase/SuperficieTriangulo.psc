Algoritmo SuperficieTriangulo
    Definir x1, y1, x2, y2, x3, y3, area Como Real
    
    Escribir "Ingrese la coordenada X del punto P1: "
    Leer x1
    Escribir "Ingrese la coordenada Y del punto P1: "
    Leer y1
    
    Escribir "Ingrese la coordenada X del punto P2: "
    Leer x2
    Escribir "Ingrese la coordenada Y del punto P2: "
    Leer y2
    
    Escribir "Ingrese la coordenada X del punto P3: "
    Leer x3
    Escribir "Ingrese la coordenada Y del punto P3: "
    Leer y3
    
    // Cálculo del área con valor absoluto (abs)
    area <- 0.5 * ABS(x1 * (y2 - y3) + x2 * (y3 - y1) + x3 * (y1 - y2))
    
    Escribir "----------------------------------------"
    Escribir "La superficie (área) del triángulo es: ", area
FinAlgoritmo
