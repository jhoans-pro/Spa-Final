using Spa.Interfaces;
using Spa.Models;
using Spa.Data;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;
using System;
using System.Threading.Tasks;

namespace Spa.Services
{
    // SRP: Su única función es coordinar el flujo del agendamiento.
    public class CitaService : ICitaService
    {
        private readonly SpaDbContext _context;
        private readonly INotificador _notificador;

        public CitaService(SpaDbContext context, INotificador notificador)
        {
            _context = context;
            _notificador = notificador;
        }

        public async Task<Cita> AgendarCitaAsync(
            Cliente cliente,
            Servicio servicio,
            DateTime fecha,
            int cantidadPersonas,
            int unidadesCobro,
            ICalculadorDescuento estrategiaDescuento)
        {
            // OCP: El cálculo del total se delega a la estrategia
            decimal totalCalculado = estrategiaDescuento.CalcularTotal(servicio, unidadesCobro);

            // El cliente ya viene resuelto por el controlador (de la sesión, de la BD o nuevo).
            var clienteExistente = cliente;
            if (clienteExistente.Id == 0)
            {
                _context.Clientes.Add(clienteExistente);
            }

            var nuevaCita = new Cita
            {
                Cliente = clienteExistente,   // si el cliente es nuevo, EF asigna el Id al guardar
                ServicioId = servicio.Id,
                FechaHora = fecha,
                CantidadPersonas = cantidadPersonas,
                TotalFinal = totalCalculado,
                Confirmada = true
            };

            _context.Citas.Add(nuevaCita);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (EsErrorDeHorarioDuplicado(ex))
            {
                _context.ChangeTracker.Clear();
                throw new CitaDuplicadaException(
                    "Este horario ya fue reservado por otro cliente. Por favor elige otro horario.");
            }

            // Se desacopla del contexto antes de completar los datos para la notificación
            // (el servicio puede ser una copia con precio de promoción, no debe guardarse).
            _context.Entry(nuevaCita).State = EntityState.Detached;
            nuevaCita.Servicio = servicio;

            // SRP: El servicio no arma textos ni canales de envío, delega la notificación
            _notificador.EnviarConfirmacion(nuevaCita);

            return nuevaCita;
        }

        // Código 1062 de MySQL = "Duplicate entry" (choca con el índice único)
        private static bool EsErrorDeHorarioDuplicado(DbUpdateException ex)
            => ex.InnerException is MySqlException mysqlEx
               && mysqlEx.Number == 1062
               && mysqlEx.Message.Contains("Servicio", StringComparison.OrdinalIgnoreCase);
    }

    public class CitaDuplicadaException : Exception
    {
        public CitaDuplicadaException(string message) : base(message) { }
    }
}