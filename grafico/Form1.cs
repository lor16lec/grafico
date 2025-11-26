using System;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace grafico
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // ----------------------------
            // PARAMETRI CURVA DOMANDA
            // ----------------------------
            double B2 = 90;   // intercetta
            double B3 = 4;    // coeff. angolare

            // ----------------------------
            // PARAMETRI CURVA OFFERTA
            // ----------------------------
            double C1 = 10;     // intercetta
            double C2 = 0.01;   // coefficiente
            double C3 = 3;      // esponente

            // Pulizia grafico
            chart1.Series.Clear();
            chart1.ChartAreas[0].AxisX.Title = "Quantità";
            chart1.ChartAreas[0].AxisY.Title = "Prezzo";
            chart1.Titles.Clear();
            chart1.Titles.Add("Domanda e Offerta - Prezzo di Equilibrio");

            // Serie DOMANDA
            Series domanda = new Series("Domanda");
            domanda.ChartType = SeriesChartType.Line;
            domanda.Color = Color.Green;
            domanda.BorderWidth = 3;

            // Serie OFFERTA
            Series offerta = new Series("Offerta");
            offerta.ChartType = SeriesChartType.Line;
            offerta.Color = Color.Blue;
            offerta.BorderWidth = 3;

            // Aggiunta al grafico
            chart1.Series.Add(domanda);
            chart1.Series.Add(offerta);

            // -----------------------------------
            // CALCOLO CURVE PER q=0 → 20
            // -----------------------------------
            for (int q = 0; q <= 20; q++)
            {
                // formula domanda: d = B2 - B3·q
                double d = B2 - (B3 * q);

                // formula offerta: o = C1 + C2·q^C3
                double o = C1 + (C2 * Math.Pow(q, C3));

                domanda.Points.AddXY(q, d);
                offerta.Points.AddXY(q, o);
            }
        }
    }
}

