namespace LabelAndGoogleLikeForm
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void lst_montant_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch(lst_montant?.SelectedItem?.ToString())
            {
                case "1":
                    l_comment.Text = "OK";
                    break;
                case "10":
                    l_comment.Text = "Cool";
                    break;
                case "100":
                    l_comment.Text = "Waow";
                    break;
                case "1000":
                    l_comment.Text = "Génial";
                    break;
                default:
                    l_comment.Text = ".";
                    break;
            }
        }

        private void b_confirmer_Click(object sender, EventArgs e)
        {
            l_remerciement.Text = "Merci pour votre don de " + lst_montant.SelectedItem + " € !";
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
