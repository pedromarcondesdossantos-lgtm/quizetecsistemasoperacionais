namespace GRUPO_5_QUIZ
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            pergunta1 p1 = new pergunta1();
            p1.Show();
            this.Hide();



        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
