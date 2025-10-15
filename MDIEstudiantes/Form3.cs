using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MDIEstudiantes
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
            PrepararGrid();
        }

        private void PrepararGrid()
        {
            dgvDatos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDatos.AllowUserToAddRows = false;
            dgvDatos.AllowUserToDeleteRows = false;
            dgvDatos.ReadOnly = true;

            if (dgvDatos.Columns.Count == 0)
            {
                dgvDatos.Columns.Add("colAsig", "Asignatura");
                dgvDatos.Columns.Add("colNota", "Nota");
            }
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            CargarCombo();
        }

        private void CargarCombo()
        {
            cmbEstudiante.DataSource = null;

            var lista = DatosCompartidos.Estudiantes
                        .OrderBy(e => e.Carnet)
                        .ToList();

            cmbEstudiante.DisplayMember = nameof(Estudiante.ToString);
            cmbEstudiante.ValueMember = nameof(Estudiante.Carnet);
            cmbEstudiante.DataSource = lista;

            if (lista.Count == 0)
            {
                MessageBox.Show("No hay estudiantes registrados.");
                LimpiarDetalle();
            }
            else
            {
                cmbEstudiante.SelectedIndexChanged -= cmbEstudiante_SelectedIndexChanged;
                cmbEstudiante.SelectedIndex = 0;
                cmbEstudiante.SelectedIndexChanged += cmbEstudiante_SelectedIndexChanged;
                MostrarSeleccionado();
            }
        }

        private void cmbEstudiante_SelectedIndexChanged(object sender, EventArgs e)
        {
            MostrarSeleccionado();
        }

        private void MostrarSeleccionado()
        {
            if (cmbEstudiante.SelectedItem is Estudiante est)
            {
                txtCarnet.Text = est.Carnet;
                txtNombre.Text = est.Nombre;

                dgvDatos.Rows.Clear();
                foreach (var a in est.Asignaturas)
                    dgvDatos.Rows.Add(a.Nombre, a.Nota);
            }
            else
            {
                LimpiarDetalle();
            }
        }

        private void LimpiarDetalle()
        {
            txtCarnet.Text = "";
            txtNombre.Text = "";
            dgvDatos.Rows.Clear();
        }
    }
}
