using System.Globalization;

namespace KanoonBotWindows
{
    public partial class StartWindows : Form
    {
        private MainMenu _mainMenu;

        public StartWindows(MainMenu mainMenu)
        {
            InitializeComponent();
            _mainMenu = mainMenu;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            searchText.Text = searchText.Text.Trim();
            if (string.IsNullOrWhiteSpace(searchText.Text))
            {
                MessageBox.Show("لطفا متنی را برای جستجو وارد کنید.", "فیلد اجباری", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DateTime fromDate = new DateTime(1300, 01, 01, new PersianCalendar());
            if (!string.IsNullOrWhiteSpace(FromDate.Text) &&
                !DateTime.TryParse(FromDate.Text, out fromDate))
            {
                MessageBox.Show("مقدار \"از تاریخ\" درست نیست. لطفا طبق ساختار \"25/12/1403\" واردش کنید.",
                    "مقدار نادرست", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            DateTime toDate = DateTime.Now;
            if (!string.IsNullOrWhiteSpace(ToDate.Text) &&
                !DateTime.TryParse(ToDate.Text, out toDate))
            {
                MessageBox.Show("مقدار \"تا تاریخ\" درست نیست. لطفا طبق ساختار \"25/12/1403\" واردش کنید.",
                    "مقدار نادرست", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            MainProcess mainProcess = new MainProcess(searchText.Text, fromDate, toDate, _mainMenu);
            mainProcess.Show();
            searchText.Text = "";
            FromDate.Text = "";
            ToDate.Text = "";
            this.Hide();
        }

        private void searchText_KeyDown(object sender, KeyEventArgs e)
        {
            if ((e.KeyCode & Keys.Enter) == Keys.Enter)
            {
                button1.PerformClick();
            }
        }

        private void ToDateTextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void StartWindows_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_mainMenu != null && !_mainMenu.IsDisposed)
            {
                _mainMenu.Show();
            }
        }
    }
}
