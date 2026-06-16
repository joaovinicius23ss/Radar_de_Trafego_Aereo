/*Colegio Técnico Antônio Teixeira Fernandes (Univap)
 * Curso Técnico em Informática - Data de Entrega: 16 / 06 / 2026
 * Autores do Projeto: João Vinicius dos Santos
 *
 * Turma: 3J
 * Atividade 9
 * 
 * 
 * ******************************************************************/
namespace atividade9
{
	public partial class Form1 : Form
	{
		public Form1()
		{
			InitializeComponent();
		}

		public Color Cor(int r, int g, int b)
		{
			return Color.FromArgb(r, g, b);
		}

		public Pen CriaCaneta(int r, int g, int b)
		{
			return new Pen(Cor(r, g, b), 1);
		}

		public void PintaAeronave(PaintEventArgs e, Pen pen, int x, int y)
		{
			for (double teta = 0; teta <= 2 * Math.PI; teta += 0.1)
			{
				int px = (int)(x + 5 * Math.Cos(teta));
				int py = (int)(y + 5 * Math.Sin(teta));

				PintaPonto(e, pen, px, py);
			}
		}

		public void PintaPonto(PaintEventArgs e, Pen pen, int x, int y)
		{
			e.Graphics.DrawLine(pen, x, y, x + 1, y);
		}

		public void DesenhaArco(PaintEventArgs e, Pen pen, int xc, int yc, int raio, double ti, double tf)
		{
			for (double teta = ti; teta <= tf; teta += 0.01)
			{
				int x = (int)(xc + raio * Math.Cos(teta));
				int y = (int)(yc + raio * Math.Sin(teta));

				PintaPonto(e, pen, x, y);
			}
		}

		private void Form1_Paint(object sender, PaintEventArgs e)
		{
			int xc = 400;
			int yc = 230;
			int raio = 200;

			DesenhaArco(e, CriaCaneta(0, 0, 0), xc, yc, raio, 0, 2 * 3.14);

			int[,] aeronaves ={{450,350},{200,100},{400,200},{550,400},{380,280}
};

			for (int i = 0; i < aeronaves.GetLength(0); i++)
			{

				int x = aeronaves[i, 0];
				int y = aeronaves[i, 1];

				int dx = x - xc;
				int dy = y - yc;

				int distanciaQuadrado = (dx * dx) + (dy * dy);

				int raioQuadrado = raio * raio;

				if (distanciaQuadrado <= raioQuadrado)
				{
					PintaAeronave(e, CriaCaneta(0, 255, 0), x, y);
				}

				else
				{
					PintaAeronave(e, CriaCaneta(255, 0, 0), x, y);
				}

			}
		}
	}
}