#Diseñe un programa que imprima y sume la siguiente serie;
# 3,10,17,24...94
suma = 0
can = 0
for i in range (3,95,7):
    print(i)
    suma +=i
    can=can+1
print("suma",suma)
print("cantidad",can)