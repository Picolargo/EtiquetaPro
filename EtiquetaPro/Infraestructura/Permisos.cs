using System.Collections.Generic;

namespace EtiquetaPro.Infraestructura
{
    /// <summary>
    /// Códigos de permiso. Fijos en código según la matriz por perfil (sección 7 del contexto).
    /// </summary>
    public static class PermisoCodigos
    {
        public const string ETIQUETA_CONSULTAR = "ETIQUETA_CONSULTAR";
        public const string ETIQUETA_CREAR = "ETIQUETA_CREAR";
        public const string ETIQUETA_EDITAR = "ETIQUETA_EDITAR";
        public const string ETIQUETA_ANULAR = "ETIQUETA_ANULAR";
        public const string ETIQUETA_IMPRIMIR = "ETIQUETA_IMPRIMIR";
        public const string ETIQUETA_REEMPLAZAR = "ETIQUETA_REEMPLAZAR";
        public const string ETIQUETA_REENVIAR = "ETIQUETA_REENVIAR";
        public const string ETIQUETA_DEVOLVER = "ETIQUETA_DEVOLVER";
        public const string JORNADA_ABRIR = "JORNADA_ABRIR";
        public const string JORNADA_EDITAR_HORARIO = "JORNADA_EDITAR_HORARIO";
        public const string JORNADA_REABRIR = "JORNADA_REABRIR";
        public const string REVISION_CONSULTAR = "REVISION_CONSULTAR";
        public const string ENTREGA_CONFIRMAR = "ENTREGA_CONFIRMAR";
        public const string ENTREGA_CONSULTAR = "ENTREGA_CONSULTAR";
        public const string ENTREGA_IMPRIMIR = "ENTREGA_IMPRIMIR";
        public const string DEVOLUCION_CONSULTAR = "DEVOLUCION_CONSULTAR";
        public const string NOTIFICACION_VER = "NOTIFICACION_VER";
        public const string REPORTE_VER = "REPORTE_VER";
        public const string REPORTE_EXPORTAR = "REPORTE_EXPORTAR";
        public const string AUDITORIA_VER = "AUDITORIA_VER";
        public const string CATALOGO_ADMIN = "CATALOGO_ADMIN";
        public const string TRATAMIENTO_GESTIONAR = "TRATAMIENTO_GESTIONAR";
        public const string REPORTE_SEGUIMIENTO_TRATAMIENTO = "REPORTE_SEGUIMIENTO_TRATAMIENTO";
        public const string REPORTE_HUMEDAD = "REPORTE_HUMEDAD";
        public const string USUARIOS_GESTIONAR = "USUARIOS_GESTIONAR";
    }

