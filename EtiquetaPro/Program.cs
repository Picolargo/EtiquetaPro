using System;
using System.Windows.Forms;
using EtiquetaPro.Formularios;
using EtiquetaPro.Infraestructura;

namespace EtiquetaPro
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // 1) Verificación de conexión
            using (var conn = new FormConexion())
            {
                if (conn.ShowDialog() != DialogResult.OK)
                {
                    return; // Sin configuración no se puede continuar
                }
            }

            // 2) Login + pantalla principal, en ciclo:
            //    "Cerrar Sesión" (btn_cerrar_sesion) regresa al paso 2 (login);
            //    cerrar la ventana principal con la X termina la aplicación.
            while (true)
            {
                using (var loginForm = new login())
                {
                    if (loginForm.ShowDialog() != DialogResult.OK)
                    {
                        return; // El usuario canceló o falló el login
                    }
                }

                // 3) Validación final de seguridad
                if (!Sesion.HaySesion)
                {
                    MessageBox.Show("Error crítico: No se pudo iniciar la sesión.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // 4) Arrancar la pantalla principal real
                bool cerrarSesion = false;
                using (var principal = new FormPrincipal())
                {
                    Application.Run(principal);
                    cerrarSesion = principal.CerrarSesion;
                }

                // La sesión siempre se limpia al salir de la pantalla principal.
                Sesion.Cerrar();

                if (!cerrarSesion)
                {
                    return; // Cierre normal de la ventana: termina la aplicación
                }
                // Cierre de sesión: el ciclo vuelve a mostrar el login.
            }
        }
    }
}