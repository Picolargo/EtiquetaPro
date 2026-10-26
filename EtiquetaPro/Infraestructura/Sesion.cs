using System;

namespace EtiquetaPro.Infraestructura
{
    /// <summary>
    /// Estado en memoria de la sesión autenticada. Una instancia por proceso.
    /// No persiste a disco; se reinicia con la aplicación.
    /// </summary>
    public class Sesion
    {
        private static readonly object Sync = new object();
        private static Sesion _actual;

        public int IdUsuario { get; private set; }
        public string Usuario { get; private set; }
        public string NoEmpleado { get; private set; }
        public string NivelBd { get; private set; }
        public PerfilCodigo Perfil { get; private set; }
        public DateTime IniciadaEn { get; private set; }

        private Sesion() { }

        public static Sesion Actual
        {
            get { lock (Sync) { return _actual; } }
        }

        public static bool HaySesion
        {
            get { lock (Sync) { return _actual != null; } }
        }

        /// <summary>
        /// Inicializa la sesión a partir de los datos del usuario autenticado.
        /// Lo llamará el login (M03) tras un ValidateUserWithStatus == 1.
        /// </summary>
        public static Sesion Iniciar(int idUsuario, string usuario, string noEmpleado, string nivelBd)
        {
            if (idUsuario <= 0) throw new ArgumentOutOfRangeException(nameof(idUsuario));
            if (string.IsNullOrWhiteSpace(usuario)) throw new ArgumentException("usuario vacío", nameof(usuario));

            var s = new Sesion
            {
                IdUsuario = idUsuario,
                Usuario = usuario,
                NoEmpleado = noEmpleado ?? string.Empty,
                NivelBd = nivelBd ?? string.Empty,
                Perfil = PerfilCodigoExtensions.FromNivel(nivelBd),
                IniciadaEn = DateTime.Now
            };
            lock (Sync) { _actual = s; }
            return s;
        }

        public static void Cerrar()
        {
            lock (Sync) { _actual = null; }
        }
    }
}