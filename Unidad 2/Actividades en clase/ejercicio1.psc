Algoritmo ejercicio1
	
		Definir num, unidades, decenas Como Entero
		Definir cadenaTexto Como Caracter
		
		Escribir "Introduzca un número (0 a 99): " Sin Saltar
		Leer num
		
		unidades <- num MOD 10
		decenas <- trunc(num / 10)
		cadenaTexto <- ""
		
		Segun decenas Hacer
			0: cadenaTexto <- ""
			1: cadenaTexto <- "diez"
			2: cadenaTexto <- "veinte"
			3: cadenaTexto <- "treinta"
			4: cadenaTexto <- "cuarenta"
			5: cadenaTexto <- "cincuenta"
			6: cadenaTexto <- "sesenta"
			7: cadenaTexto <- "setenta"
			8: cadenaTexto <- "ochenta"
			9: cadenaTexto <- "noventa"
		FinSegun
		
		Segun unidades Hacer
			0: 
				cadenaTexto <- cadenaTexto + ""
			1: 
				Si decenas = 1 Entonces
					cadenaTexto <- "once"
				SiNo
					Si decenas > 1 Entonces
						cadenaTexto <- cadenaTexto + " y uno"
					SiNo
						cadenaTexto <- cadenaTexto + "uno"
					FinSi
				FinSi
			2: 
				Si decenas = 1 Entonces
					cadenaTexto <- "doce"
				SiNo
					Si decenas > 1 Entonces
						cadenaTexto <- cadenaTexto + " y dos"
					SiNo
						cadenaTexto <- cadenaTexto + "dos"
					FinSi
				FinSi
			3: 
				Si decenas = 1 Entonces
					cadenaTexto <- "trece"
				SiNo
					Si decenas > 1 Entonces
						cadenaTexto <- cadenaTexto + " y tres"
					SiNo
						cadenaTexto <- cadenaTexto + "tres"
					FinSi
				FinSi
			4: 
				Si decenas = 1 Entonces
					cadenaTexto <- "catorce"
				SiNo
					Si decenas > 1 Entonces
						cadenaTexto <- cadenaTexto + " y cuatro"
					SiNo
						cadenaTexto <- cadenaTexto + "cuatro"
					FinSi
				FinSi
			5: 
				Si decenas = 1 Entonces
					cadenaTexto <- "quince"
				SiNo
					Si decenas > 1 Entonces
						cadenaTexto <- cadenaTexto + " y cinco"
					SiNo
						cadenaTexto <- cadenaTexto + "cinco"
					FinSi
				FinSi
			6: 
				Si decenas > 1 Entonces
					cadenaTexto <- cadenaTexto + " y seis"
				SiNo
					cadenaTexto <- cadenaTexto + "seis"
				FinSi
			7: 
				Si decenas > 1 Entonces
					cadenaTexto <- cadenaTexto + " y siete"
				SiNo
					cadenaTexto <- cadenaTexto + "siete"
				FinSi
			8: 
				Si decenas > 1 Entonces
					cadenaTexto <- cadenaTexto + " y ocho"
				SiNo
					cadenaTexto <- cadenaTexto + "ocho"
				FinSi
			9: 
				Si decenas > 1 Entonces
					cadenaTexto <- cadenaTexto + " y nueve"
				SiNo
					cadenaTexto <- cadenaTexto + "nueve"
				FinSi
		FinSegun
		
		Escribir cadenaTexto
FinAlgoritmo
	
	
	
	
	
	
