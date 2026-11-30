namespace LoadClosingClosedForm
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            List<int> carres = new List<int>();
            for (int i = 1; i <= 20; i++)
            {
                carres.Add(i * i);
            }

            l_carresLoad.Text = string.Join(", ", carres);
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult result = MessageBox.Show("Voulez-vous vraiment fermer l'application ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.No)
            {
                e.Cancel = true;
            }

            else if (result == DialogResult.Yes)
            {
                MessageBox.Show($"Heure de fermeture : {DateTime.Now.ToShortTimeString()}.");
            }
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            MessageBox.Show("Application fermée.");
        }
    }
}
