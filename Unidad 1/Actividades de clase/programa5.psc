Algoritmo programa10
	Definir num,num1,m,c,d,u,nu Como Entero
	Escribir "Un numero de cuatro digitos"
	Leer num
	
	m<-trunc(num/1000)
	c<-num mod 100 
	d<-c mod 100
	u<-d mod 10
	num1<-m+u
	Escribir "La suma del primer numero con el ultimo es :", num1
	
	
	
FinAlgoritmo
