using CapaEntidad; // Importa el namespace CapaEntidad que contiene las clases de entidades de datos
using System;
using System.Windows.Forms;
using CapaNegocio;
using iTextSharp.tool.xml;
using System.IO;
using iTextSharp.text.pdf; // Importa el namespace CapaNegocio que contiene la lógica de negocio

namespace CapPresentacion
{
    public partial class FrmVerDetallesVenta : Form // Declara la clase FrmVerDetallesVenta que hereda de Form
    {
        public FrmVerDetallesVenta()
        {
            InitializeComponent(); // Inicializa los componentes del formulario
        }

        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            // Maneja el evento clic del botón "Buscar"
            // Obtiene los detalles de una venta basándose en el número de documento ingresado

            // Llama al método ObtenerVenta de la clase CN_Venta para obtener los detalles de la venta
            Venta oVenta = new CN_Venta().ObtenerVenta(txtBusqueda.Text);

            if (oVenta.IdVenta != 0) // Verifica si se encontró la venta (si el IdVenta es diferente de cero)
            {
                // Muestra los detalles de la venta en los controles del formulario
                txtNumeroDeDocumento.Text = oVenta.NumeroDocumento;
                TxtFecha.Text = oVenta.FechaCreacion;
                txtTipoDocumento.Text = oVenta.TipoDocumento;
                txtUsuario.Text = oVenta.oUsuario.NombreCompleto;
                TxtDocCliente.Text = oVenta.DocumentoCliente;
                TxtNombreCompleto.Text = oVenta.NombreCliente;

                dgvdata.Rows.Clear(); // Limpia los datos en el DataGridView

                // Itera a través de los detalles de la venta y los agrega al DataGridView
                foreach (Detalle_Venta dv in oVenta.oDetalle)
                {
                    dgvdata.Rows.Add(new object[] { dv.oProducto.Nombre, dv.PrecioVenta, dv.Cantidad, dv.Subtotal });
                }

                // Muestra los montos totales de la venta
                txtmontototal.Text = oVenta.MontoTotal.ToString("0.00");
                txtMontoPago.Text = oVenta.MontoPago.ToString("0.00");
                txtMontoCambio.Text = oVenta.MontoCambio.ToString("0.00");
            }
        }

        private void FrmVerDetallesVenta_Load(object sender, EventArgs e)
        {
            // Maneja el evento de carga del formulario
            // Aquí se pueden realizar tareas de inicialización cuando el formulario se carga por primera vez
        }

        private void iconButton1_Click(object sender, EventArgs e)
        {
            if (txtTipoDocumento.Text == "")
            {
                MessageBox.Show("No se encuentraron resultados");
                return;
            }
            string Texto_HTML = Properties.Resources.PlantillaVenta.ToString();
            Negocio odatos = new CN_Negocio().ObtenerDatos();

            Texto_HTML = Texto_HTML.Replace("@nombrenegocio", odatos.Nombre.ToUpper());
            Texto_HTML = Texto_HTML.Replace("@docnegocio", odatos.RUC.ToString());
            Texto_HTML = Texto_HTML.Replace("@direcnegocio", odatos.Direccion);


            Texto_HTML = Texto_HTML.Replace("@tipodocumento", txtTipoDocumento.Text.ToUpper());
            Texto_HTML = Texto_HTML.Replace("@numerodocumento", txtBusqueda.Text);
            Texto_HTML = Texto_HTML.Replace("@doccliente", TxtDocCliente.Text);
            Texto_HTML = Texto_HTML.Replace("@nombrecliente", TxtNombreCompleto.Text);
            Texto_HTML = Texto_HTML.Replace("@fecharegistro", TxtFecha.Text);
            Texto_HTML = Texto_HTML.Replace("@usuarioregistro", txtUsuario.Text);

            string filas = string.Empty;
            foreach (DataGridViewRow row in dgvdata.Rows)
            {

                filas += "<tr>";
                filas += "<td>" + row.Cells["Producto"].Value.ToString() + "</td>";
                filas += "<td>" + row.Cells["Precio"].Value.ToString() + "</td>";
                filas += "<td>" + row.Cells["Cantidad"].Value.ToString() + "</td>";
                filas += "<td>" + row.Cells["SubTotal"].Value.ToString() + "</td>";
                filas += "</tr>";
            }
            Texto_HTML = Texto_HTML.Replace("@filas", filas);
            Texto_HTML = Texto_HTML.Replace("@montototal", txtmontototal.Text);
            Texto_HTML = Texto_HTML.Replace("@pagocon", txtMontoPago.Text);
            Texto_HTML = Texto_HTML.Replace("@cambio", txtMontoCambio.Text);


            SaveFileDialog savefile = new SaveFileDialog();
            savefile.FileName = string.Format("Venta_{0}.pdf", txtBusqueda.Text);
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

                    using (StringReader sr = new StringReader(Texto_HTML))
                    {
                        XMLWorkerHelper.GetInstance().ParseXHtml(writter, pdfDoc, sr);
                    }
                    pdfDoc.Close();
                    stream.Close();


                }
            }
        }
    }
  }

