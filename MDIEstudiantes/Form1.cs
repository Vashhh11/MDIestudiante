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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

        }

        private void btnForm2_Click(object sender, EventArgs e)
        {
            // verificar 
            Form2 form2Abierto = null;

            foreach (Form hijo in this.MdiChildren)
            {
                if (hijo is Form2)
                {
                    form2Abierto = (Form2)hijo;
                    break;
                }
            }

            if (form2Abierto == null)
            {
                // si no, lo crwa
                Form2 nuevoForm2 = new Form2();
                nuevoForm2.MdiParent = this;
                nuevoForm2.Show();
            }
            else
            {
                // si ya esta abierto
                form2Abierto.BringToFront();
                form2Abierto.Activate();
            }
        }

        private void btnForm3_Click(object sender, EventArgs e)
        {
            Form3 form3Abierto = null;

            foreach (Form hijo in this.MdiChildren)
            {
                if (hijo is Form3)
                {
                    form3Abierto = (Form3)hijo;
                    break;
                }
            }

            if (form3Abierto == null)
            {
                Form3 nuevoForm3 = new Form3();
                nuevoForm3.MdiParent = this;
                nuevoForm3.Show();
            }
            else
            {
                form3Abierto.BringToFront();
                form3Abierto.Activate();
            }
        }

        private void btnForm4_Click(object sender, EventArgs e)
        {
            Form4 form4Abierto = null;

            foreach (Form hijo in this.MdiChildren)
            {
                if (hijo is Form4)
                {
                    form4Abierto = (Form4)hijo;
                    break;
                }
            }

            if (form4Abierto == null)
            {
                Form4 nuevoForm4 = new Form4();
                nuevoForm4.MdiParent = this;
                nuevoForm4.Show();
            }
            else
            {
                form4Abierto.BringToFront();
                form4Abierto.Activate();
            }
        }

    }
}
