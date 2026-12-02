Algoritmo amatricula_Ejercicio1
    Definir Lbarda, Abarda, Areabarda Como Entero
    Definir Lladrillo, Aladrillo, Ajuntav, Anjuntah, NL Como Real
    
    Lbarda <- 5
    Abarda <- 2
    Areabarda <- Lbarda * Abarda
    
    Escribir "introduce la altura del ladrillo"
    Leer Aladrillo
    Escribir "introduce longitud del ladrillo"
    Leer Lladrillo
    Escribir "introduce la ancho de la junta vertical"
    Leer Ajuntav
    Escribir "introduce la altura de la junta horizontal"
    Leer Anjuntah
    
    NL <- Areabarda / ((Aladrillo + Anjuntah) * (Lladrillo + Ajuntav))
    Escribir "el numero de ladrillos obtenido ", NL
FinAlgoritmo