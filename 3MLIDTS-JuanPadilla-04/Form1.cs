using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace _3MLIDTS_JuanPadilla_04
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtApellidos.Text) ||
                string.IsNullOrWhiteSpace(txtEdad.Text) ||
                (!rbHombre.Checked && !rbMujer.Checked))
            {
                MessageBox.Show("¡Juan, faltan datos! La IA requiere todos los campos para el registro.",
                    "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            // Validacion que Nombre y Apellidos NO contengan números
            if (txtNombre.Text.Any(char.IsDigit) || txtApellidos.Text.Any(char.IsDigit))
            {
                MessageBox.Show("El nombre y los apellidos solo deben contener letras.",
                    "Error de Formato", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Validacion que Edad sea un número entero
            if (!int.TryParse(txtEdad.Text, out _))
            {
                MessageBox.Show("La edad debe ser un número entero válido.",
                    "Error de Formato", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Validacion que Teléfono sea numérico
            if (!long.TryParse(txtTelefono.Text, out _))
            {
                MessageBox.Show("El teléfono debe contener solo números.",
                    "Error de Formato", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Validacion Estatura (Permite decimales)
            if (!double.TryParse(txtEstatura.Text, out _))
            {
                MessageBox.Show("La estatura debe ser un número (ej: 1.75).",
                    "Error de Formato", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string genero = rbHombre.Checked ? "Masculino" : "Femenino";
            string fechaRegistro = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");

            string datosParaArchivo = $"--- REGISTRO DATACODE IA ---\n" +
                                      $"Fecha: {fechaRegistro}\n" +
                                      $"Nombre: {txtNombre.Text}\n" +
                                      $"Apellidos: {txtApellidos.Text}\n" +
                                      $"Edad: {txtEdad.Text}\n" +
                                      $"Estatura: {txtEstatura.Text}\n" +
                                      $"Teléfono: {txtTelefono.Text}\n" +
                                      $"Género: {genero}\n" +
                                      "-----------------------------\n";

            string rutaEscritorio = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "Registro_IA_Csharp.txt");

            try
            {
                File.AppendAllText(rutaEscritorio, datosParaArchivo);

                MessageBox.Show($"¡Datos guardados correctamente, Juan!\nArchivo creado en el escritorio.",
                    "Sincronización Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);

                btnBorrar_Click(null, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocurrió un error al guardar: {ex.Message}", "Error de Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            txtNombre.Clear();
            txtApellidos.Clear();
            txtEdad.Clear();
            txtEstatura.Clear();
            txtTelefono.Clear();
            rbHombre.Checked = false;
            rbMujer.Checked = false;
            txtNombre.Focus();
        }
    }
}