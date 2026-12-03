using EtiquetaPro.Infraestructura;

namespace EtiquetaPro.Servicios
{
    /// <summary>Lo que se muestra en lblNotificaciones de FormPrincipal.</summary>
    public class ResumenNotificacion
    {
        public string Texto { get; set; }
        public int Cantidad { get; set; }
        /// <summary>False si el perfil no tiene ningún aviso (se oculta la etiqueta).</summary>
        public bool Visible { get; set; }
    }

    /// <summary>Cuenta los pendientes de cada perfil para la barra de estado.</summary>
    public class NotificacionService
    {
        private readonly DatabaseHelper _db = new DatabaseHelper();

        public ResumenNotificacion Obtener(PerfilCodigo perfil)
        {
            switch (perfil)
            {
                case PerfilCodigo.SUPERVISOR:
                    // Mismas devoluciones que lista FormPanelSupervisor (sin resolver)
                    return Armar("Devueltas por corregir", _db.ExecuteScalarInt(
                        "SELECT COUNT(1) FROM public.devolucion WHERE resuelta_en IS NULL"));

                case PerfilCodigo.ALMACEN:
                    // Mismos turnos que lista FormTurnosAlmacen
                    return Armar("Turnos por revisar", _db.ExecuteScalarInt(@"
                        SELECT COUNT(1) FROM public.v_jornada_resumen
                         WHERE estado = 'CERRADA' AND pendientes_revision > 0"));

                case PerfilCodigo.CALIDAD:
                    // Mismos rechazos que FormTratamientos con "Mostrar etiquetas sin tratamiento"
                    return Armar("Rechazos sin tratamiento", _db.ExecuteScalarInt(@"
                        SELECT COUNT(1)
                          FROM public.etiqueta_rechazo_captura r
                          JOIN public.etiqueta e ON e.id_etiqueta = r.id_etiqueta
                         WHERE r.tratamiento IS NULL
                           AND e.estado_ciclo NOT IN ('BORRADOR', 'ANULADA')"));

                default:
                    return new ResumenNotificacion { Texto = string.Empty, Cantidad = 0, Visible = false };
            }
        }

        private static ResumenNotificacion Armar(string titulo, int cantidad)
        {
            if (cantidad < 0) cantidad = 0;
            return new ResumenNotificacion
            {
                Texto = titulo + ": " + cantidad,
                Cantidad = cantidad,
                Visible = true
            };
        }
    }
}
