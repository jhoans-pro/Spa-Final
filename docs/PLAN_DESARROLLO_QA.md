# Spa-Final · Plan de desarrollo y QA

## 1. Roles (propuesta, ajustar con los nombres del equipo)

| Rol | Responsable | Tarea | Archivos principales |
|---|---|---|---|
| Dev 1 | _(nombre)_ | Validaciones del registro de clientes | `ViewModels/RegistroClienteViewModel.cs`, `Controllers/ClienteController.cs`, `Views/Cliente/Registro.cshtml` |
| Dev 2 | _(nombre)_ | Vigencia de promociones | `Services/PromocionService.cs`, `Services/PromocionVigenciaWorker.cs`, `Controllers/AdministradorController.cs`, `Views/Administrador/*promocion*.cshtml` |
| Dev 3 | _(nombre)_ | Reporte de citas por período | `Controllers/CitaController.cs` (región Reporte), `ViewModels/ReporteCitasViewModel.cs`, `Views/Cita/ReporteCitas.cshtml` |
| QA 1 | _(nombre)_ | Prueba registro y promociones (casos RC y PR) | — |
| QA 2 | _(nombre)_ | Prueba reporte y regresión general (casos RP y RG) | — |

Reglas de trabajo:
- Cada dev trabaja en su rama: `feature/registro-validaciones`, `feature/promocion-vigencia`, `feature/reporte-citas`.
- QA no prueba código propio: quien desarrolla una tarea no la aprueba.
- Un bug se reporta con: ID del caso, pasos, resultado esperado, resultado obtenido y captura.
- Antes de probar, ejecutar `Database/spa_db_nuevo.sql` (recrea la BD con datos de prueba) o, si ya existe, `Database/actualizacion_reclamos.sql`.
- Accesos de prueba: admin `admin` / `Admin2026!` · cliente `maria@mail.com` / `Spa12345`.
- Pruebas automatizadas: `dotnet test Spa.Tests` (deben pasar todas antes de cada entrega).

## 2. Casos de prueba

### RC · Registro de clientes (`/Cliente/Registro`)

| ID | Caso | Datos de entrada | Resultado esperado |
|---|---|---|---|
| RC-01 | Registro válido | DNI 11223344, Nombre "Ana Lucía", Apellido "Ríos", correo ana@mail.com, celular 987654321, contraseña Spa12345 (x2) | Cuenta creada, inicia sesión y redirige a Inicio |
| RC-02 | DNI con menos de 8 dígitos | 1234567 | "El DNI debe contener exactamente 8 números." |
| RC-03 | DNI con letras | 1234ABCD | No deja escribir letras; si llegan al servidor, mismo mensaje que RC-02 |
| RC-04 | DNI repetido | DNI de un cliente existente | "Ya existe una cuenta registrada con este DNI." |
| RC-05 | Nombre con números o símbolos | "Juan3", "Ana@" | "El nombre solo puede contener letras y espacios." |
| RC-06 | Nombre de 1 carácter | "A" | "El nombre debe tener entre 2 y 50 caracteres." |
| RC-07 | Nombre de más de 50 caracteres | 51 letras | El input no permite escribir más de 50; el servidor también lo rechaza |
| RC-08 | Espacios sobrantes | "  Ana   Lucía  " | Se guarda como "Ana Lucía" |
| RC-09 | Correo inválido | "ana@", "ana@mail", "ana mail.com" | "Ingrese un correo válido…" |
| RC-10 | Correo repetido (mayúsculas) | MARIA@MAIL.COM (ya existe maria@mail.com) | "Ya existe una cuenta registrada con este correo." |
| RC-11 | Contraseña corta | "Ab1" | "La contraseña debe tener entre 8 y 30 caracteres." |
| RC-12 | Contraseña sin número / sin letra | "abcdefgh" / "12345678" | "…al menos una letra y un número, sin espacios." |
| RC-13 | Contraseñas distintas | Spa12345 / Spa12346 | "Las contraseñas no coinciden." |
| RC-14 | Validación de servidor sin JavaScript | Desactivar JS en el navegador y repetir RC-02, RC-05, RC-09 | Los mismos mensajes aparecen desde el servidor |
| RC-15 | Login con correo en mayúsculas | MARIA@mail.com + Spa12345 | Inicia sesión |
| RC-16 | Celular inválido | 87654321 / 98765432 | "Ingresa un celular válido de 9 dígitos que empiece con 9." |
| RC-17 | Mostrar contraseña | Marcar "Mostrar contraseña" | Se ven los caracteres de ambos campos |

