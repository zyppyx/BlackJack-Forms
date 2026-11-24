namespace BLACKJACK_FORMS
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

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            bot botscreen = new bot();
            botscreen.Show();
            this.Hide();
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void online_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Em desenvolvimento, aguarde a próxima atualização.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
