using CapaEntidad; // Importa el espacio de nombres para acceder a las entidades
using CapaNegocio; // Importa el espacio de nombres para acceder a la lógica de negocio
using DocumentFormat.OpenXml.Wordprocessing;
using System; // Importa el espacio de nombres System para tipos básicos y primitivos
using System.Collections.Generic; // Importa el espacio de nombres para trabajar con colecciones genéricas
using System.ComponentModel; // Importa el espacio de nombres para componentes y modelos visuales
using System.Data; // Importa el espacio de nombres para trabajar con datos
using System.Drawing; // Importa el espacio de nombres para funcionalidades de dibujo y gráficos
using System.IO;
using System.Linq; // Importa el espacio de nombres para consultas LINQ
using System.Text; // Importa el espacio de nombres para manipulación de cadenas y texto
using System.Threading.Tasks; // Importa el espacio de nombres para trabajar con tareas asincrónicas
using System.Windows.Forms; // Importa el espacio de nombres para aplicaciones de Windows Forms
using iTextSharp.text; // Importa el espacio de nombres para trabajar con iTextSharp
using iTextSharp.text.pdf;
using iTextSharp.tool.xml;


namespace CapPresentacion // Espacio de nombres del formulario
{
    public partial class FrmDetallesCompra : Form // Clase del formulario
    {
        public FrmDetallesCompra() // Constructor de la clase
        {
            InitializeComponent(); // Inicializa los componentes del formulario
        }

        // Manejador de eventos para el clic en el botón "Buscar"
        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            // Obtiene la compra con el número ingresado
            Compra oCompra = new CN_Compra().ObtenerCompra(txtBusqueda.Text);
           

            // Verifica si se encontró una compra
            if (oCompra.IdCompra != 0)
            {
                txtBusqueda.Text = oCompra.NumeroDocumento;
                // Muestra los detalles de la compra en los campos correspondientes del formulario
                TxtFecha.Text = oCompra.FechaCreacion;
                txtTipoDocumento.Text = oCompra.TipoDocumento;
                txtUsuario.Text = oCompra.oUsuario.NombreCompleto;
                TxtNumeroProveedor.Text = oCompra.oProveder.Documento;
                TxtNombreProveedor.Text = oCompra.oProveder.RazonSocial;
                // Limpia el DataGridView para agregar nuevas filas
                dgvdata.Rows.Clear();
                // Itera sobre los detalles de la compra
                foreach (Detalle_Compra dc in oCompra.oDetalleCompra)
                {
                    // Agrega una nueva fila con los detalles del producto
                    dgvdata.Rows.Add(new object[] { dc.oProducto.Nombre, dc.PrecioCompra, dc.Cantidad, dc.MontoTotal });
                }

                // Muestra el precio total de la compra
                TxtPrecioTotal.Text = oCompra.MontoTotal.ToString("0.00");
            }
            
        }

        // Manejador de eventos para el clic en el botón "Limpiar"
        private void btnLimpiarBuscador_Click(object sender, EventArgs e)
        {
            // Limpia los campos de búsqueda y los datos mostrados en el formulario
            TxtFecha.Text = " ";
            txtTipoDocumento.Text = " ";
            txtUsuario.Text = " ";
            TxtNumeroProveedor.Text = " ";
            TxtNombreProveedor.Text = " ";

            // Limpia el DataGridView
            dgvdata.Rows.Clear();
            // Restablece el campo de precio total a cero
            TxtPrecioTotal.Text = "0.00";
        }

        // Manejador de eventos para hacer clic en una etiqueta (sin implementación)
        private void label10_Click(object sender, EventArgs e)
        {
            // Sin implementación
        }

        // Manejador de eventos para cargar el formulario (sin implementación)
        private void FrmDetallesCompra_Load(object sender, EventArgs e)
        {
            // Sin implementación
        }

        private void iconButton1_Click(object sender, EventArgs e)
        {
            if (txtTipoDocumento.Text == "")
            {
                MessageBox.Show("No se encuentraron resultados");
                return;
            }
            string Texto_HTML = Properties.Resources.PlantillaCompra.ToString();
            Negocio odatos = new CN_Negocio().ObtenerDatos();

            Texto_HTML = Texto_HTML.Replace("@nombrenegocio",odatos.Nombre.ToUpper());  
            Texto_HTML = Texto_HTML.Replace("@docnegocio",odatos.RUC.ToString());   
            Texto_HTML = Texto_HTML.Replace("@direcnegocio",odatos.Direccion);


            Texto_HTML = Texto_HTML.Replace("@tipodocumento", txtTipoDocumento.Text.ToUpper());
            Texto_HTML = Texto_HTML.Replace("@numerodocumento", txtBusqueda.Text);
            Texto_HTML = Texto_HTML.Replace("@docproveedor", TxtNumeroProveedor.Text);
            Texto_HTML = Texto_HTML.Replace("@nombreproveedor", TxtNombreProveedor.Text);
            Texto_HTML = Texto_HTML.Replace("@fecharegistro",TxtFecha.Text);
            Texto_HTML = Texto_HTML.Replace("@usuarioregistro",txtUsuario.Text);

            string filas = string.Empty;
            foreach (DataGridViewRow row in dgvdata.Rows)
            {

                filas += "<tr>";
                filas += "<td>" + row.Cells["Producto"].Value.ToString() + "</td>";
                filas += "<td>" + row.Cells["PrecioCompra"].Value.ToString() + "</td>";
                filas += "<td>" + row.Cells["Cantidad"].Value.ToString() + "</td>";
                filas += "<td>" + row.Cells["SubTotal"].Value.ToString() + "</td>";
                filas += "</tr>";
            }
            Texto_HTML = Texto_HTML.Replace("@filas", filas);
            Texto_HTML = Texto_HTML.Replace("@montototal",TxtPrecioTotal.Text);  

            SaveFileDialog savefile = new SaveFileDialog();
            savefile.FileName = string.Format("Compra_{0}.pdf", txtBusqueda.Text);
            savefile.Filter = "Pdf files | *.pdf* ";
            if (savefile.ShowDialog() == DialogResult.OK)
            {
                using (FileStream stream = new FileStream(savefile.FileName, FileMode.Create))
                {
                    iTextSharp.text.Document pdfDoc = new iTextSharp.text.Document(iTextSharp.text.PageSize.A4, 25f, 25f, 25f, 25f);

                    PdfWriter writter = PdfWriter.GetInstance(pdfDoc, stream);
                    pdfDoc.Open();

                    bool obtenido = true;
                    byte[] byteImage = new CN_Negocio().ObtenerLogo(out obtenido);

                    if (obtenido)
                    {
                        iTextSharp.text.Image img = iTextSharp.text.Image.GetInstance(byteImage);
                        img.ScaleToFit(60, 60);
                        img.Alignment = iTextSharp.text.Image.UNDERLYING;
                        img.SetAbsolutePosition(pdfDoc.Left, pdfDoc.GetTop(51));
                        pdfDoc.Add(img);
                    }

                    using (StringReader sr = new StringReader (Texto_HTML)){
                        XMLWorkerHelper.GetInstance().ParseXHtml(writter, pdfDoc, sr);
                    }
                    pdfDoc.Close();
                    stream.Close();


                }
            }
        }
    }
}
