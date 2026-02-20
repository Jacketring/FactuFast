using System;

namespace CapPresentacion
{
    partial class Inicio
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.menu = new System.Windows.Forms.MenuStrip();
            this.MenuUsuario = new FontAwesome.Sharp.IconMenuItem();
            this.MenuMantenedor = new FontAwesome.Sharp.IconMenuItem();
            this.categoriaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.productoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.SubMenuNegocio = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuVentas = new FontAwesome.Sharp.IconMenuItem();
            this.SubmenuRegistro = new FontAwesome.Sharp.IconMenuItem();
            this.VerDetallesSub = new FontAwesome.Sharp.IconMenuItem();
            this.MenuCompra = new FontAwesome.Sharp.IconMenuItem();
            this.RegistrarCompraMenu = new FontAwesome.Sharp.IconMenuItem();
            this.Ver_detalle_compra = new FontAwesome.Sharp.IconMenuItem();
            this.MenuCLiente = new FontAwesome.Sharp.IconMenuItem();
            this.MenuProovedores = new FontAwesome.Sharp.IconMenuItem();
            this.MenuReportes = new FontAwesome.Sharp.IconMenuItem();
            this.submenureportecompras = new System.Windows.Forms.ToolStripMenuItem();
            this.submenureporteventas = new System.Windows.Forms.ToolStripMenuItem();
            this.menuTitulo = new System.Windows.Forms.MenuStrip();
            this.label1 = new System.Windows.Forms.Label();
            this.Label = new System.Windows.Forms.Label();
            this.lblUsuario = new System.Windows.Forms.Label();
            this.contenedor = new System.Windows.Forms.Panel();
            this.menu.SuspendLayout();
            this.SuspendLayout();
            // 
            // menu
            // 
            this.menu.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.menu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MenuUsuario,
            this.MenuMantenedor,
            this.MenuVentas,
            this.MenuCompra,
            this.MenuCLiente,
            this.MenuProovedores,
            this.MenuReportes});
            this.menu.Location = new System.Drawing.Point(0, 68);
            this.menu.Name = "menu";
            this.menu.Size = new System.Drawing.Size(1196, 84);
            this.menu.TabIndex = 0;
            this.menu.Text = "menuStrip1";
            this.menu.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.menu_ItemClicked);
            // 
            // MenuUsuario
            // 
            this.MenuUsuario.AutoSize = false;
            this.MenuUsuario.IconChar = FontAwesome.Sharp.IconChar.User;
            this.MenuUsuario.IconColor = System.Drawing.Color.Black;
            this.MenuUsuario.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.MenuUsuario.IconSize = 50;
            this.MenuUsuario.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.MenuUsuario.Name = "MenuUsuario";
            this.MenuUsuario.Size = new System.Drawing.Size(80, 80);
            this.MenuUsuario.Text = "Usuarios";
            this.MenuUsuario.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.MenuUsuario.Click += new System.EventHandler(this.MenuUsuario_Click);
            // 
            // MenuMantenedor
            // 
            this.MenuMantenedor.AutoSize = false;
            this.MenuMantenedor.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.categoriaToolStripMenuItem,
            this.productoToolStripMenuItem,
            this.SubMenuNegocio});
            this.MenuMantenedor.IconChar = FontAwesome.Sharp.IconChar.Tools;
            this.MenuMantenedor.IconColor = System.Drawing.Color.Black;
            this.MenuMantenedor.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.MenuMantenedor.IconSize = 50;
            this.MenuMantenedor.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.MenuMantenedor.Name = "MenuMantenedor";
            this.MenuMantenedor.Size = new System.Drawing.Size(122, 80);
            this.MenuMantenedor.Text = "Mantenedor";
            this.MenuMantenedor.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            // 
            // categoriaToolStripMenuItem
            // 
            this.categoriaToolStripMenuItem.Name = "categoriaToolStripMenuItem";
            this.categoriaToolStripMenuItem.Size = new System.Drawing.Size(125, 22);
            this.categoriaToolStripMenuItem.Text = "Categoria";
            this.categoriaToolStripMenuItem.Click += new System.EventHandler(this.categoriaToolStripMenuItem_Click);
            // 
            // productoToolStripMenuItem
            // 
            this.productoToolStripMenuItem.Name = "productoToolStripMenuItem";
            this.productoToolStripMenuItem.Size = new System.Drawing.Size(125, 22);
            this.productoToolStripMenuItem.Text = "Producto";
            this.productoToolStripMenuItem.Click += new System.EventHandler(this.productoToolStripMenuItem_Click);
            // 
            // SubMenuNegocio
            // 
            this.SubMenuNegocio.Name = "SubMenuNegocio";
            this.SubMenuNegocio.Size = new System.Drawing.Size(125, 22);
            this.SubMenuNegocio.Text = "Negocio";
            this.SubMenuNegocio.Click += new System.EventHandler(this.SubMenuNegocio_Click);
            // 
            // MenuVentas
            // 
            this.MenuVentas.AutoSize = false;
            this.MenuVentas.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.SubmenuRegistro,
            this.VerDetallesSub});
            this.MenuVentas.IconChar = FontAwesome.Sharp.IconChar.Tag;
            this.MenuVentas.IconColor = System.Drawing.Color.Black;
            this.MenuVentas.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.MenuVentas.IconSize = 50;
            this.MenuVentas.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.MenuVentas.Name = "MenuVentas";
            this.MenuVentas.Size = new System.Drawing.Size(122, 80);
            this.MenuVentas.Text = "Ventas";
            this.MenuVentas.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            // 
            // SubmenuRegistro
            // 
            this.SubmenuRegistro.IconChar = FontAwesome.Sharp.IconChar.None;
            this.SubmenuRegistro.IconColor = System.Drawing.Color.Black;
            this.SubmenuRegistro.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.SubmenuRegistro.Name = "SubmenuRegistro";
            this.SubmenuRegistro.Size = new System.Drawing.Size(133, 22);
            this.SubmenuRegistro.Text = "Registrar";
            this.SubmenuRegistro.Click += new System.EventHandler(this.SubmenuRegistro_Click);
            // 
            // VerDetallesSub
            // 
            this.VerDetallesSub.IconChar = FontAwesome.Sharp.IconChar.None;
            this.VerDetallesSub.IconColor = System.Drawing.Color.Black;
            this.VerDetallesSub.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.VerDetallesSub.Name = "VerDetallesSub";
            this.VerDetallesSub.Size = new System.Drawing.Size(133, 22);
            this.VerDetallesSub.Text = "Ver detalles";
            this.VerDetallesSub.Click += new System.EventHandler(this.VerDetallesSub_Click);
            // 
            // MenuCompra
            // 
            this.MenuCompra.AutoSize = false;
            this.MenuCompra.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.RegistrarCompraMenu,
            this.Ver_detalle_compra});
            this.MenuCompra.IconChar = FontAwesome.Sharp.IconChar.DollyFlatbed;
            this.MenuCompra.IconColor = System.Drawing.Color.Black;
            this.MenuCompra.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.MenuCompra.IconSize = 50;
            this.MenuCompra.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.MenuCompra.Name = "MenuCompra";
            this.MenuCompra.Size = new System.Drawing.Size(122, 80);
            this.MenuCompra.Text = "Compras";
            this.MenuCompra.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.MenuCompra.Click += new System.EventHandler(this.MenuCompra_Click);
            // 
            // RegistrarCompraMenu
            // 
            this.RegistrarCompraMenu.IconChar = FontAwesome.Sharp.IconChar.None;
            this.RegistrarCompraMenu.IconColor = System.Drawing.Color.Black;
            this.RegistrarCompraMenu.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.RegistrarCompraMenu.Name = "RegistrarCompraMenu";
            this.RegistrarCompraMenu.Size = new System.Drawing.Size(166, 22);
            this.RegistrarCompraMenu.Text = "Registrar Compra";
            this.RegistrarCompraMenu.Click += new System.EventHandler(this.RegistrarCompraMenu_Click);
            // 
            // Ver_detalle_compra
            // 
            this.Ver_detalle_compra.IconChar = FontAwesome.Sharp.IconChar.None;
            this.Ver_detalle_compra.IconColor = System.Drawing.Color.Black;
            this.Ver_detalle_compra.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.Ver_detalle_compra.Name = "Ver_detalle_compra";
            this.Ver_detalle_compra.Size = new System.Drawing.Size(166, 22);
            this.Ver_detalle_compra.Text = "Ver detalle ";
            this.Ver_detalle_compra.Click += new System.EventHandler(this.Ver_detalle_compra_Click);
            // 
            // MenuCLiente
            // 
            this.MenuCLiente.AutoSize = false;
            this.MenuCLiente.IconChar = FontAwesome.Sharp.IconChar.UserGroup;
            this.MenuCLiente.IconColor = System.Drawing.Color.Black;
            this.MenuCLiente.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.MenuCLiente.IconSize = 50;
            this.MenuCLiente.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.MenuCLiente.Name = "MenuCLiente";
            this.MenuCLiente.Size = new System.Drawing.Size(122, 80);
            this.MenuCLiente.Text = "Clientes";
            this.MenuCLiente.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.MenuCLiente.Click += new System.EventHandler(this.MenuCLiente_Click);
            // 
            // MenuProovedores
            // 
            this.MenuProovedores.AutoSize = false;
            this.MenuProovedores.IconChar = FontAwesome.Sharp.IconChar.AddressCard;
            this.MenuProovedores.IconColor = System.Drawing.Color.Black;
            this.MenuProovedores.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.MenuProovedores.IconSize = 50;
            this.MenuProovedores.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.MenuProovedores.Name = "MenuProovedores";
            this.MenuProovedores.Size = new System.Drawing.Size(122, 80);
            this.MenuProovedores.Text = "Proveedores";
            this.MenuProovedores.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.MenuProovedores.Click += new System.EventHandler(this.MenuProovedores_Click);
            // 
            // MenuReportes
            // 
            this.MenuReportes.AutoSize = false;
            this.MenuReportes.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.submenureportecompras,
            this.submenureporteventas});
            this.MenuReportes.IconChar = FontAwesome.Sharp.IconChar.Warning;
            this.MenuReportes.IconColor = System.Drawing.Color.Black;
            this.MenuReportes.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.MenuReportes.IconSize = 50;
            this.MenuReportes.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.MenuReportes.Name = "MenuReportes";
            this.MenuReportes.Size = new System.Drawing.Size(122, 80);
            this.MenuReportes.Text = "Reportes";
            this.MenuReportes.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            // 
            // submenureportecompras
            // 
            this.submenureportecompras.Name = "submenureportecompras";
            this.submenureportecompras.Size = new System.Drawing.Size(166, 22);
            this.submenureportecompras.Text = "Reporte Compras";
            this.submenureportecompras.Click += new System.EventHandler(this.submenureportecompras_Click);
            // 
            // submenureporteventas
            // 
            this.submenureporteventas.Name = "submenureporteventas";
            this.submenureporteventas.Size = new System.Drawing.Size(166, 22);
            this.submenureporteventas.Text = "Reporte ventas ";
            this.submenureporteventas.Click += new System.EventHandler(this.submenureporteventas_Click);
            // 
            // menuTitulo
            // 
            this.menuTitulo.AutoSize = false;
            this.menuTitulo.BackColor = System.Drawing.Color.DarkCyan;
            this.menuTitulo.Location = new System.Drawing.Point(0, 0);
            this.menuTitulo.Name = "menuTitulo";
            this.menuTitulo.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.menuTitulo.Size = new System.Drawing.Size(1196, 68);
            this.menuTitulo.TabIndex = 1;
            this.menuTitulo.Text = "menuStrip2";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.DarkCyan;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label1.Location = new System.Drawing.Point(12, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(241, 31);
            this.label1.TabIndex = 2;
            this.label1.Text = "Sistema de Ventas";
            // 
            // Label
            // 
            this.Label.AutoSize = true;
            this.Label.BackColor = System.Drawing.Color.DarkCyan;
            this.Label.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.Label.Location = new System.Drawing.Point(763, 19);
            this.Label.Name = "Label";
            this.Label.Size = new System.Drawing.Size(163, 31);
            this.Label.TabIndex = 3;
            this.Label.Text = "Bienvenido: ";
            // 
            // lblUsuario
            // 
            this.lblUsuario.AutoSize = true;
            this.lblUsuario.BackColor = System.Drawing.Color.DarkCyan;
            this.lblUsuario.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUsuario.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lblUsuario.Location = new System.Drawing.Point(911, 19);
            this.lblUsuario.Name = "lblUsuario";
            this.lblUsuario.Size = new System.Drawing.Size(135, 31);
            this.lblUsuario.TabIndex = 4;
            this.lblUsuario.Text = "lblUsuario";
            // 
            // contenedor
            // 
            this.contenedor.Location = new System.Drawing.Point(0, 155);
            this.contenedor.Name = "contenedor";
            this.contenedor.Size = new System.Drawing.Size(1196, 633);
            this.contenedor.TabIndex = 5;
            this.contenedor.Paint += new System.Windows.Forms.PaintEventHandler(this.contenedor_Paint);
            // 
            // Inicio
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1196, 684);
            this.Controls.Add(this.contenedor);
            this.Controls.Add(this.lblUsuario);
            this.Controls.Add(this.Label);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.menu);
            this.Controls.Add(this.menuTitulo);
            this.MainMenuStrip = this.menu;
            this.Name = "Inicio";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Inicio_Load);
            this.menu.ResumeLayout(false);
            this.menu.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

      




        #endregion

        private System.Windows.Forms.MenuStrip menu;
        private System.Windows.Forms.MenuStrip menuTitulo;
        private System.Windows.Forms.Label label1;
        private FontAwesome.Sharp.IconMenuItem MenuUsuario;
        private System.Windows.Forms.Label Label;
        private System.Windows.Forms.Label lblUsuario;
        private FontAwesome.Sharp.IconMenuItem MenuMantenedor;
        private System.Windows.Forms.ToolStripMenuItem categoriaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem productoToolStripMenuItem;
        private FontAwesome.Sharp.IconMenuItem MenuVentas;
        private FontAwesome.Sharp.IconMenuItem MenuCompra;
        private FontAwesome.Sharp.IconMenuItem MenuCLiente;
        private FontAwesome.Sharp.IconMenuItem MenuProovedores;
        private FontAwesome.Sharp.IconMenuItem MenuReportes;
        private System.Windows.Forms.Panel contenedor;
        private FontAwesome.Sharp.IconMenuItem SubmenuRegistro;
        private FontAwesome.Sharp.IconMenuItem VerDetallesSub;
        private FontAwesome.Sharp.IconMenuItem RegistrarCompraMenu;
        private FontAwesome.Sharp.IconMenuItem Ver_detalle_compra;
        private System.Windows.Forms.ToolStripMenuItem SubMenuNegocio;
        private System.Windows.Forms.ToolStripMenuItem submenureportecompras;
        private System.Windows.Forms.ToolStripMenuItem submenureporteventas;
    }
}

