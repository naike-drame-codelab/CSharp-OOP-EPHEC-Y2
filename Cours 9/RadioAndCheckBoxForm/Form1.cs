namespace RadioAndCheckBoxForm
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void g_selectionPlat_OnCheckedChanged(object sender, EventArgs e)
        {
            foreach(RadioButton rb in g_selectionPlat.Controls)
            {
                if (rb.Checked)
                {
                    l_messageChoix.Text = $"{rb.Text}";
                    break;
                }
            }
        }
    }
}
