using System;
using System.Data;
using Npgsql;
using EtiquetaPro.Infraestructura;

namespace EtiquetaPro.Servicios
{
    public class SupervisorService
    {
        private readonly DatabaseHelper _db;

        public SupervisorService()
        {
            _db = new DatabaseHelper();
        }

        /// <summary>
        /// Obtiene las etiquetas que han sido devueltas por Almacén y están pendientes de corrección.
        /// Utiliza la vista v_pendientes_correccion.
        /// </summary>
        public DataTable ObtenerPendientesCorreccion()
        {
            // Consulta directa para asegurar que traemos todas las devoluciones abiertas
            string query = @"
                SELECT 
                    e.id_etiqueta,
                    e.version_actual,
                    e.folio,
                    l.lote_codigo,
                    o.op_codigo,
                    e.numero_cajon,
                    md.nombre AS motivo_nombre,
                    dev.detalle AS devolucion_detalle,
                    ua.usuario AS devuelta_por_nombre,
                    dev.devuelta_en
                FROM public.devolucion dev
                INNER JOIN public.etiqueta e ON e.id_etiqueta = dev.id_etiqueta
                LEFT JOIN public.lote l ON l.id_lote = e.id_lote
                LEFT JOIN public.op o ON o.id_op = l.id_op
                INNER JOIN public.motivo_devolucion md ON md.id_motivo = dev.id_motivo
                LEFT JOIN public.usuario_ref ua ON ua.id_usuario = dev.id_usuario_almacen
                WHERE dev.resuelta_en IS NULL
                ORDER BY dev.devuelta_en DESC;";

            return _db.ExecuteSelectQuery(query);
        }

        /// <summary>
        /// Reenvía una etiqueta corregida y reimpresa de vuelta a revisión de Almacén.
        /// Valida que se haya reimpreso la versión actual.
        /// </summary>
        public void ReenviarARevision(long idEtiqueta, int idUsuario)
        {
            string query = "SELECT public.fn_reenviar_a_revision(@id_etiqueta, @id_usuario)";
            var parameters = new NpgsqlParameter[]
            {
                new NpgsqlParameter("id_etiqueta", idEtiqueta),
                new NpgsqlParameter("id_usuario", idUsuario)
            };

            try
            {
                _db.ExecuteScalarInt(query, parameters);
            }
            catch (PostgresException ex)
            {
                // Manejar errores específicos de la base de datos (ej. falta de reimpresión)
                throw new Exception($"Error al reenviar a revisión: {ex.Message}");
            }
        }
    }
}