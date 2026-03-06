namespace Zadanie_8
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            label1.Text = "Задание выполнено!";
            label1.ForeColor = System.Drawing.Color.Green;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            label1.Text = "Задание не выполнено! Нажмите на кнопку 1";
            label1.ForeColor = System.Drawing.Color.Red;
        }
    }
}
