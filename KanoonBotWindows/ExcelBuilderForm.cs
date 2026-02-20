namespace KanoonBotWindows
{
    public partial class ExcelBuilderForm : Form
    {
        private MainMenu _mainMenu;
        private string _bookBorrowThisYearPath = "";
        private string _bookBorrowLastYearPath = "";
        private string _memberThisYearPath = "";
        private string _memberLastYearPath = "";

        public ExcelBuilderForm(MainMenu mainMenu)
        {
            InitializeComponent();
            _mainMenu = mainMenu;
        }

        private void BookBorrowThisYearButton_Click(object sender, EventArgs e)
        {
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                _bookBorrowThisYearPath = openFileDialog.FileName;
                BookBorrowThisYearLabel.Text = Path.GetFileName(_bookBorrowThisYearPath);
                BookBorrowThisYearLabel.ForeColor = Color.Green;
            }
        }

        private void BookBorrowLastYearButton_Click(object sender, EventArgs e)
        {
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                _bookBorrowLastYearPath = openFileDialog.FileName;
                BookBorrowLastYearLabel.Text = Path.GetFileName(_bookBorrowLastYearPath);
                BookBorrowLastYearLabel.ForeColor = Color.Green;
            }
        }

        private void MemberThisYearButton_Click(object sender, EventArgs e)
        {
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                _memberThisYearPath = openFileDialog.FileName;
                MemberThisYearLabel.Text = Path.GetFileName(_memberThisYearPath);
                MemberThisYearLabel.ForeColor = Color.Green;
            }
        }

        private void MemberLastYearButton_Click(object sender, EventArgs e)
        {
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                _memberLastYearPath = openFileDialog.FileName;
                MemberLastYearLabel.Text = Path.GetFileName(_memberLastYearPath);
                MemberLastYearLabel.ForeColor = Color.Green;
            }
        }

        private void StartButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_bookBorrowThisYearPath))
            {
                MessageBox.Show("مهتاب جان لطفا فایل گزارش امانت کتاب امسال رو انتخاب کن.", "فایل انتخاب نشده", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(_bookBorrowLastYearPath))
            {
                MessageBox.Show("مهتاب جان لطفا فایل گزارش امانت کتاب پارسال رو انتخاب کن.", "فایل انتخاب نشده", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(_memberThisYearPath))
            {
                MessageBox.Show("مهتاب جان لطفا فایل گزارش اعضا امسال رو انتخاب کن.", "فایل انتخاب نشده", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(_memberLastYearPath))
            {
                MessageBox.Show("مهتاب جان لطفا فایل گزارش اعضا پارسال رو انتخاب کن.", "فایل انتخاب نشده", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ExcelBuilderProcess processForm = new ExcelBuilderProcess(
                _bookBorrowThisYearPath,
                _bookBorrowLastYearPath,
                _memberThisYearPath,
                _memberLastYearPath,
                _mainMenu);
            processForm.Show();
            this.Hide();
        }

        private void ExcelBuilderForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_mainMenu != null && !_mainMenu.IsDisposed)
            {
                _mainMenu.Show();
            }
        }
    }
}
