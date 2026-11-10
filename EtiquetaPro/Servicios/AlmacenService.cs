using System;
using System.Collections.Generic;
using System.Data;
using Npgsql;
using EtiquetaPro.Infraestructura;

namespace EtiquetaPro.Servicios
{
    public class AlmacenService
    {
        private readonly DatabaseHelper _db;

        public AlmacenService()
        {
            _db = new DatabaseHelper();
        }

        // =====================================================================
        // MÉTODOS PARA EL HISTORIAL DE ENTREGAS (M09)
        // =====================================================================

        /// <summary>
        /// Obtiene el historial de entregas, opcionalmente filtrado por fecha operativa.
        /// </summary>
        public DataTable ObtenerHistorialEntregas(DateTime? fechaFiltro = null)
        {
            string query = @"
                SELECT DISTINCT
                    en.id_entrega,
                    en.folio AS entrega_folio,
                    j.fecha_operativa,
                    tc.nombre AS turno_nombre,
                    ua.usuario AS usuario_almacen,
                    en.confirmada_en,
                    en.total_etiquetas
                FROM public.entrega en
                JOIN public.jornada j ON j.id_jornada = en.id_jornada
                JOIN public.turno_catalogo tc ON tc.id_turno = j.id_turno
                JOIN public.usuario_ref ua ON ua.id_usuario = en.id_usuario_almacen
                WHERE 1=1 ";

            if (fechaFiltro.HasValue)
            {
                query += " AND j.fecha_operativa = @fecha ";
            }

            query += " ORDER BY en.confirmada_en DESC";

            var parametros = new List<NpgsqlParameter>();
            if (fechaFiltro.HasValue)
            {
                parametros.Add(new NpgsqlParameter("@fecha", NpgsqlTypes.NpgsqlDbType.Date) { Value = fechaFiltro.Value.Date });
            }

            return _db.ExecuteSelectQuery(query, parametros.ToArray());
        }

        /// <summary>
        /// Obtiene los datos completos de una entrega (encabezado + detalles de etiquetas) 
        /// para poder dibujar la Hoja Carta con GDI+.
        /// </summary>
        public DataTable ObtenerDatosEntrega(long idEntrega)
        {
            string query = @"
                SELECT 
                    en.folio                        AS entrega_folio,
                    en.confirmada_en,
                    j.fecha_operativa,
                    tc.nombre                       AS turno_nombre,
                    ua.usuario                      AS usuario_almacen_nombre,
                    e.folio                         AS etiqueta_folio,
                    l.lote_codigo,
                    o.op_codigo,
                    e.numero_cajon,
                    e.cantidad_kg,
                    e.humedad,
                    e.calidad_grupo,
                    ev.calidad_codigos,
                    e.jefe_turno_nombre,
                    e.coordinador_nombre
                FROM public.entrega en
                JOIN public.jornada j          ON j.id_jornada = en.id_jornada
                JOIN public.turno_catalogo tc  ON tc.id_turno = j.id_turno
                JOIN public.usuario_ref ua     ON ua.id_usuario = en.id_usuario_almacen
                JOIN public.entrega_detalle ed ON ed.id_entrega = en.id_entrega
                JOIN public.etiqueta e         ON e.id_etiqueta = ed.id_etiqueta
                JOIN public.etiqueta_version ev ON ev.id_version = ed.id_version
                LEFT JOIN public.lote l        ON l.id_lote = e.id_lote
                LEFT JOIN public.op o          ON o.id_op = l.id_op
                WHERE en.id_entrega = @id_entrega
                ORDER BY e.numero_cajon";

            return _db.ExecuteSelectQuery(query, new[]
            {
                new NpgsqlParameter("@id_entrega", NpgsqlTypes.NpgsqlDbType.Bigint) { Value = idEntrega }
            });
        }

        /// <summary>
        /// Registra en la base de datos que se mandó a imprimir una hoja de entrega.
        /// </summary>
        public void RegistrarImpresionEntrega(long idEntrega, string impresora, string resultado, string error, int idUsuario)
        {
            string query = "SELECT public.fn_registrar_impresion_entrega(@id, @imp, @res, @err, @usr)";
            _db.ExecuteNonQuery(query, new[]
            {
                new NpgsqlParameter("@id", NpgsqlTypes.NpgsqlDbType.Bigint) { Value = idEntrega },
                new NpgsqlParameter("@imp", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = impresora },
                new NpgsqlParameter("@res", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = resultado },
                new NpgsqlParameter("@err", NpgsqlTypes.NpgsqlDbType.Text) { Value = string.IsNullOrEmpty(error) ? (object)DBNull.Value : error },
                new NpgsqlParameter("@usr", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idUsuario }
            });
        }
    }
}