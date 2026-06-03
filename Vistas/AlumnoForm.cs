using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using ClasesBase.service;

namespace Vistas
{
    public partial class AlumnoForm : Form
    {
        public AlumnoForm()
        {
            InitializeComponent();
        }


        private void AlumnoForm_Load(object sender, EventArgs e)
        {

            dataGridView1.DataSource = AlumnoService.CargarBd();
        }


        private void btnAgregar_Click(object sender, EventArgs e)
        {
            MessageBox.Show("COMPROBANDO MENSAJE..");

            string nombre = textNombre.Text;
            string apellido = textApelllido.Text;

            AlumnoService.CargarBaseDeDatos(nombre,apellido);
            AlumnoForm_Load(sender,  e);

        }


    }
}
