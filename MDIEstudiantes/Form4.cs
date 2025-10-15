using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace MDIEstudiantes
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
            this.Load += Form4_Load;
        }

        private void Form4_Load(object sender, EventArgs e)
        {

            chart1.Series.Clear();
            chart1.ChartAreas.Clear();

            var area = new ChartArea("Area");
            area.AxisX.Interval = 1;
            area.AxisX.Title = "Estudiante";
            area.AxisY.Title = "Promedio";
            area.AxisY.Minimum = 0;
            area.AxisY.Maximum = 100;
            chart1.ChartAreas.Add(area);

            var serie = new Series("Promedios");
            serie.ChartType = SeriesChartType.Column;
            serie.IsValueShownAsLabel = true;

            var top = DatosCompartidos.Estudiantes
                        .OrderByDescending(est => est.Promedio)
                        .Take(5)
                        .ToList();

            foreach (var est in top)
            {
                    int idx = serie.Points.AddY(est.Promedio);   // índice del punto agregado
                    var point = serie.Points[idx];               // ahora sí, el DataPoint

                    point.AxisLabel = est.Carnet;
                    point.ToolTip = $"{est.Nombre}\nPromedio: {est.Promedio:F2}";
                    point.Label = $"{est.Promedio:F2}";
                

            }

            chart1.Series.Add(serie);
            chart1.Titles.Clear();
            chart1.Titles.Add("Mejores Promedios de Estudiantes");
        }
    }
}