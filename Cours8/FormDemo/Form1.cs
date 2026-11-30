namespace FormDemo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void b_afficher_Click(object sender, EventArgs e)
        {
            string buffer = t_saisie.Text;
            if (buffer.Length > 0)
            {
                l_resultat.Text = buffer.ToUpper();
            }
            else l_resultat.Text = "Saisie vide.";

        }

        private void b_effacer_Click(object sender, EventArgs e)
        {
            t_saisie.Text = "";
        }

        private void b_messageBox_Click(object sender, EventArgs e)
        {
            DialogResult reponse;
            if (t_saisie.Text == "")
            {
                reponse = MessageBox.Show("Voulez-vous vraiment valider sans avoir saisi de texte ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (reponse == DialogResult.No)
                {
                    MessageBox.Show("Il me semblait bien.");
                }
                else
                {
                    MessageBox.Show("Ok, c'est vous qui voyez...");
                }
            }

        }

        private void t_saisie_TextChanged(object sender, EventArgs e)
        {
            l_saisieEnCours.Text = t_saisie.Text;
        }
        private void l_controle_Click(object sender, EventArgs e)
        {
            if (l_controle.ForeColor == Color.Black)
            {
                l_controle.ForeColor = Color.Red;
            }
            else
            {
                l_controle.ForeColor = Color.Black;
            }
        }

        private void b_ajouter_Click(object sender, EventArgs e)
        {
            if (t_saisie.Text != "")
            {
                textBox1.Text += t_saisie.Text + System.Environment.NewLine;
                t_saisie.Text = "";
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            MessageBox.Show("Load");
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            MessageBox.Show("FormClosing");
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            MessageBox.Show("FormClosed");
        }
    }
}
