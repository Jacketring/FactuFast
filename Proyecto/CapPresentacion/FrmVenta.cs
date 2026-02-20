using CapaEntidad;
using CapaNegocio;
using CapPresentacion.Modales;
using CapPresentacion.Util; // Importa el espacio de nombres de utilidades
using DocumentFormat.OpenXml.Drawing.Charts; // Importa el espacio de nombres para gráficos en formato OpenXML
using DocumentFormat.OpenXml.Drawing.Diagrams; // Importa el espacio de nombres para diagramas en formato OpenXML
using DocumentFormat.OpenXml.Vml.Spreadsheet; // Importa el espacio de nombres para hojas de cálculo en formato OpenXML
using System; // Importa el espacio de nombres principal del sistema
using System.Collections.Generic; // Importa el espacio de nombres para colecciones genéricas
using System.ComponentModel; // Importa el espacio de nombres para componentes
using System.Data; // Importa el espacio de nombres para manejo de datos
using System.Drawing; // Importa el espacio de nombres para gráficos y dibujos
using System.Linq; // Importa el espacio de nombres para consultas LINQ
using System.Text; // Importa el espacio de nombres para manipulación de texto
using System.Threading.Tasks; // Importa el espacio de nombres para tareas asincrónicas
using System.Windows.Forms; // Importa el espacio de nombres para aplicaciones de Windows Forms

namespace CapPresentacion // Define el espacio de nombres del formulario de presentación
{
    public partial class FrmVenta : Form // Declara la clase FrmVenta que hereda de Form
    {
        private Usuario _Usuario; // Declara una variable privada para almacenar el usuario actual

        public FrmVenta(Usuario oUsuario = null) // Constructor del formulario FrmVenta que acepta un usuario como parámetro opcional
        {
            _Usuario = oUsuario; // Asigna el usuario proporcionado al campo privado _Usuario
            InitializeComponent(); // Inicializa los componentes del formulario
        }

        private void FrmVenta_Load(object sender, EventArgs e) // Método que se ejecuta al cargar el formulario FrmVenta
        {
            CB_TipoDoc.Items.Add(new OptioncesCombo() { Valor = "Bolera ", Texto = "Ticket" }); // Agrega opciones al ComboBox CB_TipoDoc
            CB_TipoDoc.Items.Add(new OptioncesCombo() { Valor = "factura", Texto = "Factura" });
            CB_TipoDoc.DisplayMember = "Texto"; // Establece el campo a mostrar en el ComboBox como "Texto"
            CB_TipoDoc.ValueMember = "Valor"; // Establece el campo de valor en el ComboBox como "Valor"
            CB_TipoDoc.SelectedIndex = 0; // Establece el índice seleccionado en el ComboBox como 0

            TxtFecha.Text = DateTime.Now.ToString("dd/MM/yyyy"); // Establece la fecha actual en el campo TxtFecha

            TxtIdProducto.Text = "0"; // Establece el valor predeterminado en el campo TxtIdProducto

            txtPagarCon.Text = ""; // Establece el valor predeterminado en el campo txtPagarCon
            TxtCambio.Text = ""; // Establece el valor predeterminado en el campo TxtCambio
            TxtPagarTotal.Text = "0"; // Establece el valor predeterminado en el campo TxtPagarTotal
        }

        private void BtnBuscarProovedor_Click(object sender, EventArgs e) // Método que se ejecuta al hacer clic en el botón BtnBuscarProovedor
        {
            using (var modal_ = new Form1()) // Crea una instancia del formulario de búsqueda de proveedores (Form1)
            {
                var result = modal_.ShowDialog(); // Muestra el formulario de búsqueda de proveedores como un diálogo modal

                if (result == DialogResult.OK) // Si se selecciona un proveedor y se presiona "Aceptar"
                {
                    TextNombreDelCliente.Text = modal_._Cliente.NombreCompleto; // Muestra el nombre completo del cliente seleccionado en el campo TextNombreDelCliente
                    TxtClienteDoc.Text = modal_._Cliente.Documento; // Muestra el documento del cliente seleccionado en el campo TxtClienteDoc
                    TxtCodProducto.Select(); // Establece el foco en el campo para el código de producto
                }
                else // Si se cancela la selección de un proveedor
                {
                    TxtClienteDoc.Select(); // Establece el foco en el campo TxtClienteDoc
                }
            }
        }

