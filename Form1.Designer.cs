namespace CarreraTrabajo
{
    partial class Form1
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
            this.pbCarroJugador = new System.Windows.Forms.PictureBox();
            this.pbCarroMaquina = new System.Windows.Forms.PictureBox();
            this.pictureBox6 = new System.Windows.Forms.PictureBox();
            this.btnIniciar = new System.Windows.Forms.Button();
            this.lblVelocidadMaquina = new System.Windows.Forms.Label();
            this.lblVelocidadJugador = new System.Windows.Forms.Label();
            this.nudVelocidad = new System.Windows.Forms.NumericUpDown();
            this.lblMeta = new System.Windows.Forms.Label();
            this.lblResultado = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pbCarroJugador)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbCarroMaquina)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudVelocidad)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            this.SuspendLayout();
            // 
            // pbCarroJugador
            // 
            this.pbCarroJugador.BackgroundImage = global::CarreraTrabajo.Properties.Resources.Sonatica;
            this.pbCarroJugador.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pbCarroJugador.Location = new System.Drawing.Point(18, 90);
            this.pbCarroJugador.Name = "pbCarroJugador";
            this.pbCarroJugador.Size = new System.Drawing.Size(147, 119);
            this.pbCarroJugador.TabIndex = 0;
            this.pbCarroJugador.TabStop = false;
            // 
            // pbCarroMaquina
            // 
            this.pbCarroMaquina.BackgroundImage = global::CarreraTrabajo.Properties.Resources.Civic;
            this.pbCarroMaquina.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pbCarroMaquina.Location = new System.Drawing.Point(18, 265);
            this.pbCarroMaquina.Name = "pbCarroMaquina";
            this.pbCarroMaquina.Size = new System.Drawing.Size(147, 134);
            this.pbCarroMaquina.TabIndex = 1;
            this.pbCarroMaquina.TabStop = false;
            // 
            // pictureBox6
            // 
            this.pictureBox6.BackColor = System.Drawing.Color.Yellow;
            this.pictureBox6.Location = new System.Drawing.Point(647, 215);
            this.pictureBox6.Name = "pictureBox6";
            this.pictureBox6.Size = new System.Drawing.Size(163, 18);
            this.pictureBox6.TabIndex = 5;
            this.pictureBox6.TabStop = false;
            // 
            // btnIniciar
            // 
            this.btnIniciar.Location = new System.Drawing.Point(330, 415);
            this.btnIniciar.Name = "btnIniciar";
            this.btnIniciar.Size = new System.Drawing.Size(138, 23);
            this.btnIniciar.TabIndex = 6;
            this.btnIniciar.Text = "INICIAR CARRERA";
            this.btnIniciar.UseVisualStyleBackColor = true;
            this.btnIniciar.Click += new System.EventHandler(this.btnIniciar_Click);
            // 
            // lblVelocidadMaquina
            // 
            this.lblVelocidadMaquina.AutoSize = true;
            this.lblVelocidadMaquina.Location = new System.Drawing.Point(15, 22);
            this.lblVelocidadMaquina.Name = "lblVelocidadMaquina";
            this.lblVelocidadMaquina.Size = new System.Drawing.Size(135, 13);
            this.lblVelocidadMaquina.TabIndex = 7;
            this.lblVelocidadMaquina.Text = "Velocidad de la maquina: ?";
            // 
            // lblVelocidadJugador
            // 
            this.lblVelocidadJugador.AutoSize = true;
            this.lblVelocidadJugador.Location = new System.Drawing.Point(15, 55);
            this.lblVelocidadJugador.Name = "lblVelocidadJugador";
            this.lblVelocidadJugador.Size = new System.Drawing.Size(72, 13);
            this.lblVelocidadJugador.TabIndex = 8;
            this.lblVelocidadJugador.Text = "Tu velocidad:";
            // 
            // nudVelocidad
            // 
            this.nudVelocidad.Location = new System.Drawing.Point(93, 53);
            this.nudVelocidad.Name = "nudVelocidad";
            this.nudVelocidad.Size = new System.Drawing.Size(72, 20);
            this.nudVelocidad.TabIndex = 9;
            // 
            // lblMeta
            // 
            this.lblMeta.AutoSize = true;
            this.lblMeta.Location = new System.Drawing.Point(775, 179);
            this.lblMeta.Name = "lblMeta";
            this.lblMeta.Size = new System.Drawing.Size(0, 13);
            this.lblMeta.TabIndex = 10;
            // 
            // lblResultado
            // 
            this.lblResultado.AutoSize = true;
            this.lblResultado.Location = new System.Drawing.Point(423, 55);
            this.lblResultado.Name = "lblResultado";
            this.lblResultado.Size = new System.Drawing.Size(0, 13);
            this.lblResultado.TabIndex = 11;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Yellow;
            this.pictureBox1.Location = new System.Drawing.Point(-13, 215);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(163, 18);
            this.pictureBox1.TabIndex = 12;
            this.pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.Color.Yellow;
            this.pictureBox2.Location = new System.Drawing.Point(426, 215);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(163, 18);
            this.pictureBox2.TabIndex = 12;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            this.pictureBox3.BackColor = System.Drawing.Color.Yellow;
            this.pictureBox3.Location = new System.Drawing.Point(205, 215);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(163, 18);
            this.pictureBox3.TabIndex = 13;
            this.pictureBox3.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Silver;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pictureBox3);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.lblResultado);
            this.Controls.Add(this.lblMeta);
            this.Controls.Add(this.nudVelocidad);
            this.Controls.Add(this.lblVelocidadJugador);
            this.Controls.Add(this.lblVelocidadMaquina);
            this.Controls.Add(this.btnIniciar);
            this.Controls.Add(this.pictureBox6);
            this.Controls.Add(this.pbCarroMaquina);
            this.Controls.Add(this.pbCarroJugador);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.pbCarroJugador)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbCarroMaquina)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudVelocidad)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pbCarroJugador;
        private System.Windows.Forms.PictureBox pbCarroMaquina;
        private System.Windows.Forms.PictureBox pictureBox6;
        private System.Windows.Forms.Button btnIniciar;
        private System.Windows.Forms.Label lblVelocidadMaquina;
        private System.Windows.Forms.Label lblVelocidadJugador;
        private System.Windows.Forms.NumericUpDown nudVelocidad;
        private System.Windows.Forms.Label lblMeta;
        private System.Windows.Forms.Label lblResultado;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox pictureBox3;
    }
}

