namespace LectorNFC
{
    partial class Form1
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
            this.labelUID = new System.Windows.Forms.Label();
            this.btnIniciar = new System.Windows.Forms.Button();
            this.labelHEX1 = new System.Windows.Forms.Label();
            this.labelDEC1 = new System.Windows.Forms.Label();
            this.labelBIN1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.labelTitulo = new System.Windows.Forms.Label();
            this.labelHEX = new System.Windows.Forms.Label();
            this.labelDEC = new System.Windows.Forms.Label();
            this.labelBIN = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // labelUID
            // 
            this.labelUID.BackColor = System.Drawing.Color.Gray;
            this.labelUID.Font = new System.Drawing.Font("Arial", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelUID.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.labelUID.Location = new System.Drawing.Point(122, 93);
            this.labelUID.MinimumSize = new System.Drawing.Size(400, 50);
            this.labelUID.Name = "labelUID";
            this.labelUID.Size = new System.Drawing.Size(400, 50);
            this.labelUID.TabIndex = 0;
            this.labelUID.Text = "Esperando Tarjeta...";
            this.labelUID.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnIniciar
            // 
            this.btnIniciar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.btnIniciar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIniciar.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIniciar.ForeColor = System.Drawing.Color.DarkGray;
            this.btnIniciar.Location = new System.Drawing.Point(210, 280);
            this.btnIniciar.MinimumSize = new System.Drawing.Size(180, 40);
            this.btnIniciar.Name = "btnIniciar";
            this.btnIniciar.Size = new System.Drawing.Size(209, 46);
            this.btnIniciar.TabIndex = 1;
            this.btnIniciar.Text = "Iniciar Lectura";
            this.btnIniciar.UseVisualStyleBackColor = false;
            this.btnIniciar.Click += new System.EventHandler(this.btnIniciar_Click);
            // 
            // labelHEX1
            // 
            this.labelHEX1.AutoSize = true;
            this.labelHEX1.Font = new System.Drawing.Font("Arial", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelHEX1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.labelHEX1.Location = new System.Drawing.Point(123, 175);
            this.labelHEX1.Name = "labelHEX1";
            this.labelHEX1.Size = new System.Drawing.Size(145, 24);
            this.labelHEX1.TabIndex = 2;
            this.labelHEX1.Text = "Hexadecimal:";
            this.labelHEX1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelHEX1.Click += new System.EventHandler(this.labelHEX_Click);
            // 
            // labelDEC1
            // 
            this.labelDEC1.AutoSize = true;
            this.labelDEC1.Font = new System.Drawing.Font("Arial", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelDEC1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.labelDEC1.Location = new System.Drawing.Point(123, 200);
            this.labelDEC1.Name = "labelDEC1";
            this.labelDEC1.Size = new System.Drawing.Size(97, 24);
            this.labelDEC1.TabIndex = 3;
            this.labelDEC1.Text = "Decimal:";
            this.labelDEC1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelBIN1
            // 
            this.labelBIN1.AutoSize = true;
            this.labelBIN1.Font = new System.Drawing.Font("Arial", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelBIN1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.labelBIN1.Location = new System.Drawing.Point(123, 226);
            this.labelBIN1.Name = "labelBIN1";
            this.labelBIN1.Size = new System.Drawing.Size(88, 24);
            this.labelBIN1.TabIndex = 4;
            this.labelBIN1.Text = "Binario:";
            this.labelBIN1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(138)))));
            this.panel1.Controls.Add(this.labelTitulo);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.MinimumSize = new System.Drawing.Size(0, 80);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(627, 80);
            this.panel1.TabIndex = 5;
            // 
            // labelTitulo
            // 
            this.labelTitulo.AutoSize = true;
            this.labelTitulo.Font = new System.Drawing.Font("Arial", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTitulo.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.labelTitulo.Location = new System.Drawing.Point(210, 21);
            this.labelTitulo.Name = "labelTitulo";
            this.labelTitulo.Size = new System.Drawing.Size(209, 34);
            this.labelTitulo.TabIndex = 0;
            this.labelTitulo.Text = "SISTEMA NFC";
            this.labelTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelHEX
            // 
            this.labelHEX.AutoSize = true;
            this.labelHEX.Font = new System.Drawing.Font("Arial", 15F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelHEX.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.labelHEX.Location = new System.Drawing.Point(274, 175);
            this.labelHEX.Name = "labelHEX";
            this.labelHEX.Size = new System.Drawing.Size(0, 24);
            this.labelHEX.TabIndex = 6;
            // 
            // labelDEC
            // 
            this.labelDEC.AutoSize = true;
            this.labelDEC.Font = new System.Drawing.Font("Arial", 15F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelDEC.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.labelDEC.Location = new System.Drawing.Point(226, 200);
            this.labelDEC.Name = "labelDEC";
            this.labelDEC.Size = new System.Drawing.Size(0, 24);
            this.labelDEC.TabIndex = 7;
            this.labelDEC.Click += new System.EventHandler(this.label2_Click);
            // 
            // labelBIN
            // 
            this.labelBIN.AutoSize = true;
            this.labelBIN.Font = new System.Drawing.Font("Arial", 15F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelBIN.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.labelBIN.Location = new System.Drawing.Point(217, 226);
            this.labelBIN.Name = "labelBIN";
            this.labelBIN.Size = new System.Drawing.Size(0, 24);
            this.labelBIN.TabIndex = 8;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.ClientSize = new System.Drawing.Size(627, 377);
            this.Controls.Add(this.labelBIN);
            this.Controls.Add(this.labelDEC);
            this.Controls.Add(this.labelHEX);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.labelBIN1);
            this.Controls.Add(this.labelDEC1);
            this.Controls.Add(this.labelHEX1);
            this.Controls.Add(this.btnIniciar);
            this.Controls.Add(this.labelUID);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MinimumSize = new System.Drawing.Size(200, 45);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelUID;
        private System.Windows.Forms.Button btnIniciar;
        private System.Windows.Forms.Label labelHEX1;
        private System.Windows.Forms.Label labelDEC1;
        private System.Windows.Forms.Label labelBIN1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label labelTitulo;
        private System.Windows.Forms.Label labelHEX;
        private System.Windows.Forms.Label labelDEC;
        private System.Windows.Forms.Label labelBIN;
    }
}

