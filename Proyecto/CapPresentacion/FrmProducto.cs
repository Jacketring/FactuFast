using CapaEntidad; // Importa el espacio de nombres para acceder a las entidades
using CapaNegocio; // Importa el espacio de nombres para acceder a la lógica de negocio
using CapPresentacion.Util; // Importa el espacio de nombres para utilidades de presentación
using ClosedXML.Excel; // Importa el espacio de nombres para trabajar con archivos Excel
using System; // Importa el espacio de nombres System para tipos básicos y primitivos
using System.Collections.Generic; // Importa el espacio de nombres para trabajar con colecciones genéricas
using System.ComponentModel; // Importa el espacio de nombres para componentes y modelos visuales
using System.Data; // Importa el espacio de nombres para trabajar con datos
using System.Drawing; // Importa el espacio de nombres para funcionalidades de dibujo y gráficos
using System.Linq; // Importa el espacio de nombres para consultas LINQ
using System.Text; // Importa el espacio de nombres para manipulación de cadenas y texto
using System.Threading.Tasks; // Importa el espacio de nombres para trabajar con tareas asincrónicas
using System.Windows.Forms; // Importa el espacio de nombres para aplicaciones de Windows Forms

namespace CapPresentacion // Espacio de nombres del formulario
{
    public partial class FrmProducto : Form // Clase del formulario
    {
        public FrmProducto() // Constructor de la clase
        {
            InitializeComponent(); // Inicializa los componentes del formulario
        }

        // Método que se ejecuta cuando se carga el formulario
        private void FrmProducto_Load(object sender, EventArgs e)
        {
            // Inicialización de cboEstado con opciones de activo e inactivo
            cboEstado.Items.Add(new OptioncesCombo() { Valor = 1, Texto = "Activo" });
            cboEstado.Items.Add(new OptioncesCombo() { Valor = 0, Texto = "Inactivo" });
            cboEstado.DisplayMember = "Texto";
            cboEstado.ValueMember = "Valor";
            cboEstado.SelectedIndex = 0;

            // Carga de categorías en cboCategoria
            List<Categoria> ListaCategorias = new CN_Categoria().Listar();
            foreach (Categoria item in ListaCategorias)
            {
                cboCategoria.Items.Add(new OptioncesCombo() { Valor = item.IdCategoria, Texto = item.Descripcion });
            }
            cboCategoria.DisplayMember = "Texto";
            cboCategoria.ValueMember = "Valor";
            cboCategoria.SelectedIndex = 0;

            // Agregar opciones de búsqueda en cboBusqueda basado en las columnas del DataGridView
            foreach (DataGridViewColumn columna in dgvdata.Columns)
            {
                if (columna.Visible && columna.Name != "btnSeleccionar")
                {
                    cboBusqueda.Items.Add(new OptioncesCombo() { Valor = columna.Name, Texto = columna.HeaderText });
                }
            }
            cboBusqueda.DisplayMember = "Texto";
            cboBusqueda.ValueMember = "Valor";
            cboBusqueda.SelectedIndex = 0;

            // Cargar productos en el DataGridView
            List<Producto> Lista = new CN_Producto().Listar();
            foreach (Producto item in Lista)
            {
                dgvdata.Rows.Add(new object[] {
                    "", item.IdProducto, item.Codigo, item.Nombre, item.Descripcion,
                    item.oCategoria.IdCategoria, item.oCategoria.Descripcion,
                    item.Stock, item.PrecioCompra, item.PrecioVenta,
                    item.Estado ? 1 : 0, item.Estado ? "Activo" : "Inactivo"
                });
            }
        }

        // Método que se ejecuta al hacer clic en el botón "Guardar" para guardar o editar un producto
        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            // Crea un objeto Producto con los datos ingresados en el formulario
            Producto obj = new Producto()
            {
                IdProducto = Convert.ToInt32(txtid.Text),
                Codigo = txtCodigo.Text,
                Nombre = txtNombre.Text,
                Descripcion = txtDescripcion.Text,
                oCategoria = new Categoria() { IdCategoria = Convert.ToInt32(((OptioncesCombo)cboCategoria.SelectedItem).Valor) },
                Estado = Convert.ToInt32(((OptioncesCombo)cboEstado.SelectedItem).Valor) == 1 ? true : false
            };

