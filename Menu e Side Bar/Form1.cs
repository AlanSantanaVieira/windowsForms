using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Menu_e_Side_Bar
{
    public partial class Menu : Form
    {
        public Menu()
        {
            InitializeComponent();
            //oculta os painéis ao iniciar
            panel1.Visible = false;
            panel2.Visible = false;
        }



        private void cadastroToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void DadosPessoais_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Menu_Load(object sender, EventArgs e)
        {

        }

        private void pessoasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
            panel1.Visible = true;
            panel2.Visible = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            panel1.Visible=false;
            panel2.Visible=true;
        }

        private void button2_Click(object sender, EventArgs e)
        {

            panel2.Visible = false;
            panel1.Visible = false;
            
        }
    }
}
