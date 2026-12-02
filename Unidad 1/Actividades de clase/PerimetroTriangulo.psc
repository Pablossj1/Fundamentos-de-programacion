Algoritmo PerimetroTriangulo
    Definir x1, y1, x2, y2, x3, y3 Como Real
    Definir lado1, lado2, lado3, perimetro Como Real
    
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
    
    // Cálculo de las longitudes de los lados usando la fórmula de distancia
    lado1 <- RC((x1 - x2)^2 + (y1 - y2)^2)
    lado2 <- RC((x2 - x3)^2 + (y2 - y3)^2)
    lado3 <- RC((x3 - x1)^2 + (y3 - y1)^2)
    
    // El perímetro es la suma de los tres lados
    perimetro <- lado1 + lado2 + lado3
    
    Escribir "----------------------------------------"
    Escribir "Lado 1 (P1 a P2): ", lado1
    Escribir "Lado 2 (P2 a P3): ", lado2
    Escribir "Lado 3 (P3 a P1): ", lado3
    Escribir "El perímetro del triángulo es: ", perimetro
FinAlgoritmo
