namespace EtiquetaPro.Infraestructura
{
    /// <summary>
    /// Códigos de perfil usados en toda la aplicación. Coinciden con perfil.codigo en la BD
    /// y con los niveles reales de Reporteo.Usuarios (ver nivel_perfil).
    /// </summary>
    public enum PerfilCodigo
    {
        DESCONOCIDO = 0,
        SUPERVISOR = 1,
        ALMACEN = 2,
        ADMIN = 3,
        CALIDAD = 4
    }

    public static class PerfilCodigoExtensions
    {
        public static string ToDbCodigo(this PerfilCodigo perfil)
        {
            switch (perfil)
            {
                case PerfilCodigo.SUPERVISOR: return "SUPERVISOR";
                case PerfilCodigo.ALMACEN: return "ALMACEN";
                case PerfilCodigo.ADMIN: return "ADMIN";
                case PerfilCodigo.CALIDAD: return "CALIDAD";
                default: return string.Empty;
            }
        }

        public static string ToDisplayNombre(this PerfilCodigo perfil)
        {
            switch (perfil)
            {
                case PerfilCodigo.SUPERVISOR: return "Supervisor";
                case PerfilCodigo.ALMACEN: return "Almacén";
                case PerfilCodigo.ADMIN: return "Administrador";
                case PerfilCodigo.CALIDAD: return "Calidad";
                default: return "Desconocido";
            }
        }

        /// <summary>
        /// Mapea el valor de Reporteo.Usuarios.Nivel (o usuario_ref.nivel) a PerfilCodigo.
        /// P-02 resuelto: 'Supervisor', 'Administrador', 'Super Administrador'.
        /// 'Almacen' lo dará de alta el propietario; por eso lo contemplamos aunque no exista hoy.
        /// </summary>
        public static PerfilCodigo FromNivel(string nivel)
        {
            if (string.IsNullOrWhiteSpace(nivel)) return PerfilCodigo.DESCONOCIDO;
            string n = nivel.Trim().ToUpperInvariant();
            switch (n)
            {
                case "SUPERVISOR": return PerfilCodigo.SUPERVISOR;
                case "ALMACEN":
                case "ALMACÉN": return PerfilCodigo.ALMACEN;
                case "ADMINISTRADOR":
                case "SUPER ADMINISTRADOR": return PerfilCodigo.ADMIN;
                case "CALIDAD": return PerfilCodigo.CALIDAD;
                default: return PerfilCodigo.DESCONOCIDO;
            }
        }
    }
}