### PR · Vigencia de promociones (`/Administrador/Promociones`)

| ID | Caso | Pasos / datos | Resultado esperado |
|---|---|---|---|
| PR-01 | Crear promoción vigente | Nombre, descripción, precio 150, imagen PNG, Inicio = hoy, Fin = hoy + 10 | Estado "Vigente · Quedan 10 día(s)"; aparece en `/Promociones` y en el combo de `/Cita/Crear` |
| PR-02 | Crear con fin anterior al inicio | Inicio = hoy + 5, Fin = hoy + 1 | "La fecha de fin no puede ser anterior a la fecha de inicio." |
| PR-03 | Crear con fin en el pasado | Fin = ayer | "La fecha de fin no puede ser anterior a hoy." |
| PR-04 | Promoción programada | Inicio = hoy + 3 | Estado "Programada"; NO aparece en la web pública todavía |
| PR-05 | Último día de vigencia | Fin = hoy | Estado "Vigente · Termina hoy"; sí aparece en la web |
| PR-06 | Vencimiento automático | En BD: `UPDATE promociones SET FechaFin = CURDATE() - INTERVAL 1 DAY WHERE Id = X;` y reiniciar la app | Al arrancar, la promoción queda `Activa = 0` sin abrir el panel; en el panel se ve "Vencida" |
| PR-07 | Forzar activa una vencida | Editar una vencida, marcar "Promoción activa" y guardar sin cambiar la fecha | Mensaje "…quedó INACTIVA porque su fecha de fin ya pasó." |
| PR-08 | Reactivar extendiendo la fecha | Editar una vencida, Fin = hoy + 7, marcar activa | Vuelve a "Vigente" |
| PR-10 | Validaciones del formulario | Nombre vacío, descripción de 5 letras, precio 0 | Un mensaje por cada campo; no se guarda |
| PR-11 | Imagen inválida | Subir un .pdf, un .exe renombrado a .jpg y una imagen de 3 MB | "Formato no permitido", "no es una imagen válida", "más de 2 MB" |
| PR-12 | Editar sin cambiar imagen | Editar el precio y guardar sin subir archivo | Se conserva la imagen anterior |
| PR-13 | Vigencia visible al cliente | Ver /Promociones | Cada tarjeta muestra "Válido hasta dd/mm/aaaa" |
| PR-09 | Reservar con una promoción vencida | Con la página de citas abierta, vencer la promo en BD y enviar el formulario | "La promoción seleccionada no está disponible." |

### RP · Reporte de citas (`/Cita/ReporteCitas`, requiere sesión de administrador)

| ID | Caso | Pasos / datos | Resultado esperado |
|---|---|---|---|
| RP-01 | Carga inicial | Abrir sin parámetros | Muestra el mes actual (1.º al último día) |
| RP-02 | Rango válido | Inicio 01/11, Fin 15/11 | Solo citas entre esas fechas, ordenadas por fecha |
| RP-03 | Bordes del rango | Citas a las 00:00 del día inicial y a las 23:59 del día final | Ambas se incluyen; una del día siguiente a las 00:00 NO |
| RP-04 | Inicio mayor que fin | Inicio 20/11, Fin 10/11 (vía URL) | "La fecha de inicio no puede ser posterior a la fecha de fin." y no muestra la tabla |
| RP-05 | Rango mayor a 366 días | 01/01/2024 – 31/12/2026 | "El período no puede superar 366 días." |
| RP-06 | Período sin citas | Un mes futuro | "No se encontraron citas…" y totales en 0 |
| RP-07 | Totales | Comparar con `SELECT COUNT(*), SUM(TotalFinal) FROM citas WHERE FechaHora >= 'ini' AND FechaHora < 'fin+1';` | KPIs iguales al SQL |
| RP-08 | Resumen por servicio | Período con varios servicios | Suma de "Citas" del resumen = Total de citas |
| RP-09 | Accesos rápidos | Hoy / Esta semana / Este mes / Mes pasado | Fechas correctas en los inputs |
| RP-10 | Exportar CSV | Botón "Descargar CSV / Excel" | Archivo `Reporte_Citas_AAAAMMDD_AAAAMMDD.csv` con las mismas filas y fila TOTAL; abre bien en Excel (tildes OK) |
| RP-11 | Rendimiento | `EXPLAIN SELECT * FROM citas WHERE FechaHora >= '2026-11-01' AND FechaHora < '2026-12-01';` | Usa el índice `IX_Citas_FechaHora` |

