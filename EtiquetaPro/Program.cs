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

            // 2) Login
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
            Application.Run(new FormPrincipal());
        }
    }
}