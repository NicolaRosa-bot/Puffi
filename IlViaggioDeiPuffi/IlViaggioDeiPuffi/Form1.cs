using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IlViaggioDeiPuffi
{
    struct Punto
    {
        public int x;
        public int y;

        public Punto(int x, int y)
        {
            this.x = x;
            this.y = y;
        }
    }

    public partial class Form1 : Form
    {
        Punto posPuffo;
        Punto posCassetta;
        int punteggio = 0;
        int velocita = 10;
        Random rnd = new Random();

        public Form1()
        {
            InitializeComponent();
            this.KeyPreview = true;
            this.KeyDown += Form1_KeyDown;

            posPuffo = new Punto(pnlAreaGioco.Width / 2, pnlAreaGioco.Height / 2);
            pnlPuffo.Location = new Point(posPuffo.x, posPuffo.y);

            posCassetta = NuovaPosizioneCasuale();
            pnlCassetta.Location = new Point(posCassetta.x, posCassetta.y);
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            Punto nuovaPos = posPuffo;

            switch (e.KeyCode)
            {
                case Keys.W: nuovaPos.y -= velocita; break;
                case Keys.S: nuovaPos.y += velocita; break;
                case Keys.A: nuovaPos.x -= velocita; break;
                case Keys.D: nuovaPos.x += velocita; break;
                default:  return;
            }

            nuovaPos.x = Math.Max(0, Math.Min(nuovaPos.x, pnlAreaGioco.Width - pnlPuffo.Width));
            nuovaPos.y = Math.Max(0, Math.Min(nuovaPos.y, pnlAreaGioco.Height - pnlPuffo.Height));

            posPuffo = nuovaPos;
            pnlPuffo.Location = new Point(posPuffo.x, posPuffo.y);

            ControllaColtisione();
        }

        void ControllaColtisione()
        {
            Rectangle rPuffo = new Rectangle(posPuffo.x, posPuffo.y, pnlPuffo.Width, pnlPuffo.Height);
            Rectangle rCasetta = new Rectangle(posCassetta.x, posCassetta.y, pnlCassetta.Width, pnlCassetta.Height);

            if (rPuffo.IntersectsWith(rCasetta))
            {
                punteggio += 10;
                lblPunteggio.Text = "Punteggio: " + punteggio;

                posCassetta = NuovaPosizioneCasuale();
                pnlCassetta.Location = new Point(posCassetta.x, posCassetta.y);
            }
        }

        Punto NuovaPosizioneCasuale()
        {
            int maxX = pnlAreaGioco.Width - pnlCassetta.Width;
            int maxY = pnlAreaGioco.Height - pnlCassetta.Height;
            return new Punto(rnd.Next(0, maxX), rnd.Next(0, maxY));
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
