# Spa "Manos de Paz" · Sistema de reservas

ASP.NET Core MVC (.NET 10) + Entity Framework Core + MySQL 8.

---

## ✅ Requisitos previos
- [.NET SDK 10](https://dotnet.microsoft.com/download)
- [MySQL Server 8](https://dev.mysql.com/downloads/mysql/) y MySQL Workbench
- Visual Studio Code o Visual Studio 2022

---

## 🗄️ 1. Crear la base de datos
1. Abre MySQL Workbench → **File → Open SQL Script…** → `Database/spa_db_nuevo.sql`
2. Ejecútalo completo con el rayo ⚡ (*Execute all*).
3. Se crea `spa_db` con datos de prueba.

> ⚠️ El script **borra y vuelve a crear** `spa_db`.
> Si ya tienes la BD de la versión anterior y no quieres perder datos, ejecuta solo `Database/actualizacion_reclamos.sql`.

## ⚙️ 2. Configurar la conexión
En `appsettings.json`, coloca tu contraseña de MySQL:
```json
"ConnectionStrings": {
  "SpaConnection": "Server=localhost;Database=spa_db;User=root;Password=TU_PASSWORD;MaximumPoolSize=150;"
}
```
> No subas tu contraseña real al repositorio.

## ▶️ 3. Ejecutar
```bash
dotnet restore
dotnet run
```
Abrir **http://localhost:5041**

## 🏢 Datos de la empresa (Libro de Reclamaciones)
Agrega en `appsettings.json` la razón social y el **RUC** reales, que la norma exige en la hoja de reclamación:
```json
"Empresa": {
  "RazonSocial": "Manos de Paz S.A.C.",
  "Ruc": "20XXXXXXXXX",
  "Direccion": "Av. Angamos Oeste 840 - Miraflores, Lima"
}
```

## 🔑 Accesos de prueba
| Rol | URL | Usuario | Contraseña |
|---|---|---|---|
| Administrador | `/Administrador/Login` | `admin` | `Admin2026!` |
| Cliente VIP | `/Cliente/Login` | `maria@mail.com` | `Spa12345` |

Las contraseñas se guardan cifradas (hash PBKDF2). Para cambiar la del administrador, inicia sesión y actualízala desde la BD generando un hash nuevo, o registra el valor en texto plano: el sistema lo convertirá a hash en el primer inicio de sesión.

## 🧪 4. Pruebas automatizadas
```bash
dotnet test Spa.Tests
```
Incluye pruebas unitarias (precios, descuentos, vigencia de promociones, horario, validaciones, contraseñas) y de integración (control de acceso al panel). No necesitan MySQL.

## 📄 Documentación de calidad
- `docs/INFORME_CORRECCIONES.md` – hallazgos de QA, corrección aplicada y cómo se verifica.
- `docs/PLAN_DESARROLLO_QA.md` – roles del equipo y casos de prueba manuales.

## 📌 Reglas de negocio principales
- Horario: **lunes a domingo de 10:00 a. m. a 9:00 p. m.** (la cita debe terminar a las 9:00 p. m.). Se define en `Infrastructure/HorarioAtencion.cs`.
- **Para agendar hay que tener cuenta** (registro gratuito = VIP con 15 %).
- **Libro de Reclamaciones** en `/LibroReclamaciones` (público) y bandeja en el panel (`/Administrador/Reclamos`). Plazo de respuesta: 15 días hábiles.
- **Asistente virtual** en todas las páginas públicas: responde dudas y arma la cita con horarios libres.
- Precios: solo en la tabla `Servicios`. La web y la reserva los leen de ahí.
- Cliente registrado = VIP (15 % de descuento).
- "Para dos": precio por pareja, registra 2 personas. Otros servicios: S/ precio × personas (1 a 4).
- Promociones: se desactivan solas al terminar su fecha de fin (revisión al iniciar y cada hora).

## ❓ Problemas comunes
| Problema | Solución |
|----------|----------|
| Error de conexión a BD | Revisa la contraseña en `appsettings.json` y que MySQL esté encendido |
| `Unknown column 'Telefono'` o tabla `MensajesContacto` no existe | Vuelve a ejecutar `Database/spa_db_nuevo.sql` |
| Puerto ocupado | Cambia el puerto en `Properties/launchSettings.json` |
| `dotnet` no reconocido | Instala el .NET SDK y reinicia la terminal |
| Advertencia `NU1902 MySqlConnector 2.4.0` | Es una advertencia, no un error. Afecta solo conexiones con `SslMode=VerifyCA/VerifyFull` sin `SslCa` (este proyecto no las usa). Para quitarla: revisa la versión corregida en el enlace de la advertencia y ejecuta `dotnet add package MySqlConnector --version <versión corregida>` |