        private void BtnBuscarProducto_Click(object sender, EventArgs e) // Método que se ejecuta al hacer clic en el botón BtnBuscarProducto
        {
            using (var modal_ = new md_producto()) // Crea una instancia del formulario de búsqueda de productos (md_producto)
            {
                var result = modal_.ShowDialog(); // Muestra el formulario de búsqueda de productos como un diálogo modal

                if (result == DialogResult.OK) // Si se selecciona un producto y se presiona "Aceptar"
                {
                    TxtIdProducto.Text = modal_._Producto.IdProducto.ToString(); // Muestra el ID del producto seleccionado en el campo TxtIdProducto
                    TxtCodProducto.Text = modal_._Producto.Codigo; // Muestra el código del producto seleccionado en el campo TxtCodProducto
                    TxtProducto.Text = modal_._Producto.Nombre; // Muestra el nombre del producto seleccionado en el campo TxtProducto
                    TxtPrecio.Text = modal_._Producto.PrecioVenta.ToString(); // Muestra el precio de venta del producto seleccionado en el campo TxtPrecio
                    txtStock.Text = modal_._Producto.Stock.ToString(); // Muestra el stock del producto seleccionado en el campo txtStock
                    TxtCantidad.Select(); // Establece el foco en el campo para la cantidad del producto
                }
                else // Si se cancela la selección de un producto
                {
                    TxtCodProducto.Select(); // Establece el foco en el campo TxtCodProducto
                }
            }
        }

        private void TxtCodProducto_KeyDown(object sender, KeyEventArgs e) // Método que se ejecuta al presionar una tecla en el campo TxtCodProducto
        {
            if (e.KeyData == Keys.Enter) // Si se presiona la tecla Enter
            {
                Producto oProducto = new CN_Producto().Listar().Where(p => p.Codigo == TxtCodProducto.Text && p.Estado == true).FirstOrDefault(); // Busca un producto con el código especificado

                if (oProducto != null) // Si se encuentra un producto con el código especificado
                {
                    TxtCodProducto.BackColor = Color.Honeydew; // Cambia el color de fondo del campo TxtCodProducto a verde claro
                    TxtIdProducto.Text = oProducto.IdProducto.ToString(); // Muestra el ID del producto en el campo TxtIdProducto
                    TxtProducto.Text = oProducto.Nombre.ToString(); // Muestra el nombre del producto en el campo TxtProducto
                    TxtPrecio.Text = oProducto.PrecioVenta.ToString("0.00"); // Muestra el precio de venta del producto en el campo TxtPrecio
                    txtStock.Text = oProducto.Stock.ToString(); // Muestra el stock del producto en el campo txtStock
                    TxtCantidad.Select(); // Establece el foco en el campo para la cantidad del producto
                }
                else // Si no se encuentra un producto con el código especificado
                {
                    TxtCodProducto.BackColor = Color.MistyRose; // Cambia el color de fondo del campo TxtCodProducto a rosa claro
                    TxtIdProducto.Text = "0"; // Establece el valor predeterminado en el campo TxtIdProducto
                    TxtProducto.Text = ""; // Establece el valor predeterminado en el campo TxtProducto
                    TxtPrecio.Text = ""; // Establece el valor predeterminado en el campo TxtPrecio
                    txtStock.Text = ""; // Establece el valor predeterminado en el campo txtStock
                    TxtCantidad.Value = 1; // Establece el valor predeterminado en el campo TxtCantidad
                }
            }
        }

