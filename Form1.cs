using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace joob
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

         conexion bd = new conexion();

             string nombre = txtUsuario.Text;
                  string correo = txtCorreo.Text;
      string contra = txtPassword.Text;

      
                  int resultado = bd.RegistrarUsuario(nombre, correo, contra);

            if (resultado>0)
            {
                MessageBox.Show("¡Usuario registrado con éxito!");
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
        private void CentrarPanel()
        {
            panel1.Left = (this.ClientSize.Width - panel1.Width) / 2;
            panel1.Top = (this.ClientSize.Height - panel1.Height) / 2;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CentrarPanel();
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            CentrarPanel();
        }
    }
}
