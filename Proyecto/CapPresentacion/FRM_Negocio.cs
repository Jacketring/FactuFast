using CapaEntidad; // Importa el espacio de nombres CapaEntidad donde se encuentra la clase Negocio
using CapaNegocio; // Importa el espacio de nombres CapaNegocio donde se encuentra la lógica de negocio para el negocio
using DocumentFormat.OpenXml.Drawing.Diagrams; // Importa el espacio de nombres para trabajar con imágenes
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CapPresentacion
{
    public partial class FRM_Negocio : Form
    {
        public FRM_Negocio()
        {
            InitializeComponent();
        }

        // Método para convertir un arreglo de bytes en una imagen
        public Image ByteToImagen(byte[] imageBytes)
        {
            MemoryStream ms = new MemoryStream();
            ms.Write(imageBytes, 0, imageBytes.Length);
            Image image = new Bitmap(ms);

            return image;
        }

        private void FRM_Negocio_Load(object sender, EventArgs e)
        {
            // Cargar el logo del negocio
            bool obtenido = true;
            byte[] byteimage = new CN_Negocio().ObtenerLogo(out obtenido);

            if (obtenido)
                picLogo.Image = ByteToImagen(byteimage);

            // Obtener y mostrar los datos del negocio en los campos de texto
            Negocio datos = new CN_Negocio().ObtenerDatos();
            TxtNombreNegocio.Text = datos.Nombre;
            TxtRUC.Text = datos.RUC;
            TxtDireccion.Text = datos.Direccion;
        }

        private void Btn_Subir_Click(object sender, EventArgs e)
        {
            // Botón para subir un logo para el negocio
            String mensaje = string.Empty;

            OpenFileDialog oOpenFileDiaglo = new OpenFileDialog();
            oOpenFileDiaglo.FileName = "Archivos de imagen|*.jpg;*.jpeg;*.png";

            if (oOpenFileDiaglo.ShowDialog() == DialogResult.OK)
            {
                // Leer el archivo de imagen seleccionado
                byte[] byteimage = File.ReadAllBytes(oOpenFileDiaglo.FileName);
                bool respuesta = new CN_Negocio().ActualizarLogo(byteimage, out mensaje);

                // Si se actualizó correctamente, mostrar el nuevo logo
                if (respuesta)
                    picLogo.Image = ByteToImagen(byteimage);
                else
                {
                    // Mostrar un mensaje de error si la actualización falla
                    MessageBox.Show(mensaje, "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
        }

        private void Btn_GuardarCB_Click(object sender, EventArgs e)
        {
            // Botón para guardar los datos del negocio
            String mensaje = string.Empty;

            // Crear un objeto Negocio con los datos ingresados en los campos de texto
            Negocio obj = new Negocio()
            {
                Nombre = TxtNombreNegocio.Text,
                RUC = TxtRUC.Text,
                Direccion = TxtDireccion.Text
            };

            // Guardar los datos del negocio y mostrar un mensaje según el resultado
            bool respuesta = new CN_Negocio().GuardarDatos(obj, out mensaje);

            if (respuesta)
            {
                MessageBox.Show("Los cambios fueron guardados", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("No se pudieron guardar los cambios", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
