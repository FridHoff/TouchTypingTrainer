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
            this.WriteMode.Visible = false;
            this.ClickMode.Visible = false;
            this.Options.Visible = false;
            this.Exit.Visible = false;
        }
    }
}
