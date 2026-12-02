# Spa-Final · Informe de correcciones de calidad

Matriz de trazabilidad: **hallazgo → corrección → cómo se verifica**.
Severidad según el análisis de QA (revisión estática del código + prueba exploratoria).
Las pruebas automatizadas están en `Spa.Tests/` (`dotnet test Spa.Tests`); los casos manuales, en `docs/PLAN_DESARROLLO_QA.md`.

## 🔴 Críticos

| ID | Hallazgo | Corrección | Archivos | Verificación |
|---|---|---|---|---|
| DEF-001 / C1 | Panel, promociones y reportes accesibles sin contraseña (también desde "Reportes" como invitado) | Filtro de autorización `[SoloAdmin]` en todo `AdministradorController` y en el reporte/CSV. El login crea sesión de administrador; se agregó "Cerrar sesión". | `Infrastructure/SoloAdminAttribute.cs`, `Controllers/AdministradorController.cs`, `Controllers/CitaController.cs`, `Views/Shared/_AdminLayout.cshtml` | `ControlDeAccesoTests` · SEG-01..03 |
| A1 | "Reportes" en el menú público | Enlace eliminado del menú público | `Views/Shared/_Layout.cshtml` | `El_menu_publico_no_muestra_Reportes` |
| C2 | Contraseñas en texto plano | Hash PBKDF2-SHA512 (100 000 iteraciones, sal aleatoria). Cuentas antiguas en texto plano se convierten a hash automáticamente al iniciar sesión | `Services/PasswordService.cs`, controladores de login/registro, `Database/spa_db_nuevo.sql` | `PasswordServiceTests` · SEG-04 |
| C3 | Un invitado podía enviar `tipoCliente=VIP` y obtener 15 % | El tipo de cliente ya no se lee del formulario: invitado = Regular; con sesión se lee de la BD | `Controllers/CitaController.cs` | CI-08 |
| C4 | Cantidad de personas sin validar (0, negativos, 500) | Selector 1–4, validado también en el servidor | `CitaController.cs`, `cita.cshtml`, `CatalogoServicios.cs` | `Unidades_menores_a_uno_no_se_aceptan` · CI-05 |
| C5 | Sin pruebas automatizadas | Proyecto xUnit con pruebas unitarias e integración | `Spa.Tests/` | `dotnet test Spa.Tests` |
| — | `TestController` público insertaba clientes con un GET | Eliminado | — | `El_controlador_de_prueba_fue_eliminado` |

## 🟠 Altos

| ID | Hallazgo | Corrección | Verificación |
|---|---|---|---|
| A2 | Precios duplicados en BD, JavaScript, página de servicios y código | Única fuente: tabla `Servicios`. La página de servicios y el formulario de citas leen los precios de la BD | CI-03 · SV-01 |
| A3 | Si la duración no coincidía se cobraba otra | Coincidencia exacta obligatoria; si no existe, error | CI-04 |
| A4 | Horario: se podía reservar 21:00, servicios terminando después del cierre, cliente con 2 citas a la vez | `HorarioAtencion.Validar` (inicio ≥ 10:00, fin ≤ 21:00, sin domingos, intervalos de 15 min, máx. 90 días). Control de cruces por servicio y por cliente | `HorarioAtencionTests` · CI-06, CI-07, CI-09 |
| A5 | "Para dos" se cobraba doble | Se cobra una vez y registra 2 personas | `SinDescuento_cobra_precio_por_unidades` · CI-05 |
| A6 | Página de error inexistente | `Home/Error` + páginas amigables para 404/500 | `El_controlador_de_prueba_fue_eliminado` (404) |
| A7 | Al fallar la validación se perdían datos y promociones | El formulario se reconstruye con los datos ingresados, el catálogo y las promociones | CI-10 |
| A8 | `MySqlConnector 2.4.0` con vulnerabilidad (NU1902) | Riesgo evaluado y **aceptado**: solo aplica con `SslMode=VerifyCA/VerifyFull` sin `SslCa`, configuración que este proyecto no usa. El README indica cómo actualizar a la versión corregida | Revisión de la cadena de conexión |
| A9 | Sin protección contra fuerza bruta; login admin sin antiforgery | 5 intentos fallidos → bloqueo de 5 min por usuario + IP. Antiforgery en todos los POST | `LimitadorIntentosTests` · SEG-05 |

## 🟡 Medios

| Hallazgo | Corrección |
|---|---|
| Panel cargaba todas las citas y clientes | Paginación (20 por página) y búsqueda de clientes |
| Eliminar cliente borraba su historial de citas | Solo se puede eliminar un cliente sin citas (protege el reporte de ingresos) |
| Zona horaria del servidor | `HoraPeru` (America/Lima) en citas, promociones y reporte |
| `ServerVersion.AutoDetect` abría una conexión a MySQL en cada request | Versión fija (`MySqlVersion` en appsettings, por defecto 8.0.36) |
| Decimales: con Windows en español "160.50" se leía como 16050 | Cultura fija es-PE con punto decimal |
| Imagen de promoción escrita a mano ("Debe existir en wwwroot") | Subida de archivo (JPG/PNG/WEBP, máx. 2 MB, se verifica que sea imagen real) |
| Formulario de promoción aceptaba nombre vacío y precio S/ 0 | Validaciones: nombre 3–100, descripción 10–500, precio S/ 1–10 000 |
| Rutas y vistas muertas (`Home/Promociones`, `admin.cshtml`, `Privacy`) | Eliminadas o redirigidas |
| CSV: un nombre podía romper columnas o ejecutar fórmulas en Excel | Escape de `;` y comillas, y prefijo `'` para `= + - @` |

