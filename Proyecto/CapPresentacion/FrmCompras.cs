using CapaEntidad; // Importar el espacio de nombres de la capa de entidad
using CapaNegocio; // Importar el espacio de nombres de la capa de negocio
using CapPresentacion.Modales; // Importar el espacio de nombres de los formularios modales
using CapPresentacion.Util; // Importar el espacio de nombres de utilidades
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CapPresentacion
{
    public partial class FrmCompras : Form
    {
        private Usuario _Usuario;

        public FrmCompras(Usuario oUsuario = null) // Constructor de la clase
        {
            _Usuario = oUsuario; // Inicializar el usuario
            InitializeComponent(); // Inicializar los componentes del formulario
        }

        // Evento que se dispara al cargar el formulario
        private void FrmCompras_Load(object sender, EventArgs e)
        {
            // Agregar opciones de tipo de documento en CB_TipoDoc
            CB_TipoDoc.Items.Add(new OptioncesCombo() { Valor = "Boleto", Texto = "Ticket" });
            CB_TipoDoc.Items.Add(new OptioncesCombo() { Valor = "Factura", Texto = "Factura" });
            CB_TipoDoc.DisplayMember = "Texto";
            CB_TipoDoc.ValueMember = "Valor";
            CB_TipoDoc.SelectedIndex = 0;

            // Establecer la fecha actual en TxtFecha
            TxtFecha.Text = DateTime.Now.ToString("dd/MM/yyyy");

            // Establecer valores predeterminados en TxtIdProveedor y TxtIdProducto
            TxtIdProveedor.Text = "0";
            TxtIdProducto.Text = "0";
        }

        // Evento que se dispara al hacer clic en el botón de buscar proveedor
        private void BtnBuscarProovedor_Click(object sender, EventArgs e)
        {
            using (var modal_ = new md_Proveedor()) // Abrir el formulario modal para buscar proveedores
            {
                var result = modal_.ShowDialog(); // Mostrar el formulario y esperar a que el usuario lo cierre

                if (result == DialogResult.OK) // Si el usuario hizo clic en OK
                {
                    // Asignar los datos del proveedor seleccionado a los campos correspondientes
                    TxtIdProveedor.Text = modal_._Proveedor.IdProveedor.ToString();
                    TxtDocProveedor.Text = modal_._Proveedor.Documento;
                    TextNombreDelProveedor.Text = modal_._Proveedor.RazonSocial;
                }
                else // Si el usuario canceló la operación
                {
                    TxtDocProveedor.Select(); // Establecer el foco en el campo de documento del proveedor
                }
            }
        }

        // Evento que se dispara al hacer clic en el botón de buscar producto
        private void BtnBuscarProducto_Click(object sender, EventArgs e)
        {
            using (var modal_ = new md_producto()) // Abrir el formulario modal para buscar productos
            {
                var result = modal_.ShowDialog(); // Mostrar el formulario y esperar a que el usuario lo cierre

                if (result == DialogResult.OK) // Si el usuario hizo clic en OK
                {
                    // Asignar los datos del producto seleccionado a los campos correspondientes
                    TxtIdProducto.Text = modal_._Producto.IdProducto.ToString();
                    TxtCodProducto.Text = modal_._Producto.Codigo;
                    TxtProducto.Text = modal_._Producto.Nombre;

                    TxtPrecioCompra.Select(); // Establecer el foco en el campo de precio de compra
                }
                else // Si el usuario canceló la operación
                {
                    TxtDocProveedor.Select(); // Establecer el foco en el campo de documento del proveedor
                }
            }
        }

        // Evento que se dispara al presionar una tecla en el campo de código de producto
        private void TxtCodProducto_KeyDown(object sender, KeyEventArgs e)
        {
            // Verificar si la tecla presionada fue Enter
            if (e.KeyData == Keys.Enter)
            {
                // Buscar el producto en la lista de productos
                Producto oProducto = new CN_Producto().Listar().Where(p => p.Codigo == TxtCodProducto.Text && p.Estado == true).FirstOrDefault();
                if (oProducto != null) // Si el producto existe
                {
                    TxtCodProducto.BackColor = System.Drawing.Color.Honeydew; // Cambiar el color de fondo del campo de código de producto
                    TxtIdProducto.Text = oProducto.IdProducto.ToString(); // Asignar el ID del producto
                    TxtProducto.Text = oProducto.Nombre; // Asignar el nombre del producto
                    TxtPrecioCompra.Select(); // Establecer el foco en el campo de precio de compra
                    TxtProducto.BackColor = SystemColors.Window; // Restablecer el color de fondo del campo de nombre de producto
                }
                else // Si el producto no existe
                {
                    TxtCodProducto.BackColor = System.Drawing.Color.MistyRose; // Cambiar el color de fondo del campo de código de producto
                    TxtIdProducto.Text = "0"; // Establecer el ID del producto en 0
                    TxtProducto.Text = ""; // Limpiar el campo de nombre de producto
                }
            }
        }

        // Evento que se dispara al hacer clic en el botón de agregar producto
        private void BtnAgregarProducto_Click(object sender, EventArgs e)
        {
            decimal preciocompra = 0;
            decimal precioventa = 0;
            bool producto_existee = false;

            if (int.Parse(TxtIdProducto.Text) == 0) // Verificar si se ha seleccionado un producto
            {
                MessageBox.Show("Debe seleccionar un producto", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            if (!decimal.TryParse(TxtPrecioCompra.Text, out preciocompra)) // Verificar si el precio de compra tiene un formato válido
            {
                MessageBox.Show("Precio Compra - Formato moneda incorrecto", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                TxtPrecioCompra.Select();
                return;
            }
            if (!decimal.TryParse(TxtPrecioVenta.Text, out precioventa)) // Verificar si el precio de venta tiene un formato válido
            {
                MessageBox.Show("Precio Venta - Formato moneda incorrecto", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                TxtPrecioVenta.Select();
                return;
            }

            // Verificar si el producto ya está en la lista
            foreach (DataGridViewRow fila in dgvdata.Rows)
            {
                if (fila.Cells["IdProducto"].Value.ToString() == TxtIdProducto.Text)
                {
                    producto_existee = true;
                    break;
                }
            }

            // Si el producto no está en la lista
            if (!producto_existee)
            {
                decimal cantidad = TxtCantidad.Value; // Obtener la cantidad del producto
                decimal subtotal = cantidad * preciocompra; // Calcular el subtotal
                dgvdata.Rows.Add(new object[] {
                    TxtIdProducto.Text,
                    TxtProducto.Text,
                    preciocompra.ToString("0.00"), // Precio de compra
                    precioventa.ToString("0.00"), // Precio de venta
                    cantidad.ToString(), // Cantidad
                    subtotal.ToString("0.00") // Subtotal
                });
                CalcularTotal(); // Calcular el total de la compra
                limpiarProducto(); // Limpiar los campos del producto
                TxtCodProducto.Select(); // Establecer el foco en el campo de código de producto
            }
        }

        // Método para limpiar los campos del producto
        private void limpiarProducto()
        {
            TxtIdProducto.Text = "0";
            TxtCodProducto.Text = "";
            TxtCodProducto.BackColor = System.Drawing.Color.White;
            TxtProducto.Text = "";
            TxtPrecioCompra.Text = "";
            TxtPrecioVenta.Text = "0";
            TxtCantidad.Value = 1;
        }

        // Método para calcular el total de la compra
        private void CalcularTotal()
        {
            decimal total = 0;
            if (dgvdata.Rows.Count > 0) // Verificar si hay filas en el DataGridView
            {
                foreach (DataGridViewRow row in dgvdata.Rows)
                {
                    // Obtener el subtotal de cada producto y sumarlo al total
                    if (decimal.TryParse(row.Cells["SubTotal"].Value.ToString(), out decimal subtotal))
                    {
                        total += subtotal;
                    }
                }
                TxtPagarTotal.Text = total.ToString(); // Mostrar el total en el campo correspondiente
            }
        }

        // Evento que se dispara al pintar una celda del DataGridView
        private void dgvdata_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            // Verificar si la fila es válida y la celda es la de eliminar
            if (e.RowIndex < -1|| e.ColumnIndex == 6)
            {
                // Pintar el icono de eliminar en la celda correspondiente
                e.Paint(e.CellBounds, DataGridViewPaintParts.All);
                var w = Properties.Resources.delete24.Width;
                var h = Properties.Resources.delete24.Height;
                var x = e.CellBounds.Left + (e.CellBounds.Width - w) / 2;
                var y = e.CellBounds.Top + (e.CellBounds.Height - w) / 2;
                e.Graphics.DrawImage(Properties.Resources.delete24, new Rectangle(x, y, w, h));
                e.Handled = true;
            }
        }

        // Evento que se dispara al hacer clic en una celda del DataGridView
        private void dgvdata_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Verificar si se hizo clic en el botón de eliminar
            if (dgvdata.Columns[e.ColumnIndex].Name == "btnEliminar")
            {
                int indice = e.RowIndex;
                if (indice >= 0)
                {
                    dgvdata.Rows.RemoveAt(indice); // Eliminar la fila del DataGridView
                    CalcularTotal(); // Recalcular el total de la compra
                }
            }
        }

        // Evento que se dispara al escribir en el campo de precio de compra
        private void TxtPrecioCompra_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permitir solo dígitos y la coma (para los decimales)
            if (Char.IsDigit(e.KeyChar))
            {
                e.Handled = false;
            }
            else
            {
                if (TxtPrecioCompra.Text.Trim().Length == 0 && e.KeyChar.ToString() == ",")
                {
                    e.Handled = false;
                }
                else
                {
                    if (char.IsControl(e.KeyChar) || e.KeyChar.ToString() == ",")
                    {
                        e.Handled = false;
                    }
                    else
                    {
                        e.Handled = true;
                    }
                }
            }
        }

        // Evento que se dispara al escribir en el campo de precio de venta
        private void TxtPrecioVenta_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permitir solo dígitos y la coma (para los decimales)
            if (Char.IsDigit(e.KeyChar))
            {
                e.Handled = false;
            }
            else
            {
                if (TxtPrecioVenta.Text.Trim().Length == 0 && e.KeyChar.ToString() == ",")
                {
                    e.Handled = false;
                }
                else
                {
                    if (char.IsControl(e.KeyChar) || e.KeyChar.ToString() == ",")
                    {
                        e.Handled = false;
                    }
                    else
                    {
                        e.Handled = true;
                    }
                }
            }
        }

        // Evento que se dispara al hacer clic en el botón de registrar compra
        private void Btn_Registrar_Click(object sender, EventArgs e)
        {
            // Verificar si se ha seleccionado un proveedor
            if (Convert.ToInt32(TxtIdProveedor.Text) == 0)
            {
                MessageBox.Show("Debe seleccionar un proveedor", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }


            // Verificar si hay productos en la lista de compra
            if (dgvdata.Rows.Count == 0)
            {
                MessageBox.Show("Debe ingresar productos en la compra", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }


            // Crear una tabla para almacenar los detalles de la compra
            DataTable detalle_compra = new DataTable();
            detalle_compra.Columns.Add("IdProducto", typeof(int));
            detalle_compra.Columns.Add("PrecioCompra", typeof(decimal));
            detalle_compra.Columns.Add("PrecioVenta", typeof(decimal));
            detalle_compra.Columns.Add("Cantidad", typeof(int));
            detalle_compra.Columns.Add("MontoTotal", typeof(decimal));



            // Llenar la tabla con los detalles de la compra
            foreach (DataGridViewRow row in dgvdata.Rows)
            {
                detalle_compra.Rows.Add(
                    new object[]
                    {
                        Convert.ToInt32(row.Cells["IdProducto"].Value.ToString()),
                        Convert.ToDecimal(row.Cells["PrecioCompra"].Value.ToString()),
                        Convert.ToDecimal(row.Cells["PrecioVenta"].Value.ToString()),
                        Convert.ToInt32(row.Cells["Cantidad"].Value.ToString()),
                        Convert.ToDecimal(row.Cells["SubTotal"].Value.ToString())
                    });

            }

            // Obtener el correlativo para el número de documento
            int idcorrectalitvo = new CN_Compra().ObtenerCorrelativo();
            string numerodocumento = string.Format("{0:00000}", idcorrectalitvo);

            // Crear un objeto Compra con los datos de la compra
            Compra oCompra = new Compra()
            {

                oUsuario = new Usuario() { IdUsuario = _Usuario.IdUsuario },
                oProveder = new Proveedor() { IdProveedor = Convert.ToInt32(TxtIdProveedor.Text) },
                TipoDocumento = ((OptioncesCombo)CB_TipoDoc.SelectedItem).Texto,
                NumeroDocumento = numerodocumento,
                MontoTotal = Convert.ToDecimal(TxtPagarTotal.Text)

                
            };

            string mensaje = string.Empty;

            // Registrar la compra en la base de datos
            bool Respuesta = new CN_Compra().Registrar(oCompra, detalle_compra, out mensaje);
            if (Respuesta) // Si la compra se registró correctamente
            {
                // Mostrar el número de compra generado
                var result = MessageBox.Show("Numero de compra  generada:\n" + numerodocumento + "\n\n ¿Desea copiar al portapapeles ? ", "Mensaje", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                if (result == DialogResult.Yes) // Si el usuario desea copiar el número al portapapeles
                {
                    Clipboard.SetText(numerodocumento); // Copiar el número al portapapeles
                    TxtIdProveedor.Text = "0"; // Reiniciar el ID del proveedor
                    TxtDocProveedor.Text = ""; // Limpiar el campo de documento del proveedor
                    TextNombreDelProveedor.Text = ""; // Limpiar el campo de nombre del proveedor
                    dgvdata.Rows.Clear(); // Limpiar la lista de productos
                    CalcularTotal(); // Recalcular el total de la compra
                }
                else // Si el usuario no desea copiar el número al portapapeles
                {
                    MessageBox.Show(mensaje, "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Exclamation); // Mostrar un mensaje con la confirmación
                }



            
            }
           
        }
    }
}
