namespace TouchTypingTrainer
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.ButtWriteMode.Visible = false;
            this.ButtClickMode.Visible = false;
            this.ButtOptions.Visible = false;
            this.ButtExit.Visible = false;
            this.ButtStart.Visible = true;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void Exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (textBox1.Text[0] == TextToPrint.Text[0])
            {
                textBox1.Text = null;
                //TextPrinted.Text.
            }
        }
    }
}
