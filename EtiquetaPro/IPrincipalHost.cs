using System;

namespace EtiquetaPro.Infraestructura
{
    /// <summary>
    /// Interfaz temporal entre los formularios y la ventana principal.
    /// Implementación real en M03 (PrincipalHost o FormPrincipal directo).
    /// </summary>
    public interface IPrincipalHost
    {
        PerfilCodigo PerfilCodigo { get; }
        int IdUsuario { get; }

        /// <summary>Información de la jornada abierta actual, o null si no hay.</summary>
        JornadaAbiertaInfo JornadaAbiertaInfo { get; }

        /// <summary>Muestra un mensaje en la barra de estado.</summary>
        void NotificarEstado(string mensaje);

        /// <summary>Incrementa/establece la insignia de notificaciones sin leer.</summary>
        void ActualizarInsigniaNotificaciones(int pendientes);

        /// <summary>Pide a la ventana principal refrescar la jornada (p.ej. tras abrir una).</summary>
        void RefrescarJornada();
    }

    public class JornadaAbiertaInfo
    {
        public long IdJornada { get; set; }
        public short IdTurno { get; set; }
        public string TurnoNombre { get; set; }
        public DateTime FechaOperativa { get; set; }
        public DateTime InicioReal { get; set; }
        public DateTime FinReal { get; set; }
    }
}