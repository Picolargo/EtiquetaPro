using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Npgsql;
using NpgsqlTypes;

namespace EtiquetaPro.Servicios
{
    /// <summary>
    /// Consultas de los reportes de humedad y de producto rechazado.
    /// Excluye etiquetas BORRADOR, ANULADA y REEMPLAZADA (la de reemplazo ya cuenta el cajón).
    /// </summary>
    public class AnalisisService
    {
        private readonly DatabaseHelper _db;

        public AnalisisService()
        {
            _db = new DatabaseHelper();
        }

        public DataTable ObtenerTurnosConTodos()
        {
            DataTable dt = _db.ExecuteSelectQuery(
                "SELECT id_turno, nombre FROM public.turno_catalogo ORDER BY id_turno");
            DataRow todos = dt.NewRow();
            todos["id_turno"] = 0;
            todos["nombre"] = "(Todos)";
            dt.Rows.InsertAt(todos, 0);
            return dt;
        }

        private static void Filtros(StringBuilder sql, List<NpgsqlParameter> p,
            DateTime desde, DateTime hasta, int? idTurno, string texto, bool incluyeRechazo)
        {
            sql.Append(@" WHERE v.fecha_operativa >= @desde
                            AND v.fecha_operativa <= @hasta
                            AND v.estado_ciclo NOT IN ('BORRADOR', 'ANULADA', 'REEMPLAZADA')");
            p.Add(new NpgsqlParameter("@desde", NpgsqlDbType.Date) { Value = desde.Date });
            p.Add(new NpgsqlParameter("@hasta", NpgsqlDbType.Date) { Value = hasta.Date });

            if (idTurno.HasValue && idTurno.Value > 0)
            {
                sql.Append(" AND v.id_turno = @id_turno");
                p.Add(new NpgsqlParameter("@id_turno", NpgsqlDbType.Smallint)
                { Value = (short)idTurno.Value });
            }

            if (!string.IsNullOrWhiteSpace(texto))
            {
                sql.Append(@" AND (v.folio ILIKE @texto
                               OR v.lote_codigo ILIKE @texto
                               OR v.op_codigo ILIKE @texto
                               OR v.numero_cajon::text ILIKE @texto");
                if (incluyeRechazo)
                    sql.Append(@" OR r.razon_rechazo ILIKE @texto
                               OR r.ubicacion ILIKE @texto
                               OR r.tratamiento ILIKE @texto");
                sql.Append(")");

                string limpio = texto.Trim()
                    .Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");
                p.Add(new NpgsqlParameter("@texto", NpgsqlDbType.Varchar) { Value = "%" + limpio + "%" });
            }
        }

        /// <summary>Humedad de cada cajón, con OP y turno.</summary>
        public DataTable HumedadDetalle(DateTime desde, DateTime hasta, int? idTurno, string texto)
        {
            var sql = new StringBuilder(@"
                SELECT v.fecha_operativa, v.turno_nombre, v.op_codigo, v.lote_codigo,
                       v.numero_cajon, v.humedad, v.cantidad_kg, v.calidad_grupo,
                       v.estado_ciclo, v.folio
                FROM public.v_etiqueta_detalle AS v");
            var p = new List<NpgsqlParameter>();
            Filtros(sql, p, desde, hasta, idTurno, texto, false);
            sql.Append(" ORDER BY v.fecha_operativa, v.id_turno, v.op_codigo, v.numero_cajon");
            return _db.ExecuteSelectQuery(sql.ToString(), p.ToArray());
        }

        /// <summary>Resumen de humedad por fecha, turno y OP.</summary>
        public DataTable HumedadResumen(DateTime desde, DateTime hasta, int? idTurno, string texto)
        {
            var sql = new StringBuilder(@"
                SELECT v.fecha_operativa, v.turno_nombre, v.op_codigo,
                       COUNT(*) AS cajones,
                       SUM(v.cantidad_kg) AS total_kg,
                       ROUND(AVG(v.humedad), 2) AS humedad_prom,
                       MIN(v.humedad) AS humedad_min,
                       MAX(v.humedad) AS humedad_max
                FROM public.v_etiqueta_detalle AS v");
            var p = new List<NpgsqlParameter>();
            Filtros(sql, p, desde, hasta, idTurno, texto, false);
            sql.Append(@" GROUP BY v.fecha_operativa, v.id_turno, v.turno_nombre, v.op_codigo
                          ORDER BY v.fecha_operativa, v.id_turno, v.op_codigo");
            return _db.ExecuteSelectQuery(sql.ToString(), p.ToArray());
        }

        /// <summary>Producto rechazado (calidad ROJO) con razón, ubicación y tratamiento.</summary>
        public DataTable Rechazados(DateTime desde, DateTime hasta, int? idTurno, string texto)
        {
            var sql = new StringBuilder(@"
                SELECT v.fecha_operativa, v.turno_nombre, v.op_codigo, v.lote_codigo,
                       v.numero_cajon, v.cantidad_kg, v.humedad, v.estado_ciclo, v.folio,
                       r.razon_rechazo, r.ubicacion, r.tratamiento
                FROM public.v_etiqueta_detalle AS v
                LEFT JOIN public.etiqueta_rechazo_captura AS r
                    ON r.id_etiqueta = v.id_etiqueta");
            var p = new List<NpgsqlParameter>();
            Filtros(sql, p, desde, hasta, idTurno, texto, true);
            sql.Append(" AND v.calidad_grupo = 'ROJO'");
            sql.Append(" ORDER BY v.fecha_operativa, v.id_turno, v.op_codigo, v.numero_cajon");
            return _db.ExecuteSelectQuery(sql.ToString(), p.ToArray());
        }
    }
}
