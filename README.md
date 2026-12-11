# Examen-final

# Nombre: Jesica Delgado
# Matricula: 2024-3909

# Descripción del programa: 

Este programa es una aplicación de escritorio desarrollada en C# utilizando Windows Forms, destinada a gestionar las reservas del hotel Brisas del Este.

Permite registrar los datos personales de los huéspedes, seleccionar el tipo de habitación y especificar la cantidad de noches de estadía. El sistema realiza automáticamente los cálculos correspondientes al importe, descuento, ITBIS y total que debe pagar cada huésped.

La aplicación utiliza el control ErrorProvider para validar los campos y MessageBox para mostrar mensajes de error, advertencia, confirmación e información.

También permite llevar un contador de reservas registradas y un acumulador de los ingresos obtenidos por el hotel.


# Datos de entrada:

1. Nombre completo del huésped.

2. Número de teléfono.

3. Número de habitación (del 101 al 120).

4. Tipo de habitación:

5. Sencilla: RD$2,000 por noche.

6. Doble: RD$3,200 por noche.

7. Suite: RD$5,500 por noche.

8. Cantidad de noches de estadía (entre 1 y 30).
   

# Datos que procesa: 

Datos que procesa:

El programa valida que el nombre del huésped no esté vacío ni contenga números o símbolos, que el teléfono tenga 10 dígitos (se permiten guiones), que la habitación esté entre 101 y 120, que se haya seleccionado un tipo de habitación y que la cantidad de noches sea un número entero entre 1 y 30.

También realiza los siguientes procesos:

1. Obtiene la tarifa según el tipo de habitación seleccionado.

2. Calcula el importe multiplicando la tarifa por la cantidad de noches.

3. Aplica un descuento del 10 % cuando la estadía es de 5 noches o más.

4. Calcula el ITBIS del 18 % sobre el importe después del descuento.

5. Calcula el total que debe pagar el huésped.

6. Solicita confirmación de gerencia cuando la estadía supera las 15 noches.

7. Actualiza el contador de reservas registradas.

8. Actualiza el acumulador de ingresos del hotel.

   
# Datos de salida:

El programa presenta los siguientes resultados:

1. Importe de la reserva.

2. ITBIS aplicado (18 %).

3. Total a pagar.

4. Cantidad de reservas registradas.

5. Ingresos acumulados.

6. Los valores se muestran en pesos dominicanos, con dos decimales.

Además, presenta mensajes de validación cuando existen campos incorrectos, solicita confirmación antes de registrar una reserva y permite limpiar el formulario para realizar una nueva reserva sin borrar los valores acumulados. También permite salir de la aplicación mediante confirmación.

# Capturas del programa en ejecución:

# 1. Estado inicial del formulario:
   
En esta captura se muestra el formulario de reservas al iniciar la aplicación, con los campos vacíos y los valores del contador y acumulador en cero.

   
   <img width="1032" height="527" alt="image" src="https://github.com/user-attachments/assets/5beca036-3d16-4076-9b72-9d30d2820fba" />


# 2. Cálculo realizado:

En esta captura se muestra el registro de una reserva, incluyendo el importe, el descuento aplicado, el ITBIS y el total a pagar.


   <img width="1501" height="565" alt="image" src="https://github.com/user-attachments/assets/4a4ac2ef-b33c-4ce9-a9bc-0f8d3df7f525" />

   

   <img width="1472" height="587" alt="image" src="https://github.com/user-attachments/assets/349220a8-5d64-4f50-bf21-d8b2f6f1dadb" />



# 3. Mensaje de validación:

En esta captura se muestra un mensaje de error cuando se intenta registrar una reserva sin completar correctamente los datos requeridos.


<img width="1376" height="592" alt="image" src="https://github.com/user-attachments/assets/e8dfba92-cc3f-4877-90a9-4e9ee897a54b" />


# 4. Salida del programa:

En esta captura se muestra el mensaje de confirmación antes de cerrar la aplicación.


   <img width="1707" height="585" alt="image" src="https://github.com/user-attachments/assets/d69796a3-35eb-4bb7-906f-98fa79b63d13" />


# Sistema que se utilizó:

Visual Studio Community.

Lenguaje de programación C#.

Windows Forms .NET.


      
