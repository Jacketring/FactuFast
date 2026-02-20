using CapaEntidad; // Importa el espacio de nombres CapaEntidad donde se encuentra la clase Cliente
using CapaNegocio; // Importa el espacio de nombres CapaNegocio donde se encuentra la lógica de negocio para los clientes
using CapPresentacion.Util; // Importa el espacio de nombres CapPresentacion.Util donde se encuentra la clase OptioncesCombo
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CapPresentacion
{
    public partial class FrmClientes : Form
    {
        public FrmClientes()
        {
            InitializeComponent();
        }

        // Método llamado al cargar el formulario
        private void FrmClientes_Load(object sender, EventArgs e)
        {
            // Agregar opciones de estado en cboEstado
            cboEstado.Items.Add(new OptioncesCombo() { Valor = 1, Texto = "Activo" });
            cboEstado.Items.Add(new OptioncesCombo() { Valor = 0, Texto = "Inactivo" });
            cboEstado.DisplayMember = "Texto";
            cboEstado.ValueMember = "Valor";
            cboEstado.SelectedIndex = 0;

            // Agregar opciones de búsqueda en cboBusqueda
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

            // Cargar todos los clientes en el DataGridView
            List<Cliente> Lista = new CN_Cliente().Listar();
            foreach (Cliente item in Lista)
            {
                dgvdata.Rows.Add(new object[] {
                    "",
                    item.IdCliente,
                    item.Documento,
                    item.NombreCompleto,
                    item.Correo,
                    item.Telefono,
                    item.Estado == true ? 1 : 0,
                    item.Estado == true ? "Activo" : "Inactivo"
                });
            }
        }

        // Método llamado al hacer clic en el botón "Guardar"
        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            string mensaje = string.Empty;

            Cliente obj = new Cliente()
            {
                IdCliente = Convert.ToInt32(txtid.Text),
                Documento = txtDocumento.Text,
                NombreCompleto = txtNombreCompleto.Text,
                Correo = txtCorreo.Text,
                Telefono = txtTelefono.Text,
                Estado = Convert.ToInt32(((OptioncesCombo)cboEstado.SelectedItem).Valor) == 1 ? true : false
            };


            if (obj.IdCliente == 0)
            {
                int idClienteGenerado = new CN_Cliente().Registrar(obj, out mensaje);

                if (idClienteGenerado != 0)
                {
                    dgvdata.Rows.Add(new object[] {
                        "",
                        idClienteGenerado,
                        txtDocumento.Text,
                        txtNombreCompleto.Text,
                        txtCorreo.Text,
                        txtTelefono.Text,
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
                bool resultado = new CN_Cliente().Editar(obj, out mensaje);

                if (resultado)
                {
                    DataGridViewRow row = dgvdata.Rows[Convert.ToInt32(txtIndice.Text)];
                    row.Cells["Id"].Value = txtid.Text;
                    row.Cells["Documento"].Value = txtDocumento.Text;
                    row.Cells["NombreCompleto"].Value = txtNombreCompleto.Text;
                    row.Cells["Correo"].Value = txtCorreo.Text;
                    row.Cells["Telefono"].Value = txtTelefono.Text;
                    row.Cells["Estado"].Value = ((OptioncesCombo)cboEstado.SelectedItem).Texto.ToString();

                    Limpiar();
                }
                else
                {
                    MessageBox.Show(mensaje);
                }
            }
        }

        // Método para limpiar los campos
        private void Limpiar()
        {
            txtIndice.Text = "-1 ";
            txtid.Text = "0";
            txtDocumento.Text = "";
            txtNombreCompleto.Text = "";
            txtCorreo.Text = "";
            txtTelefono.Text = "";
            cboEstado.SelectedIndex = 0;

            txtDocumento.Select();
        }

        // Método llamado al pintar una celda del DataGridView
        private void dgvdata_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            // Pintar la primera celda con un ícono de check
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

        // Método llamado al hacer clic en una celda del DataGridView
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
                    txtNombreCompleto.Text = dgvdata.Rows[indice].Cells["NombreCompleto"].Value.ToString();
                    txtCorreo.Text = dgvdata.Rows[indice].Cells["Correo"].Value.ToString();
                    txtTelefono.Text = dgvdata.Rows[indice].Cells["Telefono"].Value.ToString();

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

        // Método llamado al hacer clic en el botón "Eliminar"
        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (Convert.ToInt32(txtIndice.Text) != 0)
            {
                if (MessageBox.Show("¿Deseas eliminar el Cliente?", "Mensaje", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    string mensaje = string.Empty;
                    Cliente obj = new Cliente()
                    {
                        IdCliente = Convert.ToInt32(txtid.Text),
                    };

                    bool respuesta = new CN_Cliente().Eliminar(obj, out mensaje);

                    if (respuesta)
                    {
                        dgvdata.Rows.RemoveAt(Convert.ToInt32(txtIndice.Text));
                        Limpiar(); // Limpia los campos después de eliminar
                    }
                    else
                    {
                        if (MessageBox.Show(mensaje, "Mensaje", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes) ;
                    }
                }
            }
        }

        // Método llamado al hacer clic en el botón "Buscar"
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

        // Método llamado al hacer clic en el botón "Limpiar buscador"
        private void btnLimpiarBuscador_Click(object sender, EventArgs e)
        {
            txtBusqueda.Text = "";
            foreach (DataGridViewRow row in dgvdata.Rows)
            {
                row.Visible = true;
            }
        }

        // Método llamado al hacer clic en el botón "Limpiar"
        private void BtnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }
    }
}
