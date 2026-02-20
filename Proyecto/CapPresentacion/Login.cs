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

namespace CapPresentacion
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void iconPictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void cancelarbutton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void IngresarButton_Click(object sender, EventArgs e)
        {

            List<Usuario> TEST = new CN_Usuario().Listar();

            Usuario ousuario = new CN_Usuario().Listar().Where(u => u.Documento == IntroducirDoc.Text && u.Clave == IntroducirContraseña.Text).FirstOrDefault();


            if(ousuario != null)
            {

                Inicio form = new Inicio(ousuario);
                form.Show();
                this.Hide();

                form.FormClosing += frm_closing;

            }

            else
            {
                MessageBox.Show("No se encontro el usuario","Mensaje",MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
            }



        }

        private  void frm_closing(object sender,FormClosingEventArgs e)
        {
            IntroducirDoc.Text = "";
            IntroducirContraseña.Text = "";
            this.Show();
        }

        private void IntroducirDoc_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void IntroducirContraseña_TextChanged(object sender, EventArgs e)
        {

        }

        private void ButtonRegister_Click(object sender, EventArgs e)
        {
          


        }

        private void Login_Load(object sender, EventArgs e)
        {

        }
    }
}
