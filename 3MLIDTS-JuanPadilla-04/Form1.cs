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
            string nombre = txtNombre.Text;
            string apellidos = txtApellidos.Text;
            string edad = txtEdad.Text;
            string estatura = txtEstatura.Text;
            string telefono = txtTelefono.Text;
            string genero = "";

            if (rbHombre.Checked)
            {
                genero = "Masculino";
            }
            else if (rbMujer.Checked)
            {
                genero = "Femenino";
            }

            string datos = $"Nombre: {nombre}\r\n" +
                           $"Apellido: {apellidos}\r\n" +
                           $"Edad: {edad}\r\n" +
                           $"Estatura: {estatura}\r\n" +
                           $"Telefono: {telefono}\r\n" +
                           $"Genero: {genero}";

            string escritorio = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            string rutaArchivo = Path.Combine(escritorio, "3MLIDTS-JuanPadilla-04.txt");

            try
            {
                using (StreamWriter escritor = new StreamWriter(rutaArchivo, true))
                {
                    escritor.WriteLine("-----------------------------");
                    escritor.WriteLine(datos);
                }

                MessageBox.Show("Datos Guardados Correctamente Juan:\r\n" + datos,
                    "Información - Actividad 04", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar el archivo: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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