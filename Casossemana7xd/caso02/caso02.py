#Diseñe un programa para ejecutar la tabla de multiplicaciòn 
#segun el numero ingresado por el usuario
numero = int(input("Ingrese un numero:"))
for i in range (1,13):
 producto = numero * i
 print(f"{i} * {numero} = {producto}")