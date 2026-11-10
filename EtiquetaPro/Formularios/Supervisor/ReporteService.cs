using System;
using System.Data;
using Npgsql;
using EtiquetaPro.Infraestructura;

namespace EtiquetaPro.Servicios
{
    public class ReporteService
    {
        private readonly DatabaseHelper _db;

        public ReporteService()
        {
            _db = new DatabaseHelper();
        }

        /// <summary>
        /// Obtiene el resumen de producción por jornada para una fecha específica.
        /// </summary>
        public DataTable ObtenerResumenJornadas(DateTime fecha)
        {
            string query = @"
                SELECT 
                    j.id_jornada,
                    tc.nombre AS turno,
                    j.fecha_operativa,
                    v.total_etiquetas,
                    v.entregadas,
                    COALESCE(SUM(e.cantidad_kg), 0) AS total_kg
                FROM public.v_jornada_resumen v
                JOIN public.jornada j ON j.id_jornada = v.id_jornada
                JOIN public.turno_catalogo tc ON tc.id_turno = j.id_turno
                LEFT JOIN public.etiqueta e ON e.id_jornada = j.id_jornada AND e.estado_ciclo = 'ENTREGADA'
                WHERE j.fecha_operativa = @fecha
                GROUP BY j.id_jornada, tc.nombre, j.fecha_operativa, v.total_etiquetas, v.entregadas
                ORDER BY tc.nombre";

            return _db.ExecuteSelectQuery(query, new[]
            {
                new NpgsqlParameter("@fecha", NpgsqlTypes.NpgsqlDbType.Date) { Value = fecha.Date }
            });
        }

        /// <summary>
        /// Obtiene el detalle de las etiquetas producidas en una jornada específica.
        /// </summary>
        public DataTable ObtenerDetalleJornada(long idJornada)
        {
            string query = @"
                SELECT 
                    folio,
                    lote_codigo,
                    op_codigo,
                    numero_cajon,
                    cantidad_kg,
                    humedad,
                    calidad_grupo,
                    jefe_turno_nombre,
                    coordinador_nombre,
                    estado_ciclo
                FROM public.v_etiqueta_detalle
                WHERE id_jornada = @id_jornada
                ORDER BY numero_cajon";

            return _db.ExecuteSelectQuery(query, new[]
            {
                new NpgsqlParameter("@id_jornada", NpgsqlTypes.NpgsqlDbType.Bigint) { Value = idJornada }
            });
        }
    }
}