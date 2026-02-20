using CapaEntidad; // Importa el espacio de nombres CapaEntidad donde se encuentra la clase Proveedor
using CapaNegocio; // Importa el espacio de nombres CapaNegocio donde se encuentra la lógica de negocio para los proveedores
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
    public partial class md_Proveedor : Form
    {
        public Proveedor _Proveedor { get; set; } // Propiedad para almacenar el proveedor seleccionado

        public md_Proveedor()
        {
            InitializeComponent();
        }

        private void md_Proveedor_Load(object sender, EventArgs e)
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

            // Cargar proveedores en el DataGridView
            List<Proveedor> Lista = new CN_Proveedor().Listar();
            foreach (Proveedor item in Lista)
            {
                // Agregar una fila al DataGridView por cada proveedor
                dgvdata.Rows.Add(new object[] { item.IdProveedor, item.Documento, item.RazonSocial });
            }
        }

        private void dgvdata_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            int IRow = e.RowIndex;
            int IColum = e.ColumnIndex;

            if (IRow >= 0 && IColum > 0)
            {
                // Crear un objeto Proveedor con los datos de la fila seleccionada
                _Proveedor = new Proveedor()
                {
                    IdProveedor = Convert.ToInt32(dgvdata.Rows[IRow].Cells["Id"].Value.ToString()),
                    Documento = dgvdata.Rows[IRow].Cells["Documento"].Value.ToString(),
                    RazonSocial = dgvdata.Rows[IRow].Cells["RazonSocial"].Value.ToString()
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
