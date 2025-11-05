namespace ParchisMexicano
{
    public partial class Parchís : Form
    {
        private Random random = new Random();
        private int resultadoDado = 0;
        private bool animacionActiva = false;
        private int contadorAnimacion = 0;
        private Image[] imagenesDado;
        public Parchís()
        {
            InitializeComponent();
            InicializarDado();
        }
        private void InicializarDado()
        {
            imagenesDado = new Image[6];
            for (int i = 0; i < 6; i++)
            {
                imagenesDado[i] = CrearImagenDado(i + 1);
            }
            picDado.Image = imagenesDado[0];
            lblNumeroDado.Text = "0";
        }

        private Image CrearImagenDado(int numero)
        {
            Bitmap bmp = new Bitmap(100, 100); // Aumentamos tamaño para mejor detalle
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                // Fondo del dado con gradiente 3D
                System.Drawing.Drawing2D.LinearGradientBrush brushFondo =
                    new System.Drawing.Drawing2D.LinearGradientBrush(
                        new Point(0, 0),
                        new Point(100, 100),
                        Color.White,
                        Color.LightGray);

                // Cara frontal del dado (cuadrado principal)
                Rectangle caraFrontal = new Rectangle(10, 10, 80, 80);
                g.FillRectangle(brushFondo, caraFrontal);

                // Bordes 3D - efecto de profundidad
                // Borde superior e izquierdo (más claro)
                Pen penBordeClaro = new Pen(Color.White, 3);
                g.DrawLine(penBordeClaro, 10, 10, 90, 10); // Superior
                g.DrawLine(penBordeClaro, 10, 10, 10, 90); // Izquierdo

                // Borde inferior y derecho (más oscuro - sombra)
                Pen penBordeOscuro = new Pen(Color.Gray, 3);
                g.DrawLine(penBordeOscuro, 90, 10, 90, 90); // Derecho
                g.DrawLine(penBordeOscuro, 10, 90, 90, 90); // Inferior

                // Esquinas redondeadas - efecto 3D suave
                g.DrawArc(penBordeClaro, 5, 5, 10, 10, 180, 90);
                g.DrawArc(penBordeClaro, 5, 85, 10, 10, 90, 90);
                g.DrawArc(penBordeOscuro, 85, 5, 10, 10, 270, 90);
                g.DrawArc(penBordeOscuro, 85, 85, 10, 10, 0, 90);

                // Sombra suave alrededor del dado
                for (int i = 0; i < 5; i++)
                {
                    int alpha = 30 - (i * 6);
                    using (Pen penSombra = new Pen(Color.FromArgb(alpha, Color.Black), 1))
                    {
                        Rectangle sombra = new Rectangle(8 - i, 8 - i, 84 + (i * 2), 84 + (i * 2));
                        g.DrawRectangle(penSombra, sombra);
                    }
                }

                // Dibujar puntos con efecto 3D
                DibujarPuntos3D(g, numero, caraFrontal);

                // Reflejo sutil en esquina superior izquierda
                System.Drawing.Drawing2D.LinearGradientBrush brushReflejo =
                    new System.Drawing.Drawing2D.LinearGradientBrush(
                        new Point(10, 10),
                        new Point(40, 40),
                        Color.FromArgb(100, Color.White),
                        Color.FromArgb(0, Color.White));

                g.FillRectangle(brushReflejo, 15, 15, 25, 25);
            }
            return bmp;
        }

        private void DibujarPuntos3D(Graphics g, int numero, Rectangle areaDado)
        {
            int tamañoPunto = 12;
            int margen = 15;

            // Coordenadas para los puntos en disposición de dado
            Point[,] posiciones = {
        // Fila 1
        {
            new Point(areaDado.Left + margen, areaDado.Top + margen),
            new Point(areaDado.Left + areaDado.Width / 2 - tamañoPunto/2, areaDado.Top + margen),
            new Point(areaDado.Right - margen - tamañoPunto, areaDado.Top + margen)
        },
        // Fila 2
        {
            new Point(areaDado.Left + margen, areaDado.Top + areaDado.Height / 2 - tamañoPunto/2),
            new Point(areaDado.Left + areaDado.Width / 2 - tamañoPunto/2, areaDado.Top + areaDado.Height / 2 - tamañoPunto/2),
            new Point(areaDado.Right - margen - tamañoPunto, areaDado.Top + areaDado.Height / 2 - tamañoPunto/2)
        },
        // Fila 3
        {
            new Point(areaDado.Left + margen, areaDado.Bottom - margen - tamañoPunto),
            new Point(areaDado.Left + areaDado.Width / 2 - tamañoPunto/2, areaDado.Bottom - margen - tamañoPunto),
            new Point(areaDado.Right - margen - tamañoPunto, areaDado.Bottom - margen - tamañoPunto)
        }
    };

            // Puntos con efecto 3D (gradiente circular)
            switch (numero)
            {
                case 1:
                    DibujarPunto3D(g, posiciones[1, 1], tamañoPunto, Color.Red);
                    break;
                case 2:
                    DibujarPunto3D(g, posiciones[0, 0], tamañoPunto, Color.Black);
                    DibujarPunto3D(g, posiciones[2, 2], tamañoPunto, Color.Black);
                    break;
                case 3:
                    DibujarPunto3D(g, posiciones[0, 0], tamañoPunto, Color.Blue);
                    DibujarPunto3D(g, posiciones[1, 1], tamañoPunto, Color.Blue);
                    DibujarPunto3D(g, posiciones[2, 2], tamañoPunto, Color.Blue);
                    break;
                case 4:
                    DibujarPunto3D(g, posiciones[0, 0], tamañoPunto, Color.Green);
                    DibujarPunto3D(g, posiciones[0, 2], tamañoPunto, Color.Green);
                    DibujarPunto3D(g, posiciones[2, 0], tamañoPunto, Color.Green);
                    DibujarPunto3D(g, posiciones[2, 2], tamañoPunto, Color.Green);
                    break;
                case 5:
                    DibujarPunto3D(g, posiciones[0, 0], tamañoPunto, Color.Purple);
                    DibujarPunto3D(g, posiciones[0, 2], tamañoPunto, Color.Purple);
                    DibujarPunto3D(g, posiciones[1, 1], tamañoPunto, Color.Purple);
                    DibujarPunto3D(g, posiciones[2, 0], tamañoPunto, Color.Purple);
                    DibujarPunto3D(g, posiciones[2, 2], tamañoPunto, Color.Purple);
                    break;
                case 6:
                    DibujarPunto3D(g, posiciones[0, 0], tamañoPunto, Color.Orange);
                    DibujarPunto3D(g, posiciones[0, 1], tamañoPunto, Color.Orange);
                    DibujarPunto3D(g, posiciones[0, 2], tamañoPunto, Color.Orange);
                    DibujarPunto3D(g, posiciones[2, 0], tamañoPunto, Color.Orange);
                    DibujarPunto3D(g, posiciones[2, 1], tamañoPunto, Color.Orange);
                    DibujarPunto3D(g, posiciones[2, 2], tamañoPunto, Color.Orange);
                    break;
            }
        }

        private void DibujarPunto3D(Graphics g, Point posicion, int tamaño, Color colorBase)
        {
            // Punto principal con gradiente radial
            Rectangle rectPunto = new Rectangle(posicion.X, posicion.Y, tamaño, tamaño);

            System.Drawing.Drawing2D.PathGradientBrush brushPunto =
                new System.Drawing.Drawing2D.PathGradientBrush(
                    new Point[] {
                new Point(posicion.X, posicion.Y),
                new Point(posicion.X + tamaño, posicion.Y),
                new Point(posicion.X + tamaño, posicion.Y + tamaño),
                new Point(posicion.X, posicion.Y + tamaño)
                    });

            brushPunto.CenterColor = Color.White;
            brushPunto.SurroundColors = new Color[] { colorBase, colorBase, colorBase, colorBase };
            brushPunto.CenterPoint = new PointF(posicion.X + tamaño / 3, posicion.Y + tamaño / 3);

            g.FillEllipse(brushPunto, rectPunto);

            // Borde del punto
            using (Pen penBorde = new Pen(Color.FromArgb(150, Color.Black), 1))
            {
                g.DrawEllipse(penBorde, rectPunto);
            }

            // Reflejo pequeño en el punto
            Rectangle reflejo = new Rectangle(posicion.X + 2, posicion.Y + 2, tamaño / 3, tamaño / 3);
            using (SolidBrush brushReflejo = new SolidBrush(Color.FromArgb(100, Color.White)))
            {
                g.FillEllipse(brushReflejo, reflejo);
            }
        }

        private void IniciarAnimacionDado()
        {
            animacionActiva = true;
            contadorAnimacion = 0;
            btnLanzarDado.Enabled = false;
            timerAnimacion.Start();
        }

        private void FinalizarAnimacionDado()
        {
            timerAnimacion.Stop();
            animacionActiva = false;

            resultadoDado = random.Next(1, 7);
            picDado.Image = imagenesDado[resultadoDado - 1];
            lblNumeroDado.Text = resultadoDado.ToString();

            btnLanzarDado.Enabled = true;

            MessageBox.Show($"¡Sacaste un {resultadoDado}!", "Resultado del Dado");
            ProcesarResultadoDado(resultadoDado);
        }

        private void ProcesarResultadoDado(int resultado)
        {
            string mensaje = "";

            switch (resultado)
            {
                case 5:
                    mensaje = "¡Puedes sacar una ficha!";
                    break;
                case 6:
                    mensaje = "¡Tienes turno extra!";
                    break;
                default:
                    mensaje = $"Avanzas {resultado} casillas";
                    break;
            }

            ActualizarEstadoJuego(resultado, mensaje);
        }

        private void ActualizarEstadoJuego(int dado, string mensaje)
        {
            Console.WriteLine($"Dado: {dado} - {mensaje}");
        }

        private void Parchís_Load(object sender, EventArgs e)
        {

        }

        private void btnLanzarDado_Click(object sender, EventArgs e)
        {
            if (!animacionActiva)
            {
                IniciarAnimacionDado();
            }
        }

        private void timerAnimacion_Tick(object sender, EventArgs e)
        {
            contadorAnimacion++;

            int numeroAleatorio = random.Next(1, 7);
            picDado.Image = imagenesDado[numeroAleatorio - 1];
            lblNumeroDado.Text = numeroAleatorio.ToString();

            if (contadorAnimacion >= 10)
            {
                FinalizarAnimacionDado();
            }
        }
    }
}
