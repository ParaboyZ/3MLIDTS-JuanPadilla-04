using System;
using System.IO;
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
            // 1. Validación de campos (Modo IA)
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtApellidos.Text) ||
                string.IsNullOrWhiteSpace(txtEdad.Text) ||
                (!rbHombre.Checked && !rbMujer.Checked))
            {
                MessageBox.Show("¡Juan, faltan datos! La IA requiere todos los campos para el registro.",
                    "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Preparación de datos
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

            // 3. Ruta dinámica al Escritorio
            string rutaEscritorio = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "Registro_IA_Csharp.txt");

            try
            {
                // Usamos File.AppendAllText para que se añada al final sin borrar lo anterior
                File.AppendAllText(rutaEscritorio, datosParaArchivo);

                MessageBox.Show($"¡Datos guardados correctamente, Juan!\nArchivo creado en el escritorio.",
                    "Sincronización Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Limpiamos después de guardar exitosamente
                btnBorrar_Click(null, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocurrió un error al guardar: {ex.Message}", "Error de Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            // Limpiamos todos los campos de texto
            txtNombre.Clear();
            txtApellidos.Clear();
            txtEdad.Clear();
            txtEstatura.Clear();
            txtTelefono.Clear();

            // Desmarcamos los RadioButtons
            rbHombre.Checked = false;
            rbMujer.Checked = false;

            // Regresamos el foco al primer campo
            txtNombre.Focus();
        }
    }
}