            // Verifica si es una edición o un registro nuevo
            if (obj.IdProducto == 0)
            {
                // Realiza el registro del producto y muestra los datos en el DataGridView
                string mensaje = string.Empty;
                int idgenerado = new CN_Producto().Registrar(obj, out mensaje);
                if (idgenerado != 0)
                {
                    dgvdata.Rows.Add(new object[] {
                        "", idgenerado, txtCodigo.Text, txtNombre.Text, txtDescripcion.Text,
                        ((OptioncesCombo)cboCategoria.SelectedItem).Valor.ToString(),
                        ((OptioncesCombo)cboCategoria.SelectedItem).Texto.ToString(),
                        "0", "0.00", "0.00",
                        ((OptioncesCombo)cboEstado.SelectedItem).Valor.ToString(),
                        ((OptioncesCombo)cboEstado.SelectedItem).Texto.ToString()
                    });
                    Limpiar();
                }
                else
                {
                    MessageBox.Show(mensaje);
                }
            }
            else
            {
                // Realiza la edición del producto y actualiza los datos en el DataGridView
                string mensaje = string.Empty;
                bool resultado = new CN_Producto().Editar(obj, out mensaje);
                if (resultado)
                {
                    DataGridViewRow row = dgvdata.Rows[Convert.ToInt32(txtIndice.Text)];
                    row.Cells["Id"].Value = txtid.Text;
                    row.Cells["Codigo"].Value = txtCodigo.Text;
                    row.Cells["Nombre"].Value = txtNombre.Text;
                    row.Cells["Descripcion"].Value = txtDescripcion.Text;
                    row.Cells["IdCategoria"].Value = ((OptioncesCombo)cboCategoria.SelectedItem).Valor.ToString();
                    row.Cells["Categoria"].Value = ((OptioncesCombo)cboCategoria.SelectedItem).Texto.ToString();
                    row.Cells["EstadoValor"].Value = ((OptioncesCombo)cboEstado.SelectedItem).Texto.ToString();
                    row.Cells["Estado"].Value = ((OptioncesCombo)cboEstado.SelectedItem).Texto.ToString();
                    Limpiar();
                }
                else
                {
                    MessageBox.Show(mensaje);
                }
            }
        }

        // Método para limpiar los campos del formulario
        private void Limpiar()
        {
            txtIndice.Text = "-1";
            txtid.Text = "0";
            txtCodigo.Text = "";
            txtNombre.Text = "";
            txtDescripcion.Text = "";
            cboCategoria.SelectedIndex = 0;
            cboEstado.SelectedIndex = 0;
            txtCodigo.Select();
        }

        // Método que se ejecuta al hacer clic en el botón de eliminar un producto
        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (Convert.ToInt32(txtIndice.Text) != 0)
            {
                // Confirma la eliminación del producto
                if (MessageBox.Show("¿Deseas eliminar el producto?", "Mensaje", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    string mensaje = string.Empty;
                    Producto obj = new Producto()
                    {
                        IdProducto = Convert.ToInt32(txtid.Text),
                    };

                    // Elimina el producto y actualiza el DataGridView
                    bool respuesta = new CN_Producto().Eliminar(obj, out mensaje);
                    if (respuesta)
                    {
                        dgvdata.Rows.RemoveAt(Convert.ToInt32(txtIndice.Text));
                        Limpiar();
                    }
                    else
                    {
                        if (MessageBox.Show(mensaje, "Mensaje", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes) ;
                    }
                }
            }
        }

        // Método que se ejecuta al hacer clic en el botón de búsqueda
        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            string columnaFiltro = ((OptioncesCombo)cboBusqueda.SelectedItem).Valor.ToString();
            if (dgvdata.Rows.Count > 0)
            {
                foreach (DataGridViewRow row in dgvdata.Rows)
                {
                    if (row.Cells[columnaFiltro].Value.ToString().Trim().ToUpper().Contains(txtBusqueda.Text.Trim().ToUpper()))
                    {
                        row.Visible = true;
                    }
                    else
                    {
                        row.Visible = false;
                    }
                }
            }
        }

        // Método que se ejecuta al hacer clic en el botón de limpiar el campo de búsqueda
        private void btnLimpiarBuscador_Click(object sender, EventArgs e)
        {
            txtBusqueda.Text = "";
            foreach (DataGridViewRow row in dgvdata.Rows)
            {
                row.Visible = true;
            }
        }

