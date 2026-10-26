using System;

namespace EtiquetaPro.Infraestructura
{
    /// <summary>
    /// Implementación provisional de IPrincipalHost para M01.
    /// No depende de FormPrincipal; en M03 se sustituye por la versión real.
    /// </summary>
    public class PrincipalHostProvisional : IPrincipalHost
    {
        public PerfilCodigo PerfilCodigo
        {
            get
            {
                var s = Sesion.Actual;
                return s == null ? PerfilCodigo.DESCONOCIDO : s.Perfil;
            }
        }

        public int IdUsuario
        {
            get
            {
                var s = Sesion.Actual;
                return s == null ? 0 : s.IdUsuario;
            }
        }

        public JornadaAbiertaInfo JornadaAbiertaInfo
        {
            get { return null; }
        }

        public void NotificarEstado(string mensaje)
        {
            System.Diagnostics.Debug.WriteLine("[Estado] " + mensaje);
        }

        public void ActualizarInsigniaNotificaciones(int pendientes)
        {
            System.Diagnostics.Debug.WriteLine("[Notif] pendientes=" + pendientes);
        }

        public void RefrescarJornada()
        {
            System.Diagnostics.Debug.WriteLine("[Jornada] refrescar");
        }
    }
}