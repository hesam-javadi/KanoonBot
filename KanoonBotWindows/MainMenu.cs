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
            ExcelBuilderForm excelBuilderForm = new ExcelBuilderForm(this);
            excelBuilderForm.Show();
            this.Hide();
        }
    }
}
