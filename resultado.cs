using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GRUPO_5_QUIZ
{
    public partial class resultado : Form
    {
        pontos p = new pontos();
        public resultado()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int c = p.CERTO;
            int er = p.ERRO;
            label4.Text = Convert.ToString(c);
            label5.Text = Convert.ToString(er);

        }

        private void REINICIAR_Click(object sender, EventArgs e)
        {
            Form1 p = new Form1();
            p.Show();
            this.Hide();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}