        private void BtnAgregarProducto_Click_1(object sender, EventArgs e) // Método que se ejecuta al hacer clic en el botón BtnAgregarProducto
        {
            // Se verifica si se ha seleccionado un producto
            if (int.Parse(TxtIdProducto.Text) == 0)
            {
                MessageBox.Show("Debe seleccionar un producto", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Exclamation); // Muestra un mensaje de advertencia si no se ha seleccionado un producto
                return;
            }

            decimal precio = 0; // Variable para almacenar el precio del producto
            bool producto_existe = true; // Variable para verificar si el producto ya existe en la lista de productos

            // Se verifica si el precio ingresado es válido
            if (!decimal.TryParse(TxtPrecio.Text, out precio))
            {
                MessageBox.Show("Precio  - Formato moneda incorrecto", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Exclamation); // Muestra un mensaje de advertencia si el formato del precio es incorrecto
                TxtPrecio.Select(); // Establece el foco en el campo TxtPrecio
                return;
            }

            // Se verifica si la cantidad ingresada es mayor al stock disponible
            if (Convert.ToInt32(txtStock.Text) < Convert.ToInt32(TxtCantidad.Value.ToString()))
            {
                MessageBox.Show("La cantidad no puede ser mayor al stock ", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Exclamation); // Muestra un mensaje de advertencia si la cantidad es mayor al stock
                return;
            }

            // Se verifica si el producto ya está en la lista de productos
            foreach (DataGridViewRow fila in dgvdata.Rows)
            {
                if (fila.Cells["IdProducto"].Value.ToString() == TxtIdProducto.Text)
                {
                    producto_existe = true; // Establece la variable producto_existe como verdadera si el producto ya está en la lista
                    break;
                }
            }

            // Si el producto ya está en la lista, se resta el stock
            if (producto_existe)
            {
                bool respuesta = new CN_Venta().RestarStock(Convert.ToInt32(TxtIdProducto.Text), Convert.ToInt32(TxtCantidad.Value.ToString())); // Resta la cantidad seleccionada del stock del producto

                if (respuesta) // Si se resta el stock correctamente
                {
                    dgvdata.Rows.Add(new object[] // Agrega una nueva fila a la tabla de productos seleccionados
                    {
                        TxtIdProducto.Text,
                        TxtProducto.Text,
                        precio.ToString("0.00"),
                        TxtCantidad.Value.ToString(),
                        (TxtCantidad.Value * precio).ToString("0.00")
                    });
                    calcularTotal(); // Calcula el total de la venta
                    limpiarProducto(); // Limpia los campos relacionados al producto
                    TxtCodProducto.Select(); // Establece el foco en el campo TxtCodProducto
                }
            }
            else
            {
                MessageBox.Show("No Funciona ");
            }
        }

        private void calcularTotal() // Método para calcular el total de la venta
        {
            decimal total = 0; // Variable para almacenar el total de la venta

            // Se verifica si hay productos en la lista
            if (dgvdata.Rows.Count > 0)
            {
                // Se calcula el total sumando los subtotales de cada producto en la lista
                foreach (DataGridViewRow row in dgvdata.Rows)
                {
                    total += Convert.ToDecimal(row.Cells["SubTotal"].Value.ToString());
                }

                TxtPagarTotal.Text = total.ToString("0.00"); // Muestra el total en el campo TxtPagarTotal
            }
        }

        private void limpiarProducto() // Método para limpiar los campos relacionados al producto
        {
            TxtIdProducto.Text = "0"; // Establece el valor predeterminado en el campo TxtIdProducto
            TxtCodProducto.Text = ""; // Establece el valor predeterminado en el campo TxtCodProducto
            TxtProducto.Text = ""; // Establece el valor predeterminado en el campo TxtProducto
            TxtPrecio.Text = ""; // Establece el valor predeterminado en el campo TxtPrecio
            txtStock.Text = ""; // Establece el valor predeterminado en el campo txtStock
            TxtCantidad.Value = 1; // Establece el valor predeterminado en el campo TxtCantidad
        }

