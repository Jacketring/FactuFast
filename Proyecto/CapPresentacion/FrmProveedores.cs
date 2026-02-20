using CapaEntidad; // Importa el espacio de nombres para acceder a las entidades
using CapaNegocio; // Importa el espacio de nombres para acceder a la lógica de negocio
using CapPresentacion.Util; // Importa el espacio de nombres para utilidades de presentación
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
    public partial class FrmProveedores : Form // Clase del formulario
    {
        public FrmProveedores() // Constructor de la clase
        {
            InitializeComponent(); // Inicializa los componentes del formulario
        }

        // Método que se ejecuta cuando se carga el formulario
        private void FrmProveedores_Load(object sender, EventArgs e)
        {
            // Agrega opciones de estado (Activo/Inactivo) al ComboBox cboEstado
            cboEstado.Items.Add(new OptioncesCombo() { Valor = 1, Texto = "Activo" });
            cboEstado.Items.Add(new OptioncesCombo() { Valor = 0, Texto = "Inactivo" });
            cboEstado.DisplayMember = "Texto";
            cboEstado.ValueMember = "Valor";
            cboEstado.SelectedIndex = 0;

            // Agrega opciones de búsqueda al ComboBox cboBusqueda basado en las columnas del DataGridView
            foreach (DataGridViewColumn columna in dgvdata.Columns)
            {
                if (columna.Visible == true && columna.Name != "btnSeleccionar")
                {
                    cboBusqueda.Items.Add(new OptioncesCombo() { Valor = columna.Name, Texto = columna.HeaderText });
                }
            }

            cboBusqueda.DisplayMember = "Texto";
            cboBusqueda.ValueMember = "Valor";
            cboBusqueda.SelectedIndex = 0;

            // Muestra todos los proveedores en el DataGridView
            List<Proveedor> Lista = new CN_Proveedor().Listar();
            foreach (Proveedor item in Lista)
            {
                dgvdata.Rows.Add(new object[] {"",item.IdProveedor,item.Documento,item.RazonSocial,item.Correo,item.Telefono,
                item.Estado == true ?1 : 0 ,
                item.Estado == true ? "Activo " : "Inactivo"
                });
            }
        }

        // Método que se ejecuta al hacer clic en el botón "Guardar" para guardar o editar un proveedor
        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            // Crea un objeto Proveedor con los datos ingresados en el formulario
            Proveedor obj = new Proveedor()
            {
                IdProveedor = Convert.ToInt32(txtid.Text),
                Documento = txtDocumento.Text,
                RazonSocial = txtRazonSocial.Text,
                Correo = txtCorreo.Text,
                Telefono = txtTelefono.Text,
                Estado = Convert.ToInt32(((OptioncesCombo)cboEstado.SelectedItem).Valor) == 1 ? true : false
            };

            // Verifica si es un nuevo proveedor o una edición
            if (obj.IdProveedor == 0)
            {
                // Registra el proveedor y muestra los datos en el DataGridView
                string mensaje = string.Empty;
                int idProveedorgnerado = new CN_Proveedor().Registrar(obj, out mensaje);
                if (idProveedorgnerado != 0)
                {
                    dgvdata.Rows.Add(new object[] {"",idProveedorgnerado,txtDocumento.Text,txtRazonSocial.Text,txtCorreo.Text,txtTelefono.Text,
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
                // Edita el proveedor y actualiza los datos en el DataGridView
                string mensaje = string.Empty;
                bool resultado = new CN_Proveedor().Editar(obj, out mensaje);
                if (resultado)
                {
                    DataGridViewRow row = dgvdata.Rows[Convert.ToInt32(txtIndice.Text)];
                    row.Cells["Id"].Value = txtid.Text;
                    row.Cells["Documento"].Value = txtDocumento.Text;
                    row.Cells["RazonSocial"].Value = txtRazonSocial.Text;
                    row.Cells["Correo"].Value = txtCorreo.Text;
                    row.Cells["Telefono"].Value = txtTelefono.Text;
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
            txtIndice.Text = "-1 ";
            txtid.Text = "0";
            txtDocumento.Text = "";
            txtRazonSocial.Text = "";
            txtCorreo.Text = "";
            txtTelefono.Text = "";
            cboEstado.SelectedIndex = 0;
            txtDocumento.Select();
        }

        // Método que se ejecuta al hacer clic en una celda del DataGridView
        private void dgvdata_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvdata.Columns[e.ColumnIndex].Name == "btnSeleccionar")
            {
                int indice = e.RowIndex;
                if (indice >= 0)
                {
                    txtIndice.Text = indice.ToString();
                    txtid.Text = dgvdata.Rows[indice].Cells["Id"].Value.ToString();
                    txtDocumento.Text = dgvdata.Rows[indice].Cells["Documento"].Value.ToString();
                    txtRazonSocial.Text = dgvdata.Rows[indice].Cells["RazonSocial"].Value.ToString();
                    txtCorreo.Text = dgvdata.Rows[indice].Cells["Correo"].Value.ToString();
                    txtTelefono.Text = dgvdata.Rows[indice].Cells["Telefono"].Value.ToString();

                    // Selección del estado
                    foreach (OptioncesCombo oc in cboEstado.Items)
                    {
                        if (dgvdata.Rows[indice].Cells["EstadoValor"].Value != null && dgvdata.Rows[indice].Cells["EstadoValor"].Value != DBNull.Value)
                        {
                            if (int.TryParse(dgvdata.Rows[indice].Cells["EstadoValor"].Value.ToString(), out int estadoValor))
                            {
                                if (Convert.ToInt32(oc.Valor) == estadoValor)
                                {
                                    int indice_combo = cboEstado.Items.IndexOf(oc);
                                    cboEstado.SelectedIndex = indice_combo;
                                    break;
                                }
                            }
                        }
                    }
                }
            }
        }

        // Método que se ejecuta al hacer clic en el botón "Eliminar" para eliminar un proveedor
        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (Convert.ToInt32(txtIndice.Text) != 0)
            {
                if (MessageBox.Show("¿Deseas eliminar el Proveedor", "Mensaje", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    string mensaje = string.Empty;
                    Proveedor obj = new Proveedor()
                    {
                        IdProveedor = Convert.ToInt32(txtid.Text),
                    };
                    bool respuesta = new CN_Proveedor().Eliminar(obj, out mensaje);
                    if (respuesta)
                    {
                        dgvdata.Rows.RemoveAt(Convert.ToInt32(txtIndice.Text));
                    }
                    else
                    {
                        if (MessageBox.Show(mensaje, "Mensaje", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes) ;
                    }
                }
            }
        }

        // Método que se ejecuta al hacer clic en el botón "Buscar" para realizar una búsqueda en el DataGridView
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

        // Método que se ejecuta al hacer clic en el botón "Limpiar" para limpiar el campo de búsqueda
        private void BtnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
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
                var y = e.CellBounds.Top + (e.CellBounds.Height - w) / 2;
                e.Graphics.DrawImage(Properties.Resources.Check, new Rectangle(x, y, w, h));
                e.Handled = true;
            }
        }
    }
}
