using System;

namespace CapPresentacion
{
    partial class Login
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.iconPictureBox1 = new FontAwesome.Sharp.IconPictureBox();
            this.IntroducirDoc = new System.Windows.Forms.TextBox();
            this.IntroducirContraseña = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.IngresarButton = new FontAwesome.Sharp.IconButton();
            this.cancelarbutton = new FontAwesome.Sharp.IconButton();
            ((System.ComponentModel.ISupportInitialize)(this.iconPictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.DarkCyan;
            this.label1.Dock = System.Windows.Forms.DockStyle.Left;
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(222, 323);
            this.label1.TabIndex = 0;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.DarkCyan;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label2.Location = new System.Drawing.Point(13, 246);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(173, 25);
            this.label2.TabIndex = 1;
            this.label2.Text = "Sistema de ventas";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // iconPictureBox1
            // 
            this.iconPictureBox1.BackColor = System.Drawing.Color.DarkCyan;
            this.iconPictureBox1.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.iconPictureBox1.IconChar = FontAwesome.Sharp.IconChar.ShoppingCart;
            this.iconPictureBox1.IconColor = System.Drawing.SystemColors.ControlLightLight;
            this.iconPictureBox1.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconPictureBox1.IconSize = 174;
            this.iconPictureBox1.Location = new System.Drawing.Point(12, 45);
            this.iconPictureBox1.Name = "iconPictureBox1";
            this.iconPictureBox1.Size = new System.Drawing.Size(174, 191);
            this.iconPictureBox1.TabIndex = 2;
            this.iconPictureBox1.TabStop = false;
            this.iconPictureBox1.Click += new System.EventHandler(this.iconPictureBox1_Click);
            // 
            // IntroducirDoc
            // 
            this.IntroducirDoc.Location = new System.Drawing.Point(256, 91);
            this.IntroducirDoc.Name = "IntroducirDoc";
            this.IntroducirDoc.Size = new System.Drawing.Size(143, 20);
            this.IntroducirDoc.TabIndex = 3;
            this.IntroducirDoc.TextChanged += new System.EventHandler(this.IntroducirDoc_TextChanged);
            // 
            // IntroducirContraseña
            // 
            this.IntroducirContraseña.Location = new System.Drawing.Point(256, 160);
            this.IntroducirContraseña.Name = "IntroducirContraseña";
            this.IntroducirContraseña.PasswordChar = '*';
            this.IntroducirContraseña.Size = new System.Drawing.Size(143, 20);
            this.IntroducirContraseña.TabIndex = 4;
            this.IntroducirContraseña.TextChanged += new System.EventHandler(this.IntroducirContraseña_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(253, 64);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(115, 13);
            this.label3.TabIndex = 5;
            this.label3.Text = "Numero de documento";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(253, 133);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(61, 13);
            this.label4.TabIndex = 6;
            this.label4.Text = "Contraseña";
            // 
            // IngresarButton
            // 
            this.IngresarButton.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.IngresarButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.IngresarButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.IngresarButton.IconChar = FontAwesome.Sharp.IconChar.DoorOpen;
            this.IngresarButton.IconColor = System.Drawing.Color.DarkCyan;
            this.IngresarButton.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.IngresarButton.IconSize = 21;
            this.IngresarButton.Location = new System.Drawing.Point(239, 215);
            this.IngresarButton.Name = "IngresarButton";
            this.IngresarButton.Size = new System.Drawing.Size(85, 27);
            this.IngresarButton.TabIndex = 7;
            this.IngresarButton.Text = "Ingresar";
            this.IngresarButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.IngresarButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.IngresarButton.UseVisualStyleBackColor = false;
            this.IngresarButton.Click += new System.EventHandler(this.IngresarButton_Click);
            // 
            // cancelarbutton
            // 
            this.cancelarbutton.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.cancelarbutton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cancelarbutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cancelarbutton.IconChar = FontAwesome.Sharp.IconChar.Xmark;
            this.cancelarbutton.IconColor = System.Drawing.Color.Brown;
            this.cancelarbutton.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.cancelarbutton.IconSize = 21;
            this.cancelarbutton.Location = new System.Drawing.Point(351, 215);
            this.cancelarbutton.Name = "cancelarbutton";
            this.cancelarbutton.Size = new System.Drawing.Size(90, 27);
            this.cancelarbutton.TabIndex = 8;
            this.cancelarbutton.Text = "Cancelar";
            this.cancelarbutton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.cancelarbutton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.cancelarbutton.UseVisualStyleBackColor = false;
            this.cancelarbutton.Click += new System.EventHandler(this.cancelarbutton_Click);
            // 
            // Login
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(453, 323);
            this.Controls.Add(this.cancelarbutton);
            this.Controls.Add(this.IngresarButton);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.IntroducirContraseña);
            this.Controls.Add(this.IntroducirDoc);
            this.Controls.Add(this.iconPictureBox1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Login";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Login_Load);
            ((System.ComponentModel.ISupportInitialize)(this.iconPictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }


        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private FontAwesome.Sharp.IconPictureBox iconPictureBox1;
        private System.Windows.Forms.TextBox IntroducirDoc;
        private System.Windows.Forms.TextBox IntroducirContraseña;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private FontAwesome.Sharp.IconButton IngresarButton;
        private FontAwesome.Sharp.IconButton cancelarbutton;
    }
}