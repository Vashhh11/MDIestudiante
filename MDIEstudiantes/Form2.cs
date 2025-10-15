using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MDIEstudiantes
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
            ConfigurarGrid(); 
        }

        private void ConfigurarGrid()
        {

            if (dgvAsignaturas1.Columns.Count == 0)
            {
                dgvAsignaturas1.AllowUserToAddRows = true;
                dgvAsignaturas1.AllowUserToDeleteRows = true;
                dgvAsignaturas1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvAsignaturas1.Columns.Add("colAsignatura", "Asignatura");
                dgvAsignaturas1.Columns.Add("colNota", "Nota Final");
            }
        }

        private bool TryConstruirEstudiante(out Estudiante estudiante, out string error)
        {
            estudiante = null;
            error = null;

            string carnet = txtCarnet.Text?.Trim();
            string nombre = txtNombre.Text?.Trim();

            if (string.IsNullOrWhiteSpace(carnet))
            {
                error = "El carnet es obligatorio.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(nombre))
            {
                error = "El nombre es obligatorio.";
                return false;
            }

            var nuevo = new Estudiante
            {
                Carnet = carnet,
                Nombre = nombre
            };

            foreach (DataGridViewRow fila in dgvAsignaturas1.Rows)
            {
                if (fila.IsNewRow) continue;

                string asig = fila.Cells[0].Value?.ToString()?.Trim();
                string sNota = fila.Cells[1].Value?.ToString()?.Trim();

                // Fila vacía → la saltamos
                if (string.IsNullOrWhiteSpace(asig) && string.IsNullOrWhiteSpace(sNota))
                    continue;

                if (string.IsNullOrWhiteSpace(asig))
                {
                    error = "Hay una fila con nota pero sin nombre de asignatura.";
                    return false;
                }

                if (!double.TryParse(sNota, NumberStyles.Any, CultureInfo.InvariantCulture, out double nota))
                {
                    error = $"La nota de '{asig}' no es numérica.";
                    return false;
                }
                if (nota < 0 || nota > 100)
                {
                    error = $"La nota de '{asig}' debe estar entre 0 y 100.";
                    return false;
                }

                nuevo.Asignaturas.Add(new Asignatura { Nombre = asig, Nota = nota });
            }

            estudiante = nuevo;
            return true;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!TryConstruirEstudiante(out var est, out var error))
            {
                MessageBox.Show(error, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var existente = DatosCompartidos.BuscarPorCarnet(est.Carnet);

            if (existente == null)
            {
                // agregar nuevo
                DatosCompartidos.Estudiantes.Add(est);
                MessageBox.Show("Estudiante guardado.", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                // actualizar 
                existente.Nombre = est.Nombre;
                existente.Asignaturas = est.Asignaturas;
                MessageBox.Show("Estudiante actualizado.", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            this.Close();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
        
        }
    }
}