    /// <summary>
    /// Matriz de permisos en memoria (sección 7). No consulta la BD.
    /// </summary>
    public static class Permisos
    {
        private static readonly Dictionary<PerfilCodigo, HashSet<string>> Matriz
            = new Dictionary<PerfilCodigo, HashSet<string>>
            {
                // SUPERVISOR
                [PerfilCodigo.SUPERVISOR] = new HashSet<string>(System.StringComparer.Ordinal)
            {
                PermisoCodigos.ETIQUETA_CONSULTAR,
                PermisoCodigos.ETIQUETA_CREAR,
                PermisoCodigos.ETIQUETA_EDITAR,
                PermisoCodigos.ETIQUETA_ANULAR,
                PermisoCodigos.ETIQUETA_IMPRIMIR,
                PermisoCodigos.ETIQUETA_REEMPLAZAR,
                PermisoCodigos.ETIQUETA_REENVIAR,
                PermisoCodigos.JORNADA_ABRIR,
                PermisoCodigos.JORNADA_EDITAR_HORARIO,
                PermisoCodigos.ENTREGA_CONSULTAR,
                PermisoCodigos.ENTREGA_IMPRIMIR,
                PermisoCodigos.DEVOLUCION_CONSULTAR,
                PermisoCodigos.NOTIFICACION_VER,
                PermisoCodigos.REPORTE_VER,
                PermisoCodigos.REPORTE_EXPORTAR
            },
                // ALMACEN
                [PerfilCodigo.ALMACEN] = new HashSet<string>(System.StringComparer.Ordinal)
            {
                PermisoCodigos.ETIQUETA_CONSULTAR,
                PermisoCodigos.ETIQUETA_DEVOLVER,
                PermisoCodigos.REVISION_CONSULTAR,
                PermisoCodigos.ENTREGA_CONFIRMAR,
                PermisoCodigos.DEVOLUCION_CONSULTAR,
                PermisoCodigos.NOTIFICACION_VER,
                PermisoCodigos.REPORTE_VER,
                PermisoCodigos.REPORTE_EXPORTAR,
                PermisoCodigos.REPORTE_SEGUIMIENTO_TRATAMIENTO
            },
                // CALIDAD
                [PerfilCodigo.CALIDAD] = new HashSet<string>(System.StringComparer.Ordinal)
            {
                PermisoCodigos.ETIQUETA_CONSULTAR,
                PermisoCodigos.TRATAMIENTO_GESTIONAR,
                PermisoCodigos.REPORTE_VER,
                PermisoCodigos.REPORTE_HUMEDAD,
                PermisoCodigos.REPORTE_EXPORTAR
            },
                // ADMIN (y Súper Administrador)
                [PerfilCodigo.ADMIN] = new HashSet<string>(System.StringComparer.Ordinal)
            {
                // Acceso total a Etiquetas (igual que el supervisor)
                PermisoCodigos.ETIQUETA_CONSULTAR,
                PermisoCodigos.ETIQUETA_CREAR,
                PermisoCodigos.ETIQUETA_EDITAR,
                PermisoCodigos.ETIQUETA_ANULAR,
                PermisoCodigos.ETIQUETA_IMPRIMIR,
                PermisoCodigos.ETIQUETA_REEMPLAZAR,
                PermisoCodigos.ETIQUETA_REENVIAR,
                
                // Jornadas (Abrir y Reabrir)
                PermisoCodigos.JORNADA_ABRIR,
                PermisoCodigos.JORNADA_EDITAR_HORARIO,
                PermisoCodigos.JORNADA_REABRIR,
                
                // Revisión y Almacén
                PermisoCodigos.REVISION_CONSULTAR,
                PermisoCodigos.ETIQUETA_DEVOLVER, // Por si cubre al de almacén
                PermisoCodigos.ENTREGA_CONFIRMAR,
                
                // Consultas y Reportes
                PermisoCodigos.ENTREGA_CONSULTAR,
                PermisoCodigos.ENTREGA_IMPRIMIR,
                PermisoCodigos.DEVOLUCION_CONSULTAR,
                PermisoCodigos.NOTIFICACION_VER,
                PermisoCodigos.REPORTE_VER,
                PermisoCodigos.REPORTE_EXPORTAR,
                PermisoCodigos.REPORTE_SEGUIMIENTO_TRATAMIENTO,
                
                // Auditoría y Catálogos
                PermisoCodigos.AUDITORIA_VER,
                PermisoCodigos.CATALOGO_ADMIN,
                    //calidad
                PermisoCodigos.TRATAMIENTO_GESTIONAR,
                PermisoCodigos.REPORTE_HUMEDAD,
                PermisoCodigos.USUARIOS_GESTIONAR
            }
            };

        public static bool TienePermiso(PerfilCodigo perfil, string codigoPermiso)
        {
            if (string.IsNullOrEmpty(codigoPermiso)) return false;
            HashSet<string> set;
            if (!Matriz.TryGetValue(perfil, out set)) return false;
            return set.Contains(codigoPermiso);
        }

        public static bool TienePermiso(Sesion sesion, string codigoPermiso)
        {
            if (sesion == null) return false;
            return TienePermiso(sesion.Perfil, codigoPermiso);
        }
    }
}