### CI · Agenda tu cita (`/Cita/Crear`)

| ID | Caso | Pasos / datos | Resultado esperado |
|---|---|---|---|
| CI-01 | Reserva válida (cliente VIP) | Iniciar sesión como maria@mail.com, Masaje Relajante 60 min, 1 persona, 11:00 | Mensaje "¡Cita registrada!… Total a pagar: S/ 76.50" |
| CI-02 | Resumen de precio en vivo | Cambiar servicio, duración y personas | El total se actualiza al instante |
| CI-03 | Precio igual en todas partes | Comparar /Servicios, el formulario y el reporte para Facial Profundo Individual | S/ 90 en los tres |
| CI-04 | Duración manipulada | Con F12 cambiar la duración a "45 min" y enviar | "Selecciona una duración válida para este servicio." |
| CI-05 | Personas | "Para dos" oculta el selector y cobra S/ 158 una vez · Cámara Seca 30 min × 3 = S/ 210 · personas=9 (F12) → error | Según lo indicado |
| CI-06 | Horario límite | Masaje 60 min a las 20:00 (válido) y a las 20:15 (opción deshabilitada; por F12 → error con la última hora disponible) | Según lo indicado |
| CI-07 | Domingo | Elegir un domingo en el calendario | Se puede reservar (se atiende todos los días) |
| CI-08 | Datos personales manipulados | Con F12 agregar `Dni` o `tipoCliente` al formulario | Se ignoran: la cita queda a nombre del cliente de la sesión |
| CI-09 | Cruce de horario | Reservar Masaje Relajante 60 min 11:00 y luego otro Masaje Relajante 11:30 el mismo día | "Masaje Relajante está ocupado de 11:00 a 12:00" |
| CI-10 | Error conserva datos | Enviar con celular inválido | Mensaje en el campo y el resto de datos sigue escrito |
| CI-12 | Cliente VIP con sesión | Iniciar sesión como maria@mail.com y reservar | Datos personales bloqueados, resumen con "Descuento VIP −15%" |
| CI-13 | Invitado intenta agendar | Sin sesión, clic en "Agenda tu cita" o en "Quiero este masaje" | Login con aviso "Para agendar una cita necesitas una cuenta"; al entrar o registrarse vuelve a la cita con el servicio elegido |
| CI-14 | Solo horarios libres | Reservar Masaje Relajante 60 min a las 11:00; volver a abrir el formulario para el mismo día | 11:00, 11:15, 11:30 y 11:45 ya no aparecen en la lista |

### SEG · Seguridad

| ID | Caso | Pasos | Resultado esperado |
|---|---|---|---|
| SEG-01 | DEF-001 (regresión) | Como invitado abrir /Administrador/Panel, /Administrador/Promociones y /Cita/ReporteCitas | Redirige al login de administrador |
| SEG-02 | Menú público | Navegar como invitado | No aparece "Reportes" ni el botón "Administrador" |
| SEG-03 | Cerrar sesión admin | En el panel → "Cerrar sesión" y luego "Atrás" en el navegador | Vuelve a pedir login |
| SEG-04 | Contraseñas cifradas | `SELECT Password FROM clientes;` | Solo hashes (empiezan con "AQAAAA"), nunca la contraseña |
| SEG-05 | Fuerza bruta | 5 contraseñas incorrectas seguidas | "Demasiados intentos fallidos. Espera 5 minutos" |
| SEG-06 | Redirección abierta | /Cliente/Login?returnUrl=https://google.com e iniciar sesión | Se queda en el sitio (Inicio) |