        private void dgvdata_CellPainting(object sender, DataGridViewCellPaintingEventArgs e) // Método para personalizar la apariencia de las celdas en la tabla de productos
        {
            if (e.RowIndex < 0) // Si el índice de fila es menor que 0 (no se trata de una fila de datos)
                return;

            if (e.ColumnIndex == 5) // Si el índice de columna es 5 (columna de botón "Eliminar")
            {
                e.Paint(e.CellBounds, DataGridViewPaintParts.All); // Pinta la celda

                var w = Properties.Resources.delete24.Width; // Obtiene el ancho del ícono de eliminación
                var h = Properties.Resources.delete24.Height; // Obtiene la altura del ícono de eliminación
                var x = e.CellBounds.Left + (e.CellBounds.Width - w) / 2; // Calcula la posición X del ícono de eliminación
                var y = e.CellBounds.Top + (e.CellBounds.Height - w) / 2; // Calcula la posición Y del ícono de eliminación

                e.Graphics.DrawImage(Properties.Resources.delete24, new Rectangle(x, y, w, h)); // Dibuja el ícono de eliminación en la celda
                e.Handled = true; // Marca el evento como manejado
            }
        }

        private void dgvdata_CellContentClick(object sender, DataGridViewCellEventArgs e) // Método que se ejecuta al hacer clic en una celda de la tabla de productos
        {
            if (dgvdata.Columns[e.ColumnIndex].Name == "btnEliminar") // Si se hace clic en el botón de la columna "Eliminar"
            {
                int indice = e.RowIndex; // Obtiene el índice de la fila seleccionada

                if (indice >= 0) // Si el índice es válido
                {
                    bool respuesta = new CN_Venta().SumarStock( // Suma el stock del producto eliminado
                        Convert.ToInt32(dgvdata.Rows[indice].Cells["IdProducto"].Value.ToString()),
                        Convert.ToInt32(dgvdata.Rows[indice].Cells["Cantidad"].Value.ToString()));

                    if (respuesta) // Si se suma el stock correctamente
                    {
                        dgvdata.Rows.RemoveAt(indice); // Elimina la fila de la tabla de productos
                        calcularTotal(); // Calcula el total de la venta
                    }
                }
            }
        }

        // Los siguientes métodos son para validar la entrada de datos en ciertos campos de texto mediante el evento KeyPress
        private void TxtPrecio_KeyPress(object sender, KeyPressEventArgs e) { /* Implementación omitida */ }
        private void txtStock_KeyPress(object sender, KeyPressEventArgs e) { /* Implementación omitida */ }
        private void txtPagarCon_KeyPress(object sender, KeyPressEventArgs e) { /* Implementación omitida */ }

        private void calcularcambio() // Método para calcular el cambio de la venta
        {
            // Se verifica si hay productos en la venta
            if (TxtPagarTotal.Text.Trim() == "")
            {
                MessageBox.Show("No existen productos en la venta", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Exclamation); // Muestra un mensaje de advertencia si no hay productos en la venta
                return;
            }

            decimal pagocon;
            decimal total = Convert.ToDecimal(TxtPagarTotal.Text); // Obtiene el total de la venta

            // Se verifica si se ha ingresado un valor en el campo de pago con
            if (txtPagarCon.Text.Trim() == "")
            {
                txtPagarCon.Text = "0"; // Si no se ha ingresado ningún valor, se establece el valor predeterminado como 0
            }

            // Se verifica si el valor ingresado en el campo de pago con es válido
            if (decimal.TryParse(txtPagarCon.Text.Trim(), out pagocon))
            {
                // Se verifica si el monto pagado es menor que el total de la venta
                if (pagocon < total)
                {
                    TxtCambio.Text = "0"; // Si el monto pagado es menor que el total, el cambio es 0
                }
                else
                {
                    decimal cambio = pagocon - total; // Calcula el cambio
                    TxtCambio.Text = cambio.ToString("0.00"); // Muestra el cambio en el campo TxtCambio
                }
            }
        }

        private void txtPagarCon_KeyDown(object sender, KeyEventArgs e) // Método que se ejecuta al presionar una tecla en el campo txtPagarCon
        {
            if (e.KeyData == Keys.Enter) // Si se presiona la tecla Enter
            {
                calcularcambio(); // Calcula el cambio
            }
        }

