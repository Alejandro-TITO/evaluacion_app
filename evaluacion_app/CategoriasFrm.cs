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
using System.Data.SqlClient;

namespace evaluacion_app
{
    public partial class CategoriasFrm : Form
    {
        int Categoria_id = 0;
        public CategoriasFrm()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text;

            bool resultado = false;
            if (Categoria_id == 0)
            {
                resultado = Categoria.Crear(nombre);
            }
            else
            {
                resultado = Categoria.Editar(Categoria_id, nombre);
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
            Categoria_id = 0;
            txtNombre.Focus();
        }
    

        private void CategoriasFrm_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = Categoria.Obtener();
            if (dataGridView1.Columns.Count > 0)
            {
                dataGridView1.Columns["id"].Visible = false;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["id"].Value.ToString());
            bool resultado = Categoria.Eliminar(id);
            if (resultado)
            {
                MessageBox.Show("Categoria eliminado");
            }
            dataGridView1.DataSource = Autore.Obtener();
            Limpiar();

        }
    }
}