        // Método que se ejecuta al hacer clic en el botón de exportar a Excel
        private void BtnExe_Click(object sender, EventArgs e)
        {
            if (dgvdata.Rows.Count < 1)
            {
                MessageBox.Show("No hay datos para exportar", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else
            {
                // Crea un DataTable y agrega las columnas visibles del DataGridView
                DataTable dt = new DataTable();
                foreach (DataGridViewColumn columna in dgvdata.Columns)
                {
                    if (columna.HeaderText != "" && columna.Visible)
                    {
                        dt.Columns.Add(columna.HeaderText, typeof(string));
                    }
                }

                // Agrega las filas del DataGridView al DataTable
                foreach (DataGridViewRow row in dgvdata.Rows)
                {
                    if (row.Visible)
                    {
                        dt.Rows.Add(new object[]
                        {
                            row.Cells[2].Value.ToString(),
                            row.Cells[3].Value.ToString(),
                            row.Cells[4].Value.ToString(),
                            row.Cells[6].Value.ToString(),
                            row.Cells[7].Value.ToString(),
                            row.Cells[8].Value.ToString(),
                            row.Cells[9].Value.ToString(),
                            row.Cells[11].Value.ToString(),
                        });
                    }
                }

                // Guarda el DataTable como un archivo Excel
                SaveFileDialog saveFile = new SaveFileDialog();
                saveFile.FileName = string.Format("Reporte producto_{0}.xlsx", DateTime.Now.ToString("ddMMyyyyHHmmss"));
                saveFile.Filter = "Excel Files | *.xlsx";

                if (saveFile.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        XLWorkbook wb = new XLWorkbook();
                        var hoja = wb.Worksheets.Add(dt, "Informe");
                        hoja.ColumnsUsed().AdjustToContents();
                        wb.SaveAs(saveFile.FileName);
                        MessageBox.Show("Reporte Generado", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch
                    {
                        MessageBox.Show("Error generado reporte", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    }
                }
            }
        }

        // Método que se ejecuta cuando se pinta una celda del DataGridView
        private void dgvdata_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            if (e.ColumnIndex == 0)
            {
                e.Paint(e.CellBounds, DataGridViewPaintParts.All);
                var w = Properties.Resources.Check.Width;
                var h = Properties.Resources.Check.Height;
                var x = e.CellBounds.Left + (e.CellBounds.Width - w) / 2;
                var y = e.CellBounds.Top + (e.CellBounds.Height - h) / 2;
                e.Graphics.DrawImage(Properties.Resources.Check, new Rectangle(x, y, w, h));
                e.Handled = true;
            }
        }

        // Método que se ejecuta al hacer clic en una celda del DataGridView
        private void dgvdata_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvdata.Columns[e.ColumnIndex].Name == "btnSeleccionar")
            {
                int indice = e.RowIndex;
                txtIndice.Text = indice.ToString();
                txtid.Text = dgvdata.Rows[indice].Cells["Id"].Value?.ToString();
                txtCodigo.Text = dgvdata.Rows[indice].Cells["Codigo"].Value?.ToString();
                txtNombre.Text = dgvdata.Rows[indice].Cells["Nombre"].Value?.ToString();
                txtDescripcion.Text = dgvdata.Rows[indice].Cells["Descripcion"].Value?.ToString();

                // Selección de la categoría
                string idCategoria = dgvdata.Rows[indice].Cells["IdCategoria"].Value?.ToString();
                if (!string.IsNullOrEmpty(idCategoria))
                {
                    foreach (OptioncesCombo oc in cboCategoria.Items)
                    {
                        if (oc.Valor.ToString() == idCategoria)
                        {
                            cboCategoria.SelectedItem = oc;
                            break;
                        }
                    }
                }

                // Selección del estado
                string estadoValor = dgvdata.Rows[indice].Cells["EstadoValor"].Value?.ToString();
                if (!string.IsNullOrEmpty(estadoValor))
                {
                    foreach (OptioncesCombo oc in cboEstado.Items)
                    {
                        if (oc.Valor.ToString() == estadoValor)
                        {
                            cboEstado.SelectedItem = oc;
                            break;
                        }
                    }
                }
            }
        }
      
        private void BtnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }
    }
}
