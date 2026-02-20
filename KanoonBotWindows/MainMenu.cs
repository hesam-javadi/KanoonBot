namespace KanoonBotWindows
{
    public partial class MainMenu : Form
    {
        public MainMenu()
        {
            InitializeComponent();
        }

        private void ReportGeneratorButton_Click(object sender, EventArgs e)
        {
            StartWindows startWindows = new StartWindows(this);
            startWindows.Show();
            this.Hide();
        }

        private void ExcelBuilderButton_Click(object sender, EventArgs e)
        {
            // TODO: Implement Excel Builder feature
            MessageBox.Show("این ویژگی به زودی اضافه خواهد شد.", "ربات اکسل ساز", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
