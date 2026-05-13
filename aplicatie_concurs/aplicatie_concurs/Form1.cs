namespace aplicatie_concurs
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void select_Click(object sender, EventArgs e)
        {
            if (neorientat.Checked == false && orientat.Checked == false)
                MessageBox.Show("Te rugam sa selectezi tipul de graf inainte de a continua!", "Ups! Ceva nu a mers bine!");
            else
            {
                if (neorientat.Checked == true)
                {
                    this.Hide();
                    Form2 frmUrmator = new Form2(false);
                    frmUrmator.ShowDialog();
                    this.Show();
                }
                else if (orientat.Checked == true)
                {
                    this.Hide();
                    Form2 frmUrmator = new Form2(true);
                    frmUrmator.ShowDialog();
                    this.Show();
                }
            }
        }
    }
}
