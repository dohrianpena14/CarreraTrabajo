using System;
using System.Windows.Forms;

namespace CarreraTrabajo
{
    public partial class Form1 : Form
    {
        Random random = new Random();
        Timer timer = new Timer();
        int velocidadJugador;
        int velocidadMaquina;

        public Form1()
        {
            InitializeComponent();

        
            timer.Interval = 100; 
            timer.Tick += Timer_Tick;
        }

        private void btnIniciar_Click(object sender, EventArgs e)
        {
       
            pbCarroJugador.Left = 10;
            pbCarroMaquina.Left = 10;

            
            velocidadJugador = (int)nudVelocidad.Value;

       
            velocidadMaquina = random.Next(1, 10);
            lblVelocidadMaquina.Text = "Velocidad de la máquina: " + velocidadMaquina;

      
            lblResultado.Text = "";

            
            timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
       
            pbCarroJugador.Left += velocidadJugador;
            pbCarroMaquina.Left += velocidadMaquina;

          
            if (pbCarroJugador.Right >= lblMeta.Left || pbCarroMaquina.Right >= lblMeta.Left)
            {
                timer.Stop();

                if (pbCarroJugador.Right >= lblMeta.Left && pbCarroMaquina.Right >= lblMeta.Left)
                {
                    lblResultado.Text = "¡Empate!";
                }
                else if (pbCarroJugador.Right >= lblMeta.Left)
                {
                    lblResultado.Text = "¡Ganaste!";
                }
                else
                {
                    lblResultado.Text = "La máquina ganó.";
                }
            }
        }
    }
}
