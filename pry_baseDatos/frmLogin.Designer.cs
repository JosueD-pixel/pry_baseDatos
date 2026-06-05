namespace pry_baseDatos
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pcbIconoLLave = new PictureBox();
            txtUsuario = new TextBox();
            txtPassword = new TextBox();
            btnAcceder = new Button();
            btnSalir = new Button();
            pcbIconoLogin = new PictureBox();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)pcbIconoLLave).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbIconoLogin).BeginInit();
            SuspendLayout();
            // 
            // pcbIconoLLave
            // 
            pcbIconoLLave.Image = Properties.Resources.llave_removebg_preview;
            pcbIconoLLave.Location = new Point(32, 83);
            pcbIconoLLave.Name = "pcbIconoLLave";
            pcbIconoLLave.Size = new Size(215, 207);
            pcbIconoLLave.SizeMode = PictureBoxSizeMode.Zoom;
            pcbIconoLLave.TabIndex = 0;
            pcbIconoLLave.TabStop = false;
            // 
            // txtUsuario
            // 
            txtUsuario.Font = new Font("Segoe UI", 12F);
            txtUsuario.Location = new Point(294, 94);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.PlaceholderText = "Nombre de usuario";
            txtUsuario.Size = new Size(299, 34);
            txtUsuario.TabIndex = 1;
            // 
            // txtPassword
            // 
            txtPassword.Font = new Font("Segoe UI", 12F);
            txtPassword.Location = new Point(294, 147);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "Contraseña";
            txtPassword.Size = new Size(299, 34);
            txtPassword.TabIndex = 2;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // btnAcceder
            // 
            btnAcceder.Font = new Font("Segoe UI", 15F);
            btnAcceder.Location = new Point(294, 213);
            btnAcceder.Name = "btnAcceder";
            btnAcceder.Size = new Size(133, 66);
            btnAcceder.TabIndex = 3;
            btnAcceder.Text = "ACCEDER";
            btnAcceder.UseVisualStyleBackColor = true;
            // 
            // btnSalir
            // 
            btnSalir.Font = new Font("Segoe UI", 15F);
            btnSalir.Location = new Point(460, 213);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(133, 66);
            btnSalir.TabIndex = 4;
            btnSalir.Text = "SALIR";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // pcbIconoLogin
            // 
            pcbIconoLogin.Image = Properties.Resources.OIP__7__removebg_preview__1_;
            pcbIconoLogin.Location = new Point(649, 31);
            pcbIconoLogin.Name = "pcbIconoLogin";
            pcbIconoLogin.Size = new Size(148, 134);
            pcbIconoLogin.SizeMode = PictureBoxSizeMode.Zoom;
            pcbIconoLogin.TabIndex = 5;
            pcbIconoLogin.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Yu Gothic", 25.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(333, 31);
            label1.Name = "label1";
            label1.Size = new Size(167, 56);
            label1.TabIndex = 6;
            label1.Text = "LOGIN";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveBorder;
            ClientSize = new Size(844, 381);
            Controls.Add(label1);
            Controls.Add(pcbIconoLogin);
            Controls.Add(btnSalir);
            Controls.Add(btnAcceder);
            Controls.Add(txtPassword);
            Controls.Add(txtUsuario);
            Controls.Add(pcbIconoLLave);
            Name = "Form1";
            Text = "Control de acceso";
            ((System.ComponentModel.ISupportInitialize)pcbIconoLLave).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbIconoLogin).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pcbIconoLLave;
        private TextBox txtUsuario;
        private TextBox txtPassword;
        private Button btnAcceder;
        private Button btnSalir;
        private PictureBox pcbIconoLogin;
        private Label label1;
    }
}
