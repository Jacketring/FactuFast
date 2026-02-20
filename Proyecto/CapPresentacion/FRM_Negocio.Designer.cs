namespace CapPresentacion
{
    partial class FRM_Negocio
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
            this.label9 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.Btn_GuardarCB = new FontAwesome.Sharp.IconButton();
            this.TxtDireccion = new System.Windows.Forms.TextBox();
            this.TxtRUC = new System.Windows.Forms.TextBox();
            this.TxtNombreNegocio = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.Btn_Subir = new FontAwesome.Sharp.IconButton();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label1.Dock = System.Windows.Forms.DockStyle.Left;
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(623, 556);
            this.label1.TabIndex = 1;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(3, 9);
            this.label9.Name = "label9";
            this.label9.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.label9.Size = new System.Drawing.Size(159, 25);
            this.label9.TabIndex = 22;
            this.label9.Text = "Detalle Negocios";
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.groupBox1.Controls.Add(this.Btn_GuardarCB);
            this.groupBox1.Controls.Add(this.TxtDireccion);
            this.groupBox1.Controls.Add(this.TxtRUC);
            this.groupBox1.Controls.Add(this.TxtNombreNegocio);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.Btn_Subir);
            this.groupBox1.Controls.Add(this.picLogo);
            this.groupBox1.Location = new System.Drawing.Point(31, 85);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(560, 360);
            this.groupBox1.TabIndex = 23;
            this.groupBox1.TabStop = false;
            // 
            // Btn_GuardarCB
            // 
            this.Btn_GuardarCB.BackColor = System.Drawing.SystemColors.ControlLight;
            this.Btn_GuardarCB.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Btn_GuardarCB.IconChar = FontAwesome.Sharp.IconChar.FloppyDisk;
            this.Btn_GuardarCB.IconColor = System.Drawing.Color.Black;
            this.Btn_GuardarCB.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.Btn_GuardarCB.IconSize = 20;
            this.Btn_GuardarCB.Location = new System.Drawing.Point(251, 244);
            this.Btn_GuardarCB.Name = "Btn_GuardarCB";
            this.Btn_GuardarCB.Size = new System.Drawing.Size(277, 35);
            this.Btn_GuardarCB.TabIndex = 9;
            this.Btn_GuardarCB.Text = "Guardar Cambios";
            this.Btn_GuardarCB.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.Btn_GuardarCB.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.Btn_GuardarCB.UseVisualStyleBackColor = false;
            this.Btn_GuardarCB.Click += new System.EventHandler(this.Btn_GuardarCB_Click);
            // 
            // TxtDireccion
            // 
            this.TxtDireccion.Location = new System.Drawing.Point(301, 202);
            this.TxtDireccion.Name = "TxtDireccion";
            this.TxtDireccion.Size = new System.Drawing.Size(156, 20);
            this.TxtDireccion.TabIndex = 8;
            // 
            // TxtRUC
            // 
            this.TxtRUC.Location = new System.Drawing.Point(301, 138);
            this.TxtRUC.Name = "TxtRUC";
            this.TxtRUC.Size = new System.Drawing.Size(156, 20);
            this.TxtRUC.TabIndex = 7;
            // 
            // TxtNombreNegocio
            // 
            this.TxtNombreNegocio.Location = new System.Drawing.Point(301, 84);
            this.TxtNombreNegocio.Name = "TxtNombreNegocio";
            this.TxtNombreNegocio.Size = new System.Drawing.Size(156, 20);
            this.TxtNombreNegocio.TabIndex = 6;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(298, 171);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(71, 17);
            this.label5.TabIndex = 5;
            this.label5.Text = "Direccion:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(298, 113);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(90, 17);
            this.label4.TabIndex = 4;
            this.label4.Text = "Identificacion";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(298, 54);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(114, 17);
            this.label3.TabIndex = 3;
            this.label3.Text = "Nombre Negocio";
            // 
            // Btn_Subir
            // 
            this.Btn_Subir.BackColor = System.Drawing.SystemColors.ControlLight;
            this.Btn_Subir.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Btn_Subir.IconChar = FontAwesome.Sharp.IconChar.Upload;
            this.Btn_Subir.IconColor = System.Drawing.Color.Black;
            this.Btn_Subir.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.Btn_Subir.IconSize = 20;
            this.Btn_Subir.Location = new System.Drawing.Point(27, 244);
            this.Btn_Subir.Name = "Btn_Subir";
            this.Btn_Subir.Size = new System.Drawing.Size(171, 35);
            this.Btn_Subir.TabIndex = 2;
            this.Btn_Subir.Text = "Subir";
            this.Btn_Subir.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.Btn_Subir.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.Btn_Subir.UseVisualStyleBackColor = false;
            this.Btn_Subir.Click += new System.EventHandler(this.Btn_Subir_Click);
            // 
            // picLogo
            // 
            this.picLogo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picLogo.Location = new System.Drawing.Point(27, 54);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(171, 168);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picLogo.TabIndex = 0;
            this.picLogo.TabStop = false;
            // 
            // FRM_Negocio
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1163, 556);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label1);
            this.Name = "FRM_Negocio";
            this.Text = "FRM_Negocio";
            this.Load += new System.EventHandler(this.FRM_Negocio_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.PictureBox picLogo;
        private FontAwesome.Sharp.IconButton Btn_Subir;
        private FontAwesome.Sharp.IconButton Btn_GuardarCB;
        private System.Windows.Forms.TextBox TxtDireccion;
        private System.Windows.Forms.TextBox TxtRUC;
        private System.Windows.Forms.TextBox TxtNombreNegocio;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
    }
}