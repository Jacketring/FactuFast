using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CapPresentacion.Util;
using CapaEntidad;
using CapaNegocio;

namespace CapPresentacion
{
    public partial class frmUsuarios : Form
    {
        public frmUsuarios()
        {
            InitializeComponent();
        }

        private void frmUsuarios_Load(object sender, EventArgs e)
        {
            cboEstado.Items.Add(new OptioncesCombo() { Valor = 1, Texto = "Activo" });


            cboEstado.Items.Add(new OptioncesCombo() { Valor = 0, Texto = "Inactivo" });
            cboEstado.DisplayMember = "Texto";
            cboEstado.ValueMember = "Valor";
            cboEstado.SelectedIndex = 0;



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

            // AQUI SE MUESTRAN TODOS LOS USUARIOS 

            List<Rol> ListaRol = new CN_Rol().Listar();

            foreach (Rol item in ListaRol)
            {
                cboRol.Items.Add(new OptioncesCombo() { Valor = item.IdRol, Texto = item.Descripcion });
                cboRol.DisplayMember = "Texto";
                cboRol.ValueMember = "Valor";
                cboRol.SelectedIndex = 0;


            }




            List<Usuario> ListaUsuario = new CN_Usuario().Listar();

            foreach (Usuario item in ListaUsuario)
            {
                dgvdata.Rows.Add(new object[] {"",item.IdUsuario,item.Documento,item.NombreCompleto,item.Correo,item.Clave,
                item.oRol.IdRol,
                item.oRol.Descripcion,
                item.Estado == true ?1 : 0 ,
                item.Estado == true ? "Activo " : "Inactivo"
                });

            }



        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            string mensaje = string.Empty;

            Usuario objusuario = new Usuario()
            {
                IdUsuario = Convert.ToInt32(txtid.Text),
                Documento = txtDocumento.Text,
                NombreCompleto = txtNombreCompleto.Text,
                Correo = txtCorreo.Text,
                Clave = txtContraseña.Text,
                oRol = new Rol() { IdRol = Convert.ToInt32(((OptioncesCombo)cboRol.SelectedItem).Valor) },
                Estado = Convert.ToInt32(((OptioncesCombo)cboEstado.SelectedItem).Valor) == 1 ? true : false
            };


            if (objusuario.IdUsuario == 0)
            {
                int idusuariognerado = new CN_Usuario().Registrar(objusuario, out mensaje);

                if (idusuariognerado != 0)
                {


                    dgvdata.Rows.Add(new object[] {"",idusuariognerado,txtDocumento.Text,txtNombreCompleto.Text,txtCorreo.Text,txtContraseña.Text,((OptioncesCombo)cboRol.SelectedItem).Valor.ToString(),
                ((OptioncesCombo)cboRol.SelectedItem).Texto.ToString(),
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
                bool resultado = new CN_Usuario().Editar(objusuario, out mensaje);

                if (resultado)
                {
                    DataGridViewRow row = dgvdata.Rows[Convert.ToInt32(txtIndice.Text)];
                    row.Cells["Id"].Value = txtid.Text;
                    row.Cells["Documento"].Value = txtDocumento.Text;
                    row.Cells["NombreCompleto"].Value = txtNombreCompleto.Text;
                    row.Cells["Correo"].Value = txtCorreo.Text;
                    row.Cells["Clave"].Value = txtContraseña.Text;
                    row.Cells["IdRol"].Value = ((OptioncesCombo)cboRol.SelectedItem).Texto.ToString();
                    row.Cells["Rol"].Value = ((OptioncesCombo)cboEstado.SelectedItem).Valor.ToString();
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




        private void Limpiar()
        {
            txtIndice.Text = "-1 ";
            txtid.Text = "0";
            txtDocumento.Text = "";
            txtNombreCompleto.Text = "";
            txtCorreo.Text = "";
            txtContraseña.Text = "";
            txtConfirmarClave.Text = "";
            cboRol.SelectedIndex = 0;
            cboEstado.SelectedIndex = 0;



            txtDocumento.Select();
        }

        private void iconButton1_Click(object sender, EventArgs e)
        {
            txtBusqueda.Text = "";
            foreach (DataGridViewRow row in dgvdata.Rows)
            {
                row.Visible = true; 
            }
        }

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
                    txtContraseña.Text = dgvdata.Rows[indice].Cells["Clave"].Value.ToString();
                    txtConfirmarClave.Text = dgvdata.Rows[indice].Cells["Clave"].Value.ToString();
                    foreach (OptioncesCombo oc in cboRol.Items)
                    {
                        if (dgvdata.Rows[indice].Cells["IdRol"].Value != null && dgvdata.Rows[indice].Cells["IdRol"].Value != DBNull.Value)
                        {
                            if (int.TryParse(dgvdata.Rows[indice].Cells["IdRol"].Value.ToString(), out int idRol))
                            {
                                if (Convert.ToInt32(oc.Valor) == idRol)
                                {
                                    int indice_combo = cboRol.Items.IndexOf(oc);
                                    cboRol.SelectedIndex = indice_combo;
                                    break;
                                }
                            }
                        }
                    }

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

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (Convert.ToInt32(txtIndice.Text) != 0)

            {

                if (MessageBox.Show("¿Deseas eliminar el usuario", "Mensaje", MessageBoxButtons.YesNo, MessageBoxIcon.Question)== DialogResult.Yes)
                {
                    string mensaje = string.Empty;
                    Usuario objusuario = new Usuario()
                    {
                        IdUsuario = Convert.ToInt32(txtid.Text),
                    };

                    bool respuesta = new CN_Usuario().Eliminar(objusuario, out mensaje);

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

        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            string columnaFiltro  = ((OptioncesCombo)cboBusqueda.SelectedItem).Valor.ToString();
            if (dgvdata.Rows.Count > 0) 
            {
                foreach (DataGridViewRow row in dgvdata.Rows)
                {
                    if (row.Cells[columnaFiltro].Value.ToString().Trim().ToUpper().Contains(txtBusqueda.Text.Trim().ToUpper()))
                    {
                        row.Visible = true; 
                    }
                    else { 
                        row.Visible = false; 
                    }   
                }
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
      
        private void BtnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }
    }
}
