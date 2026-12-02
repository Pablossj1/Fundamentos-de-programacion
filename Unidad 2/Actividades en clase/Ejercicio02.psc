
	Algoritmo Ejercicio02
		Definir num Como Entero
		Definir cadenaTexto Como Caracter
		
		Escribir " Menu de Opciones "
		Escribir " 1.-Opcion 1 "
		Escribir " 2.-Opcion 2 "
		Escribir " 3.-Opcion 3 "
		Escribir " 4.-Opcion 4 "
		Escribir " Eliga una opcion [1..4]--> " Sin Saltar
		
		Leer num
		
		Segun num Hacer
			1: 
				cadenaTexto <- "Elegiste la opcion 1"
			2: 
				cadenaTexto <- "Elegiste la opcion 2"
			3: 
				cadenaTexto <- "Elegiste la opcion 3"
			4: 
				cadenaTexto <- "Elegiste la opcion 4"
			De Otro Modo:
				cadenaTexto <- "Elegiste una opcion que no existe"
		FinSegun
		
		Escribir ""
		Escribir cadenaTexto
FinAlgoritmo