### CT · Contacto y contenido

| ID | Caso | Resultado esperado |
|---|---|---|
| CT-01 | Enviar el formulario del footer con datos válidos | "¡Gracias! Recibimos tu mensaje" y aparece en el panel |
| CT-02 | Mensaje de menos de 10 caracteres o correo inválido | Mensaje de error, no se guarda |
| CT-03 | Horario en footer, formulario de citas y asistente | Todos dicen "Lunes a domingo, 10:00 a. m. a 9:00 p. m." |
| CT-05 | Cuadros de texto uniformes | En los logins, registro y formularios todos los campos tienen la misma altura |
| CT-04 | URL inexistente (/abc) | Página "PÁGINA NO ENCONTRADA" con el diseño del sitio |

### LR · Libro de Reclamaciones (`/LibroReclamaciones`, público)

| ID | Caso | Resultado esperado |
|---|---|---|
| LR-01 | Enlace visible | En el footer de todas las páginas aparece "Libro de Reclamaciones" |
| LR-02 | Registro válido | Constancia con N.º (ej. 000001-2026), fecha límite de respuesta y botón Imprimir |
| LR-03 | Campos obligatorios vacíos | Mensaje debajo de cada campo; no se guarda |
| LR-04 | DNI de 7 dígitos / CE de 3 caracteres | Mensaje de documento inválido |
| LR-05 | Menor de edad sin apoderado | "Indica el nombre de tu padre, madre o apoderado" |
| LR-06 | Sin marcar la declaración | "Debes aceptar la declaración" |
| LR-07 | Bandeja del admin | /Administrador/Reclamos lista pendientes primero, con fecha límite; filtros Pendientes/Atendidos |
| LR-08 | Responder | Respuesta de 20+ caracteres → estado Atendido con fecha; el panel descuenta el pendiente |
| LR-09 | Privacidad de la constancia | Cambiar el código de la URL de la constancia | "Página no encontrada" (no se pueden ver reclamos ajenos) |

### AN · Pantalla de carga y transiciones

| ID | Caso | Resultado esperado |
|---|---|---|
| AN-01 | Primera visita | Aparece la pantalla con el logo ~1 s y se desvanece |
| AN-02 | Navegar entre páginas | La página sale y entra con un desvanecido suave; la intro completa no se repite en la misma sesión |
| AN-03 | Scroll en Servicios/Promociones | Las tarjetas aparecen escalonadas |
| AN-04 | "Reducir movimiento" activado en Windows | Sin animaciones; todo el contenido visible |

### AS · Asistente virtual

| ID | Caso | Resultado esperado |
|---|---|---|
| AS-01 | Abrir el chat | Saludo (con nombre si hay sesión) y menú de opciones |
| AS-02 | Escribir "¿cuánto cuesta un masaje?" | Lista de servicios con precios |
| AS-03 | Escribir "¿abren los domingos?" | Horario lunes a domingo, dirección y teléfonos |
| AS-04 | Agendar como invitado | Al confirmar pide iniciar sesión o registrarse; al entrar abre el formulario completado |
| AS-05 | Agendar con sesión | Servicio → duración → personas → fecha → horas libres → resumen con total → formulario completado |
| AS-06 | Cambiar de página con el chat abierto | La conversación se conserva |

### RG · Regresión

| ID | Caso | Resultado esperado |
|---|---|---|
| RG-01 | Reservar una cita normal (sin promoción) | Se registra igual que antes |
| RG-02 | Reservar el mismo servicio y horario dos veces | Mensaje de horario ocupado (índice único) |
| RG-03 | Login de una cuenta antigua con contraseña en texto plano | Inicia sesión y la contraseña queda guardada como hash |
| RG-04 | Prueba de carga k6 (300 usuarios) sobre `/Promociones` y `/Cita/Crear` | Sin errores ni degradación respecto a la medición anterior |
