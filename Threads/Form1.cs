using System.Threading;

namespace Threads
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void BTNiniciar_Click(object sender, EventArgs e)
        {
            Thread hilo = new Thread(new ThreadStart(ColorRojo));
            Thread hilo2 = new Thread(new ThreadStart(ColorVerde));
            hilo.Start();
            hilo2.Start();
        }

        private void ColorRojo()
        {
            int rojo = 0;
            bool aumentar = true;
            while (true)
            {
                if (aumentar == true)
                {
                    rojo++;
                    if (rojo == 256)
                    {
                        aumentar = false;
                        rojo = 255;
                    }

                }
                else
                {
                    rojo--;
                    if (rojo == -1)
                    {
                        aumentar = true;
                        rojo = 0;
                    }

                }
                    PCBrojo.BackColor = Color.FromArgb(rojo, 0, 0);
                    Thread.Sleep(10);   
            }
        }

        private void ColorVerde()
        {
            int verde = 0;
            bool aumentar = true;
            while (true)
            {
                if (aumentar == true)
                {
                    verde++;
                    if (verde == 256)
                    {
                        aumentar = false;
                        verde = 255;
                    }

                }
                else
                {
                    verde--;
                    if (verde == -1)
                    {
                        aumentar = true;
                        verde = 0;
                    }

                }
                PCBverde.BackColor = Color.FromArgb(0, verde, 0);
                Thread.Sleep(10);
            }
        }
    }
}
