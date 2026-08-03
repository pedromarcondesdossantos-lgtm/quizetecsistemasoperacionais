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
    public partial class pergunta4 : Form
    {
        pontos pt = new pontos();
        public pergunta4()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            {
                if (radioButton4.Checked == true)
                {
                    MessageBox.Show("Resposta correta!");
                    pt.CERTO = pt.CERTO + 1;
                }

                else
                {
                    MessageBox.Show("Resposta incorreta!");
                    pt.ERRO = pt.ERRO + 1;
                }

                pergunta5 p = new pergunta5();
                p.Show();
                this.Hide();
            }
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
