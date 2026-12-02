Algoritmo Ejercicio04
	Definir opcion Como Entero
	Definir operando1, operando2, resultado Como Real
	Definir cadenaTexto Como Caracter
	
	Escribir "Introduce el valor del operando 1: " Sin Saltar
	Leer operando1
	Escribir "Introduce el valor del operando 2: " Sin Saltar
	Leer operando2
	
	Escribir " Menu de opciones de Operaciones Basicas "
	Escribir " 1.- Suma "
	Escribir " 2.- Multiplicacion "
	Escribir " 3.- Division "
	Escribir " Elige una Opcion [1..2..3] " Sin Saltar
	Leer opcion
	
	Segun opcion Hacer
		1:
			resultado <- operando1 + operando2
			cadenaTexto <- "el resultado de la suma es " + ConvertirATexto(resultado)
		2:
			resultado <- operando1 * operando2
			cadenaTexto <- "el resultado de la multiplicacion es: " + ConvertirATexto(resultado)
		3:
			resultado <- operando1 / operando2
			cadenaTexto <- "el resultado de la division es " + ConvertirATexto(resultado)
		De Otro Modo:
			cadenaTexto <- "opcion no reconocida"
	FinSegun
	
	Escribir cadenaTexto
FinAlgoritmo