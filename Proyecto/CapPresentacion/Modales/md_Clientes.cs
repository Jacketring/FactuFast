using CapaEntidad; // Importa el espacio de nombres CapaEntidad donde se encuentra la clase Cliente
using CapaNegocio; // Importa el espacio de nombres CapaNegocio donde se encuentra la lógica de negocio para los clientes
using CapPresentacion.Util; // Importa el espacio de nombres CapPresentacion.Util donde se encuentran las utilidades de presentación
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace CapPresentacion.Modales
{
    public partial class Form1 : Form
    {
        public Cliente _Cliente { get; set; } // Propiedad para almacenar el cliente seleccionado

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Cargar opciones de búsqueda en el ComboBox
            foreach (DataGridViewColumn columna in dgvdata.Columns)
            {
                cboBusqueda.Items.Add(new OptioncesCombo() { Valor = columna.Name, Texto = columna.HeaderText });
            }

            cboBusqueda.DisplayMember = "Texto";
            cboBusqueda.ValueMember = "Value";
            cboBusqueda.SelectedIndex = 0;

            // Obtener lista de clientes y agregarlos al DataGridView
            List<Cliente> lista = new CN_Cliente().Listar();
            foreach (Cliente item in lista)
            {
                if (item.Estado)
                {
                    dgvdata.Rows.Add(new object[] { item.Documento, item.NombreCompleto });
                }
            }
        }

        // Manejar doble clic en una celda del DataGridView para seleccionar un cliente
        private void dgvdata_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            int iRow = e.RowIndex;
            int iCol = e.ColumnIndex;

            if (iRow >= 0 && iCol >= 0)
            {
                // Crear un objeto Cliente con los datos de la fila seleccionada
                _Cliente = new Cliente()
                {
                    Documento = dgvdata.Rows[iRow].Cells["Documento"].Value.ToString(),
                    NombreCompleto = dgvdata.Rows[iRow].Cells["NombreCompleto"].Value.ToString()
                };

                // Asignar el nombre completo del cliente al cuadro de texto
                txtBusqueda.Text = _Cliente.NombreCompleto;

                // Establecer el resultado del formulario como OK y cerrarlo
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        // Manejar clic en el botón de búsqueda
        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            // Obtener el nombre de la columna seleccionada para filtrar
            string columnaFiltro = ((OptioncesCombo)cboBusqueda.SelectedItem).Valor.ToString();

            // Filtrar filas del DataGridView según el texto de búsqueda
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
            // Limpiar el cuadro de texto de búsqueda y mostrar todas las filas del DataGridView
            txtBusqueda.Text = "";
            foreach (DataGridViewRow row in dgvdata.Rows)
            {
                row.Visible = true;
            }
        }

        // Otros manejadores de eventos que no tienen funcionalidad en este momento
        private void txtBusqueda_TextChanged(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }
    }
}
