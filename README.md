# Pedidos en la pizzería La Toscana

## Estudiante
- **Nombre:** Set Daniel Sanchez 
- **Matrícula:** 2026-1508

## Descripción del programa
Aplicación en C# con Windows Forms para registrar pedidos de la pizzería La Toscana y calcular el total a pagar. 
Los controles están organizados con Panel y GroupBox.

## Datos de entrada, proceso y salida

**Entrada:** nombre, teléfono, cantidad de pizzas, tamaño, ingredientes extra y tipo de entrega.

**Proceso:** se validan los datos y se calcula:
- Subtotal = (tamaño + ingredientes extra) × cantidad
- Para llevar: 5 % de descuento
- A domicilio: recargo fijo de RD$ 150
- En el local: sin cambio
- Total = subtotal − descuento + recargo

**Salida:** subtotal, descuento, recargo y total con dos decimales, o un mensaje de validación si faltan datos.

## Capturas del formulario

### Estado inicial
(pedidos_Pizzeria_La_Toscana/Capturas/inicial.png)

### Cálculo realizado
(pedidos_Pizzeria_La_Toscana/Capturas/calculo.png)

### Mensaje de validación
(pedidos_Pizzeria_La_Toscana/Capturas/validacion.png)