## 🔵 Bajos / usabilidad / accesibilidad

| Hallazgo | Corrección |
|---|---|
| Horarios contradictorios (footer 7:00, formulario 10:00, domingos) | Un solo origen (`HorarioAtencion`): lunes a domingo de 10:00 a. m. a 9:00 p. m. |
| "21:00 pm" | Formato corregido |
| No se mostraba el precio antes de reservar | Resumen en vivo: precio × personas, descuento VIP y total. Mensaje final con el total |
| No había campo de personas | Selector 1–4 ("Para dos" fija 2) |
| Promociones sin fecha de vigencia visible | "Válido hasta dd/mm/aaaa" |
| Invitado podía reservar con el DNI de otra persona; sin teléfono de contacto | DNI de cuenta registrada exige iniciar sesión; DNI de invitado previo exige mismo nombre; celular obligatorio |
| Formulario de contacto del footer no hacía nada | Guarda en `MensajesContacto` y se lista en el panel |
| Nombres inconsistentes ("Camara"/"Cámara", mayúsculas) | Unificados en BD y en la web |
| Descripción de faciales hablaba de envolturas corporales | Texto corregido |
| Título duplicado en el reporte | Eliminado |
| Logo recortado en login | `object-fit: contain` |
| Botón "Administrador" en la bienvenida pública | Eliminado (el admin entra por `/Administrador/Login`) |
| "Iniciar sesión" con poco contraste | Mismo estilo y contraste que el menú |
| Placeholders como etiquetas en el footer | Etiquetas `<label>` reales |
| Sin "¿Olvidaste tu contraseña?" ni "Mostrar contraseña" | Página de recuperación (contacto con el spa) y casilla "Mostrar contraseña" |
| Imágenes de servicios inexistentes en el formulario de citas | Se usan las imágenes reales de `wwwroot/images` |
| Si el CDN del calendario falla, no se podía elegir fecha | Respaldo con el selector de fecha nativo |
| JavaScript del formulario fallaba al cargar (`campoPersonas` no existía) | Lógica reescrita y movida a la vista |

## Decisiones y límites conocidos (documentados, no defectos)

- **Recuperación de contraseña**: se hace por contacto con el spa; no hay envío de correos (requiere un servidor SMTP).
- **Feriados**: se atiende todos los días; si algún feriado se cierra, se configura en `HorarioAtencion.AtiendeEseDia`. El plazo de reclamos cuenta solo sábados y domingos como no hábiles (los feriados no están cargados).
- **Capacidad**: un servicio (sala/terapeuta) atiende una cita a la vez; si el spa tiene más cabinas por servicio, se debe ajustar la regla de cruces.
- **EF Core 9 sobre .NET 10**: se mantiene porque Pomelo (proveedor MySQL) aún publica sobre EF 9.
- **Migraciones**: el esquema se gestiona con `Database/spa_db_nuevo.sql`.


---

## Versión 3 · Cambios solicitados por el equipo

| Solicitud | Implementación | Verificación |
|---|---|---|
| Atender de lunes a domingo | `HorarioAtencion`: todos los días 10:00–21:00; calendario sin días bloqueados; footer actualizado | `Domingo_es_valido` · CI-07 |
| Cuadros de texto de distinto tamaño | Todos los campos (texto, contraseña, correo, celular, select, textarea) con la misma altura (44 px) y estilo | Revisión visual en los 3 logins y formularios |
| Agendar solo con cuenta | Filtro `[SoloCliente]`: un invitado es enviado al login y vuelve a la cita al entrar o registrarse. Se eliminó la reserva como invitado | `Agendar_sin_cuenta_lleva_al_login_de_clientes` · CI-13 |
| Libro de Reclamaciones | Hoja de reclamación virtual pública (`/LibroReclamaciones`) con los datos del consumidor, del bien, detalle y pedido; número correlativo, constancia imprimible y plazo de 15 días hábiles. Bandeja en el panel con estados, plazo y alertas de vencimiento | `ReclamosTests` · `El_libro_de_reclamaciones_es_publico` · LR-01..08 |
| Pantalla de carga y transiciones | Intro con logo (una vez por sesión), entrada/salida suave de páginas, aparición al hacer scroll, efectos al pasar el mouse y botón "enviando" en formularios. Respeta "reducir movimiento" | `Todas_las_paginas_tienen_pantalla_de_carga` · AN-01..04 |
| Asistente virtual | Chat flotante en todas las páginas públicas: responde preguntas (precios, horario, ubicación, reclamos, cuenta), lleva a las páginas y arma la cita paso a paso con horarios libres reales; abre el formulario ya completado | Prueba en navegador (Playwright) · AS-01..06 |
| (Mejora) Horarios libres | El formulario de citas y el asistente solo ofrecen horas disponibles (`/Cita/Disponibilidad`) | CI-14 |
