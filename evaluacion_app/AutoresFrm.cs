using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using evaluacion_app.Modelos;
using System.Web;

namespace evaluacion_app
{
    public partial class AutoresFrm : Form
    {
        int Autor_id = 0;
        public AutoresFrm()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void AutoresFrm_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource= Autore.Obtener();
            if (dataGridView1.Columns.Count>0)
            {
                dataGridView1.Columns["id"].Visible = false;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string nombres = txtNombre.Text;
            string apellidos = txtApellido.Text;
            string fecha_nacimiento = txtFechan.Text;
            string pais = txtPais.Text;
            string biografia = txtBiog.Text;
            bool resultado = false;
            if (Autor_id== 0)
            {
                resultado = Autore.Crear(nombres, apellidos, fecha_nacimiento, pais, biografia);
            }
            else
            {
                resultado = Autore.Editar(Autor_id, nombres, apellidos, fecha_nacimiento, pais, biografia);
            }
            if (resultado)
            {
                MessageBox.Show("Operación exitosa");
            }
            dataGridView1.DataSource = Autore.Obtener();
            Limpiar(); 
        }
        private void Limpiar()
        {
           txtNombre.Clear();
            txtApellido.Clear();
            txtFechan.Clear();
            txtPais.Clear();
            txtBiog.Clear();
            Autor_id = 0;
            txtNombre.Focus();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            txtNombre.Text = dataGridView1.CurrentRow.Cells["nombres"].Value.ToString();
            txtApellido.Text = dataGridView1.CurrentRow.Cells["apellidos"].Value.ToString();
            txtFechan.Text = dataGridView1.CurrentRow.Cells["fecha_nacimiento"].Value.ToString();
            txtPais.Text = dataGridView1.CurrentRow.Cells["pais"].Value.ToString();
            txtBiog.Text = dataGridView1.CurrentRow.Cells["biografia"].Value.ToString();
            Autor_id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["id"].Value.ToString());
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["id"].Value.ToString());
            bool resultado = Autore.Eliminar(id);
            if (resultado)
            {
                MessageBox.Show("Autor eliminado");
            }
            dataGridView1.DataSource = Autore.Obtener();
            Limpiar();
        }
    }
}
