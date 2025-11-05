namespace ParchisMexicano
{
    partial class Parchís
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
            components = new System.ComponentModel.Container();
            picDado = new PictureBox();
            btnLanzarDado = new Button();
            lblNumeroDado = new Label();
            timerAnimacion = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)picDado).BeginInit();
            SuspendLayout();
            // 
            // picDado
            // 
            picDado.BorderStyle = BorderStyle.FixedSingle;
            picDado.Location = new Point(740, 69);
            picDado.Name = "picDado";
            picDado.Size = new Size(100, 100);
            picDado.TabIndex = 0;
            picDado.TabStop = false;
            // 
            // btnLanzarDado
            // 
            btnLanzarDado.Location = new Point(740, 208);
            btnLanzarDado.Name = "btnLanzarDado";
            btnLanzarDado.Size = new Size(100, 30);
            btnLanzarDado.TabIndex = 1;
            btnLanzarDado.Text = "Lanzar Dado";
            btnLanzarDado.UseVisualStyleBackColor = true;
            btnLanzarDado.Click += btnLanzarDado_Click;
            // 
            // lblNumeroDado
            // 
            lblNumeroDado.AutoSize = true;
            lblNumeroDado.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNumeroDado.Location = new Point(784, 184);
            lblNumeroDado.Name = "lblNumeroDado";
            lblNumeroDado.Size = new Size(19, 21);
            lblNumeroDado.TabIndex = 2;
            lblNumeroDado.Text = "0";
            lblNumeroDado.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // timerAnimacion
            // 
            timerAnimacion.Tick += timerAnimacion_Tick;
            // 
            // Parchís
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightBlue;
            ClientSize = new Size(984, 661);
            Controls.Add(lblNumeroDado);
            Controls.Add(btnLanzarDado);
            Controls.Add(picDado);
            Name = "Parchís";
            Text = "Parchís Mexicano";
            Load += Parchís_Load;
            ((System.ComponentModel.ISupportInitialize)picDado).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox picDado;
        private Button btnLanzarDado;
        private Label lblNumeroDado;
        private System.Windows.Forms.Timer timerAnimacion;
    }
}
