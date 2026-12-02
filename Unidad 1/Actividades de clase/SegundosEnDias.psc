Algoritmo SegundosEnDias
    Definir dias, segundos Como Real
    
    Escribir "Ingrese el número de días: "
    Leer dias
    
    // 1 día tiene 24 * 60 * 60 = 86400 segundos
    segundos <- dias * 86400
    
    Escribir "----------------------------------------"
    Escribir dias, " día(s) equivalen a ", segundos, " segundos."
FinAlgoritmo
