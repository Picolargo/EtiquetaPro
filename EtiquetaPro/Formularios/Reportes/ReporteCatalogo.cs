using System;
using System.Collections.Generic;
using System.Windows.Forms;
using EtiquetaPro.Infraestructura;

namespace EtiquetaPro.Formularios.Reportes
{
    /// <summary>Todo reporte hospedado en FormReportes implementa esto.</summary>
    public interface IReporteControl
    {
        /// <summary>Se llama una vez que el control ya está dentro del formulario.</summary>
        void Cargar();
    }

    public class ReporteDefinicion
    {
        public string Id { get; set; }
        public string Nombre { get; set; }
        /// <summary>Permiso requerido para ver el reporte (ver PermisoCodigos).</summary>
        public string Permiso { get; set; }
        public Func<UserControl> Crear { get; set; }
    }

    /// <summary>
    /// Catálogo de reportes. Para agregar uno nuevo: crear un UserControl que implemente
    /// IReporteControl y registrarlo aquí con el permiso que lo autoriza.
    /// </summary>
    public static class ReporteCatalogo
    {
        public static List<ReporteDefinicion> Todos()
        {
            return new List<ReporteDefinicion>
            {
                new ReporteDefinicion
                {
                    Id = "PRODUCCION",
                    Nombre = "Producción por turno",
                    Permiso = PermisoCodigos.REPORTE_VER,          // todos los niveles
                    Crear = () => new RptProduccionControl()
                },
                new ReporteDefinicion
                {
                    Id = "SEGUIMIENTO_TRATAMIENTO",
                    Nombre = "Seguimiento de tratamiento de rechazos",
                    Permiso = PermisoCodigos.REPORTE_SEGUIMIENTO_TRATAMIENTO,
                    Crear = () => new RptSeguimientoTratamientoControl()
                },
                new ReporteDefinicion
                {
                    Id = "RECHAZADOS",
                    Nombre = "Producto rechazado",
                    Permiso = PermisoCodigos.REPORTE_VER,          // todos los niveles
                    Crear = () => new RptRechazadosControl()
                },
                new ReporteDefinicion
                {
                    Id = "HUMEDAD",
                    Nombre = "Humedad por cajón, OP y turno",
                    Permiso = PermisoCodigos.REPORTE_HUMEDAD,      // Administrador y Calidad
                    Crear = () => new RptHumedadControl()
                }
            };
        }

        public static List<ReporteDefinicion> Disponibles(Sesion sesion)
        {
            var lista = new List<ReporteDefinicion>();
            foreach (var r in Todos())
                if (Permisos.TienePermiso(sesion, r.Permiso)) lista.Add(r);
            return lista;
        }
    }
}
