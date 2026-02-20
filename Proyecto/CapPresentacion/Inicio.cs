using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CapaEntidad;
using CapaNegocio;
using FontAwesome.Sharp;


namespace CapPresentacion
{
    public partial class Inicio : Form
    {
        private static Usuario UsuarioActual;
        private static IconMenuItem MenuActivo = null;
        private static Form FormularioActivo = null; 
        public Inicio(Usuario objusuario)
        {

            UsuarioActual = objusuario;
            InitializeComponent();
        }

        private void Inicio_Load(object sender, EventArgs e)
        {
            List<Permisos> ListaPermisos = new CN_Permisos().Listar(UsuarioActual.IdUsuario);
                

            foreach(IconMenuItem iconmenu in menu.Items  )
            {
                bool encontrado = ListaPermisos.Any(m => m.NombreMenu == iconmenu.Name);

                if (encontrado == false)
                {
                    iconmenu.Visible = false ;
                }
            }


            lblUsuario.Text = UsuarioActual.NombreCompleto;

        }

        private void MenuUsuario_Click (object sender, EventArgs e) 
        {
            AbrirFormulario((IconMenuItem)sender, new frmUsuarios());
        }

        private void AbrirFormulario(IconMenuItem menu,Form formulario )
        {
            if (MenuActivo != null)
            {
                MenuActivo.BackColor = Color.White;
            }

            menu.BackColor = Color.Silver;

            MenuActivo= menu;


            if (FormularioActivo != null )
            {
                FormularioActivo.Close();
            }

            FormularioActivo = formulario;
            formulario.TopLevel = false;
            formulario.FormBorderStyle = FormBorderStyle.None;  
            formulario.Dock = DockStyle.Fill;   
            formulario.BackColor = Color.DarkCyan;
            contenedor.Controls.Add( formulario );
            formulario.Show();


        }
        private void categoriaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario(MenuMantenedor, new FrmCategoria());

        }
        private void productoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario(MenuMantenedor, new FrmProducto());

        }
        private void SubmenuRegistro_Click(object sender, EventArgs e)
        {
            AbrirFormulario(MenuVentas, new FrmVenta(UsuarioActual));

        }
        private void VerDetallesSub_Click(object sender, EventArgs e)
        {
            AbrirFormulario(MenuVentas, new FrmVerDetallesVenta());

        }
        private void RegistrarCompraMenu_Click(object sender, EventArgs e)
        {
            AbrirFormulario(MenuCompra, new FrmCompras(UsuarioActual));

        }
        private void Ver_detalle_compra_Click(object sender, EventArgs e)
        {
            AbrirFormulario(MenuCompra, new FrmDetallesCompra());

        }
        private void MenuCLiente_Click(object sender, EventArgs e)
        {
            AbrirFormulario((IconMenuItem)sender, new FrmClientes());

        }
        private void MenuProovedores_Click(object sender, EventArgs e)
        {
            AbrirFormulario((IconMenuItem)sender, new FrmProveedores());

        }
     

        private void MenuMantenedor_Click(object sender, EventArgs e)
        {

        }

        private void menu_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void MenuCompra_Click(object sender, EventArgs e)
        {

        }

        private void contenedor_Paint(object sender, PaintEventArgs e)
        {

        }

        private void SubMenuNegocio_Click(object sender, EventArgs e)
        {
            AbrirFormulario(MenuMantenedor, new FRM_Negocio());

        }

        private void submenureportecompras_Click(object sender, EventArgs e)
        {
            AbrirFormulario(MenuReportes, new Frm_Reporte_Compras());
        }

        private void submenureporteventas_Click(object sender, EventArgs e)
        {
            AbrirFormulario(MenuReportes, new Frm_Reporte_Venta());

        }
    }

    }

