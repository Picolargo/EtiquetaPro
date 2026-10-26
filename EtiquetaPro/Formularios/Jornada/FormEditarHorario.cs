using System;
using System.Data;
using System.Windows.Forms;
using MetroFramework.Forms;
using Npgsql;
using EtiquetaPro.Infraestructura;

namespace EtiquetaPro.Formularios.Jornada
{
    public partial class FormEditarHorario : MetroForm
    {
        private DatabaseHelper _db;
        private long _idJornada;
        private DateTime _fechaOperativa;
        private DateTime _horaInicioReal;

        public FormEditarHorario(long idJornada, DateTime fechaOperativa, DateTime horaInicioReal)
        {
            InitializeComponent();
            _db = new DatabaseHelper();
            _idJornada = idJornada;
            _fechaOperativa = fechaOperativa;
            _horaInicioReal = horaInicioReal;
        }

        private void FormEditarHorario_Load(object sender, EventArgs e)
        {
            lblInfoJornada.Text = $"Extendiendo jornada del día: {_fechaOperativa:dd/MM/yyyy}\nInició a las: {_horaInicioReal:HH:mm}";
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!mtbHoraFin.MaskCompleted)
            {
                MessageBox.Show("Debes completar la hora en formato de 24 hrs (ej. 18:30).", "Formato Inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                mtbHoraFin.Focus();
                return;
            }

            if (!TimeSpan.TryParse(mtbHoraFin.Text, out TimeSpan nuevaHora))
            {
                MessageBox.Show("La hora ingresada no es válida. Intenta de nuevo.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // En lugar de calcular el fin en C#, se lo pasamos a PostgreSQL como un intervalo
                // Ej. si el usuario pone 14:00, le pasamos "14:00:00" y la BD lo aplica a la fecha operativa.
                string query = @"
                    DO $$
                    DECLARE
                        v_fecha_op date;
                        v_inicio timestamptz;
                        v_nuevo_fin timestamptz;
                    BEGIN
                        -- Obtenemos la fecha y el inicio real de la jornada
                        SELECT fecha_operativa, inicio_real INTO v_fecha_op, v_inicio 
                        FROM public.jornada WHERE id_jornada = " + _idJornada + @";
                        
                        -- Construimos la nueva fecha de fin basándonos en la fecha operativa
                        v_nuevo_fin := (v_fecha_op::timestamp + time '" + nuevaHora.ToString(@"hh\:mm\:ss") + @"') AT TIME ZONE 'America/Mexico_City';
                        
                        -- Si el fin es menor al inicio, le sumamos un día (cruzó medianoche)
                        IF v_nuevo_fin <= v_inicio THEN
                            v_nuevo_fin := v_nuevo_fin + interval '1 day';
                        END IF;

                        -- Ejecutamos la función pasando el inicio original y el nuevo fin
                        PERFORM public.fn_editar_horario_jornada(
                            " + _idJornada + @", 
                            v_inicio, 
                            v_nuevo_fin, 
                            'Ajuste manual por supervisor', 
                            " + Sesion.Actual.IdUsuario + @"
                        );
                    END $$;";

                _db.ExecuteNonQuery(query);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                string errorReal = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                MessageBox.Show("Error al editar horario: " + errorReal, "Error de Base de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}