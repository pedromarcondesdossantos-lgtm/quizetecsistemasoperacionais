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
    public partial class pergunta1 : Form
    {
        pontos pt = new pontos();
        public pergunta1()
        {

            InitializeComponent();
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (radioButton3.Checked == true)
            {
                MessageBox.Show("Resposta correta!");
                pt.CERTO = pt.CERTO + 1;
            }

            else
            {
                MessageBox.Show("Resposta incorreta!");
                pt.ERRO = pt.ERRO + 1;
            }

            pergunta2 p = new pergunta2();
            p.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void pergunta1_Load(object sender, EventArgs e)
        {
            pt.CERTO = 0;
            pt.ERRO = 0;
        }
    }
}
