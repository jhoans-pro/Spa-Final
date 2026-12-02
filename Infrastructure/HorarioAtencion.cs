namespace Spa.Infrastructure
{
    /// <summary>
    /// ÚNICA fuente del horario de atención. La usan la validación de citas,
    /// el formulario (JavaScript) y el footer, para que nunca vuelvan a contradecirse.
    /// Regla: lunes a domingo de 10:00 a 21:00 (la cita debe TERMINAR a más tardar a las 21:00).
    /// Los domingos se atiende porque es el día de mayor demanda.
    /// </summary>
    public static class HorarioAtencion
    {
        public static readonly TimeSpan Apertura = new(10, 0, 0);
        public static readonly TimeSpan Cierre = new(21, 0, 0);

        /// <summary>Intervalo de los turnos que se ofrecen en el formulario.</summary>
        public const int IntervaloMinutos = 15;

        /// <summary>Máximo de días hacia adelante para reservar.</summary>
        public const int MaxDiasAnticipacion = 90;

        public const string TextoDias = "Lunes a domingo";
        public const string TextoHoras = "10:00 a. m. a 9:00 p. m.";
        public const string TextoCompleto = TextoDias + ", " + TextoHoras;

        /// <summary>Atendemos todos los días (se deja el método para un futuro día de descanso o feriado).</summary>
        public static bool AtiendeEseDia(DateTime fecha) => true;

        /// <summary>
        /// Valida inicio y duración de una cita. Devuelve null si es válida o el mensaje de error.
        /// </summary>
        public static string? Validar(DateTime inicio, int duracionMinutos, DateTime ahora)
        {
            if (inicio <= ahora)
                return "La fecha y hora de la cita no pueden estar en el pasado.";

            if (inicio.Date > ahora.Date.AddDays(MaxDiasAnticipacion))
                return $"Solo se puede reservar con un máximo de {MaxDiasAnticipacion} días de anticipación.";

            if (!AtiendeEseDia(inicio))
                return "Ese día no atendemos. Elige otra fecha.";

            if (inicio.Minute % IntervaloMinutos != 0 || inicio.Second != 0)
                return $"La hora debe ser en intervalos de {IntervaloMinutos} minutos.";

            var horaInicio = inicio.TimeOfDay;
            var horaFin = horaInicio.Add(TimeSpan.FromMinutes(duracionMinutos));

            if (horaInicio < Apertura)
                return "Atendemos desde las 10:00 a. m.";

            if (horaFin > Cierre)
            {
                var ultimaHora = Cierre.Subtract(TimeSpan.FromMinutes(duracionMinutos));
                return $"Este servicio dura {duracionMinutos} min y cerramos a las 9:00 p. m. " +
                       $"La última hora disponible es {ultimaHora:hh\\:mm}.";
            }

            return null;
        }
    }
}
