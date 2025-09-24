carrera = input("Ingrese la carrera: ").upper()


if carrera == "MEDICINA":
    costo_ciclo = 22500
elif carrera == "ENFERMERÍA":
    costo_ciclo = 15300
elif carrera == "PSICOLOGÍA":
    costo_ciclo = 12000
elif carrera == "NUTRICIÓN":
    costo_ciclo = 10000
elif carrera == "ELECTRÓNICA":
    costo_ciclo = 17000
elif carrera == "SISTEMAS":
    costo_ciclo = 17500
elif carrera == "INDUSTRIAL":
    costo_ciclo = 17500
elif carrera == "MECATRÓNICA":
    costo_ciclo = 20300
elif carrera == "ADMINISTRACIÓN":
    costo_ciclo = 13500
elif carrera == "CONTABILIDAD":
    costo_ciclo = 14000
elif carrera == "MARKETING":
    costo_ciclo = 16700
elif carrera == "INICIAL":
    costo_ciclo = 10000
elif carrera == "PRIMARIA":
    costo_ciclo = 12000
elif carrera == "SECUNDARIA":
    costo_ciclo = 12000
else:
    print("Carrera no válida.")
    exit()


creditos = int(input("Ingrese créditos: "))
if 1 <= creditos <= 12:
    costo_ciclo *= 0.75
elif 13 <= creditos <= 22:
    costo_ciclo *= 1.0
elif 23 <= creditos <= 26:
    costo_ciclo *= 1.15
else:
    print("Cantidad de créditos no válida.")
    exit()


promedio = float(input("Ingrese promedio: "))
if promedio >= 16:
    costo_ciclo *= 0.90


colegio = input("¿Proviene de colegio nacional? (SI/NO): ").upper()
if colegio == "SI":
    costo_ciclo *= 0.85


pago = input("¿Desea pagar al contado? (SI/NO): ").upper()
if pago == "SI":
    monto_total = costo_ciclo * 0.95
    print("Monto total a pagar:", monto_total)
else:
    monto_total = costo_ciclo * 1.05
    print("Monto total a pagar:", monto_total)
    print("Pago mensual (5 cuotas):", monto_total / 5)

