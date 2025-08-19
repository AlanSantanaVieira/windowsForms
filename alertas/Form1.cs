using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Channels;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace alertas
{
    public partial class Alertas : Form
    {
        public Alertas()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnAlertaSimples_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Essa é uma mensagem simples", "Com um título");
        }

        private void btnAlertaRobusto_Click(object sender, EventArgs e)
        {
            DialogResult resopsta = MessageBox.Show("Vamos programar um sistema?", 
                                                    "Título aqui",
                                                    MessageBoxButtons.YesNo,                
                                                    MessageBoxIcon.Question);
            if(resopsta == DialogResult.Yes)
            {
                MessageBox.Show("Respondeu que sim", "Sim");
            }else if(resopsta == DialogResult.No)
            {
                MessageBox.Show("Respondeu que não", "Não");
            }

        }
    }
}
