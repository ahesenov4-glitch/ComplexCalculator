namespace ComplexCalc
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void b9_Click(object sender, EventArgs e)
        {
            richTextBox1.Text += b9.Text;
        }

        private void b1_Click(object sender, EventArgs e)
        {
            richTextBox1.Text += b1.Text;
        }

        private void b2_Click(object sender, EventArgs e)
        {
            richTextBox1.Text += b2.Text;
        }

        private void b3_Click(object sender, EventArgs e)
        {
            richTextBox1.Text += b3.Text;
        }

        private void b4_Click(object sender, EventArgs e)
        {
            richTextBox1.Text += b4.Text;
        }

        private void b5_Click(object sender, EventArgs e)
        {
            richTextBox1.Text += b5.Text;
        }

        private void b6_Click(object sender, EventArgs e)
        {
            richTextBox1.Text += b6.Text;
        }

        private void b7_Click(object sender, EventArgs e)
        {
            richTextBox1.Text += b7.Text;
        }

        private void b8_Click(object sender, EventArgs e)
        {
            richTextBox1.Text += b8.Text;
        }

        private void b0_Click(object sender, EventArgs e)
        {
            richTextBox1.Text += b0.Text;
        }

        private void bDot_Click(object sender, EventArgs e)
        {
            richTextBox1.Text += bDot.Text;
        }

        private void bC_Click(object sender, EventArgs e)
        {
            richTextBox1.Text = richTextBox1.Text.Remove(richTextBox1.Text.Length - 1);
        }

        private void bCe_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();
        }
    }
}
