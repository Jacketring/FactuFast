using CapaEntidad; // Importa el espacio de nombres CapaEntidad donde se encuentra la clase Producto
using CapaNegocio; // Importa el espacio de nombres CapaNegocio donde se encuentra la lógica de negocio para los productos
using CapPresentacion.Util; // Importa el espacio de nombres CapPresentacion.Util donde se encuentran las utilidades de presentación
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CapPresentacion.Modales
{
    public partial class md_producto : Form
    {
        public Producto _Producto { get; set; } // Propiedad para almacenar el producto seleccionado

        public md_producto()
        {
            InitializeComponent();
        }

        private void md_producto_Load(object sender, EventArgs e)
        {
            // Agregar opciones de búsqueda en cboBusqueda
            foreach (DataGridViewColumn columna in dgvdata.Columns)
            {
                // Agregar solo las columnas visibles al ComboBox de búsqueda
                if (columna.Visible == true)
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
                // Agregar una fila al DataGridView por cada producto
                dgvdata.Rows.Add(new object[] {
                    item.IdProducto, item.Codigo, item.Nombre,
                    item.oCategoria.Descripcion,
                    item.Stock, item.PrecioCompra, item.PrecioVenta
                });
            }
        }

        // Manejar doble clic en una celda del DataGridView para seleccionar un producto
        private void dgvdata_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            int iRow = e.RowIndex;
            int iCol = e.ColumnIndex;

            if (iRow >= 0 && iCol >= 0)
            {
                // Crear un objeto Producto con los datos de la fila seleccionada
                _Producto = new Producto()
                {
                    IdProducto = Convert.ToInt32(dgvdata.Rows[iRow].Cells["Id"].Value.ToString()),
                    Codigo = dgvdata.Rows[iRow].Cells["Codigo"].Value.ToString(),
                    Nombre = dgvdata.Rows[iRow].Cells["Nombre"].Value.ToString(),
                    Stock = Convert.ToInt32(dgvdata.Rows[iRow].Cells["Stock"].Value.ToString()), // Corregir tipo de dato a int
                    PrecioCompra = Convert.ToDecimal(dgvdata.Rows[iRow].Cells["PrecioCompra"].Value.ToString()), // Corregir tipo de dato a decimal
                    PrecioVenta = Convert.ToDecimal(dgvdata.Rows[iRow].Cells["PrecioVenta"].Value.ToString()) // Corregir tipo de dato a decimal
                };
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        // Manejar clic en el botón de búsqueda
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

        // Manejar clic en el botón de limpiar el buscador
        private void btnLimpiarBuscador_Click(object sender, EventArgs e)
        {
            txtBusqueda.Text = "";
            foreach (DataGridViewRow row in dgvdata.Rows)
            {
                row.Visible = true;
            }
        }
    }
}
