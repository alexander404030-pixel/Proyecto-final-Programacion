 Caso 3 — Préstamos de Biblioteca (`frmPrestamos`)

jOHAN ALEXANDER ESCARFULLER ARIAS 
Matrícula:2026-0223

Descripción
Aplicación de escritorio desarrollada en un único formulario (`frmPrestamos`) para gestionar el préstamo y la devolución de libros en una biblioteca, calculando automáticamente la fecha límite, los días de retraso y la mora acumulada (`RD$25` por cada día de retraso) mediante `DateTimePicker`, `ErrorProvider` y `MessageBox`.

Reglas de negocio
Fecha límite:** `Fecha del préstamo + Días`
Mora por día de retraso:** `RD$25` por cada día vencido
Acumulador:** se mantiene un acumulador general de la mora cobrada durante la sesión.

 Datos de entrada

| Control / Campo | Tipo de dato / Entrada | Validación (`ErrorProvider`) |
| :--- | :--- | :--- |
| `txtEstudiante` | Texto | Muestra error si está vacío o contiene números o símbolos |
| `txtCodigo` | Texto / Numérico | Muestra error si no tiene exactamente 4 dígitos |
| `txtTitulo` | Texto | Muestra error si está vacío |
| `txtDias` | Entero | Muestra error si no es un número entero entre `1` y `15` |
| Fecha del préstamo (`DateTimePicker`) | Fecha | Fecha en que se realiza el préstamo |
| `dtpDevolucion` | Fecha | Muestra error si es anterior a la fecha del préstamo |

 Eventos / Acciones
 Prestar* valida los campos, muestra la fecha límite calculada y bloquea los datos del préstamo.
  Devolver: calcula los días de retraso y la mora correspondiente, acumula la mora cobrada y desbloquea los campos.
Salir:solicita confirmación y cierra la aplicación.

 Proceso
1. Se ingresan los datos del préstamo (`txtEstudiante`, `txtCodigo`, `txtTitulo`, `txtDias` y la fecha de préstamo).
2. Al presionar Prestar, se validan los campos con `ErrorProvider`; si hay campos inválidos, se muestra un mensaje de alerta de error. Si son válidos, se calcula y muestra la fecha límite (`fecha préstamo + días`) y se bloquean los campos del préstamo.
3. Al registrar la devolución (`dtpDevolucion`) y presionar Devolver, se verifica que exista un préstamo registrado y que la fecha de devolución no sea anterior a la fecha del préstamo.
4. Si la devolución es posterior a la fecha límite, se calculan los días de retraso y el monto de mora (`días de retraso × RD$25`), se suma al acumulador de mora cobrada, se muestra la información/advertencia correspondiente y se desbloquean los campos para un nuevo registro.
5. Al presionar Salir, se pide confirmación (`Sí/No`) antes de cerrar el formulario.

Salida

 Caso de prueba de referencia
Estudiante: Marta López
Código: `1001`
Título: Lógica
Fecha del préstamo:** `01/12/2026`
Días: `3`
Fecha límite calculada: `04/12/2026`
Devuelto el (`dtpDevolucion`): `08/12/2026`
Resultado: `4` días de retraso — Mora: `RD$100.00`

 Mensajes de alerta (`MessageBox`)
Error: hay campos inválidos.
Warning: devolver sin un préstamo registrado o entregar con retraso.
Question (`Sí/No`): confirmar la devolución y salir.
Information:** días de retraso y mora a pagar.

## Capturas
* *[Insertar captura del formulario al registrar el préstamo y mostrar la fecha límite]*
* *[Insertar captura de validación con `ErrorProvider` o `MessageBox`]*
* *[Insertar captura del caso de prueba devuelto el `08/12/2026` con `4` días de retraso y mora de `RD$100.00`]*