        private void Btn_Registrar_Click(object sender, EventArgs e) // Método que se ejecuta al hacer clic en el botón Btn_Registrar
        {
            // Se verifican las condiciones para registrar la venta
            if (TxtClienteDoc.Text == "")
            {
                MessageBox.Show("Debes ingresar documento del cliente ", " Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Exclamation); // Muestra un mensaje de advertencia si no se ingresa el documento del cliente
                return;
            }
            if (TextNombreDelCliente.Text == "")
            {
                MessageBox.Show("Debes ingresar el nombre del cliente", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Exclamation); // Muestra un mensaje de advertencia si no se ingresa el nombre del cliente
                return;
            }
            if (dgvdata.Rows.Count < 1)
            {
                MessageBox.Show("Debes ingresar productos en la venta", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Exclamation); // Muestra un mensaje de advertencia si no hay productos en la venta
                return;
            }

            // Se crea una tabla para almacenar el detalle de la venta
            System.Data.DataTable detalle_venta = new System.Data.DataTable();
            detalle_venta.Columns.Add("IdProducto", typeof(int)); // Columna para el ID del producto
            detalle_venta.Columns.Add("PrecioVenta", typeof(decimal)); // Columna para el precio de venta del producto
            detalle_venta.Columns.Add("Cantidad", typeof(int)); // Columna para la cantidad del producto
            detalle_venta.Columns.Add("SubTotal", typeof(decimal)); // Columna para el subtotal del producto

            // Se agregan los detalles de cada producto en la tabla de detalle de venta
            foreach (DataGridViewRow row in dgvdata.Rows)
            {
                detalle_venta.Rows.Add(new object[]
                {
                    row.Cells["IdProducto"].Value.ToString(),
                    row.Cells["Precio"].Value.ToString(),
                    row.Cells["Cantidad"].Value.ToString(),
                    row.Cells["SubTotal"].Value.ToString()
                });
            }

            // Se obtiene el correlativo de la venta y se formatea como número de documento
            int idcorrelactivo = new CN_Venta().ObtenerCorrelativo();
            string numeroDocumento = string.Format("{0:00000}", idcorrelactivo);

            calcularcambio(); // Calcula el cambio de la venta

            // Se crea un objeto de tipo Venta con los datos de la venta
            Venta oVenta = new Venta()
            {
                oUsuario = new Usuario() { IdUsuario = _Usuario.IdUsuario },
                TipoDocumento = ((OptioncesCombo)CB_TipoDoc.SelectedItem).Texto,
                NumeroDocumento = numeroDocumento,
                DocumentoCliente = TxtClienteDoc.Text,
                NombreCliente = TextNombreDelCliente.Text,
                MontoPago = Convert.ToDecimal(txtPagarCon.Text),
                MontoCambio = Convert.ToDecimal(TxtCambio.Text),
                MontoTotal = Convert.ToDecimal(TxtPagarTotal.Text)
            };

            string mensaje = string.Empty; // Variable para almacenar mensajes de respuesta
            bool respuesta = new CN_Venta().Registrar(oVenta, detalle_venta, out mensaje); // Registra la venta en la capa de negocio

            if (respuesta) // Si la venta se registra correctamente
            {
                var result = MessageBox.Show("Numero de venta generada \n" + numeroDocumento + "\n\n ¿Deseas copiar al portapapeles ? ", "Mensaje", MessageBoxButtons.YesNo, MessageBoxIcon.Information); // Muestra un mensaje de confirmación con el número de venta generado
                if (result == DialogResult.Yes) // Si se elige copiar el número de venta al portapapeles
                {
                    Clipboard.SetText(numeroDocumento); // Copia el número de venta al portapapeles
                }

                // Limpia los campos y la tabla de productos
                TxtClienteDoc.Text = "";
                TextNombreDelCliente.Text = "";
                dgvdata.Rows.Clear();
                calcularTotal();
                txtPagarCon.Text = "";
                TxtCambio.Text = "";
            }
            else // Si hay un error al registrar la venta
            {
                MessageBox.Show(mensaje, "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Exclamation); // Muestra un mensaje de error
            }
        }
    }
}
