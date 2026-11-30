using System;
using System.Data;
using System.Text;
using Npgsql;
using NpgsqlTypes;

namespace EtiquetaPro.Servicios
{
    public enum FiltroTratamiento
    {
        Todos = 0,
        ConTratamiento = 1,
        SinTratamiento = 2
    }

    /// <summary>
    /// Consulta de etiquetas con su rechazo (razón, ubicación) y tratamiento,
    /// y captura del tratamiento por el usuario de Calidad.
    /// </summary>
    public class TratamientoService
    {
        private readonly DatabaseHelper _db;

        public TratamientoService()
        {
            _db = new DatabaseHelper();
        }

        public DataTable ObtenerTurnos()
        {
            return _db.ExecuteSelectQuery(
                "SELECT id_turno, nombre FROM public.turno_catalogo ORDER BY id_turno");
        }

        /// <summary>
        /// Busca etiquetas por rango de fecha operativa.
        /// soloRechazos: solo etiquetas que tienen registro de rechazo.
        /// "SinTratamiento": rechazos sin tratamiento (excluye anuladas).
        /// </summary>
        public DataTable Buscar(DateTime desde, DateTime hasta, int? idTurno,
            string texto, bool soloRechazos, FiltroTratamiento filtro)
        {
            var sql = new StringBuilder(@"
                SELECT
                    v.id_etiqueta,
                    v.folio,
                    v.fecha_operativa,
                    v.turno_nombre,
                    v.lote_codigo,
                    v.op_codigo,
                    v.numero_cajon,
                    v.cantidad_kg,
                    v.humedad,
                    v.calidad_grupo,
                    v.estado_ciclo,
                    v.jefe_turno_nombre,
                    v.coordinador_nombre,
                    v.comentarios,
                    r.razon_rechazo,
                    r.ubicacion,
                    r.tratamiento,
                    ut.usuario AS tratamiento_por,
                    r.tratamiento_en,
                    (r.id_etiqueta IS NOT NULL) AS es_rechazo
                FROM public.v_etiqueta_detalle AS v
                LEFT JOIN public.etiqueta_rechazo_captura AS r
                    ON r.id_etiqueta = v.id_etiqueta
                LEFT JOIN public.usuario_ref AS ut
                    ON ut.id_usuario = r.tratamiento_por
                WHERE v.fecha_operativa >= @desde
                  AND v.fecha_operativa <= @hasta
                  AND v.estado_ciclo <> 'BORRADOR'");

            var p = new System.Collections.Generic.List<NpgsqlParameter>
            {
                new NpgsqlParameter("@desde", NpgsqlDbType.Date) { Value = desde.Date },
                new NpgsqlParameter("@hasta", NpgsqlDbType.Date) { Value = hasta.Date }
            };

            if (idTurno.HasValue)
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
                               OR r.razon_rechazo ILIKE @texto
                               OR r.ubicacion ILIKE @texto
                               OR r.tratamiento ILIKE @texto)");
                string limpio = texto.Trim()
                    .Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");
                p.Add(new NpgsqlParameter("@texto", NpgsqlDbType.Varchar)
                { Value = "%" + limpio + "%" });
            }

            if (soloRechazos || filtro != FiltroTratamiento.Todos)
                sql.Append(" AND r.id_etiqueta IS NOT NULL");

            if (filtro == FiltroTratamiento.ConTratamiento)
                sql.Append(" AND r.tratamiento IS NOT NULL");
            else if (filtro == FiltroTratamiento.SinTratamiento)
                sql.Append(" AND r.tratamiento IS NULL AND v.estado_ciclo <> 'ANULADA'");

            sql.Append(" ORDER BY v.fecha_operativa DESC, v.id_turno DESC, v.numero_cajon");

            return _db.ExecuteSelectQuery(sql.ToString(), p.ToArray());
        }

        /// <summary>Guarda (o corrige) el tratamiento de un rechazo. Audita en BD.</summary>
        public void GuardarTratamiento(long idEtiqueta, string tratamiento, int idUsuario)
        {
            try
            {
                _db.ExecuteNonQuery(
                    "SELECT public.fn_guardar_tratamiento_rechazo(@id, @trat, @usr)",
                    new[]
                    {
                        new NpgsqlParameter("@id", NpgsqlDbType.Bigint) { Value = idEtiqueta },
                        new NpgsqlParameter("@trat", NpgsqlDbType.Text) { Value = tratamiento },
                        new NpgsqlParameter("@usr", NpgsqlDbType.Integer) { Value = idUsuario }
                    });
            }
            catch (Exception ex)
            {
                Exception e = ex;
                while (e != null)
                {
                    var pg = e as PostgresException;
                    if (pg != null) throw new Exception(pg.MessageText);
                    e = e.InnerException;
                }
                throw;
            }
        }
    }
}
