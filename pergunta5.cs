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
    public partial class pergunta5 : Form
    {pontos pt = new pontos();
        public pergunta5()
        {
            InitializeComponent();
        }

        private void pergunta5_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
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

                resultado p = new resultado();
                p.Show();
                this.Hide();
            }
        }
    }
}
