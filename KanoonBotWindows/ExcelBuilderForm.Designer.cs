namespace KanoonBotWindows
{
    partial class ExcelBuilderForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            BookBorrowThisYearButton = new Button();
            BookBorrowLastYearButton = new Button();
            MemberThisYearButton = new Button();
            MemberLastYearButton = new Button();
            StartButton = new Button();
            BookBorrowThisYearLabel = new Label();
            BookBorrowLastYearLabel = new Label();
            MemberThisYearLabel = new Label();
            MemberLastYearLabel = new Label();
            label1 = new Label();
            label2 = new Label();
            openFileDialog = new OpenFileDialog();
            SuspendLayout();
            // 
            // BookBorrowThisYearButton
            // 
            BookBorrowThisYearButton.BackColor = Color.LightBlue;
            BookBorrowThisYearButton.Font = new Font("IRANSansWebFaNum", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BookBorrowThisYearButton.Location = new Point(59, 100);
            BookBorrowThisYearButton.Name = "BookBorrowThisYearButton";
            BookBorrowThisYearButton.Size = new Size(200, 40);
            BookBorrowThisYearButton.TabIndex = 0;
            BookBorrowThisYearButton.Text = "گزارش امانت کتاب امسال";
            BookBorrowThisYearButton.UseVisualStyleBackColor = false;
            BookBorrowThisYearButton.Click += BookBorrowThisYearButton_Click;
            // 
            // BookBorrowLastYearButton
            // 
            BookBorrowLastYearButton.BackColor = Color.LightBlue;
            BookBorrowLastYearButton.Font = new Font("IRANSansWebFaNum", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BookBorrowLastYearButton.Location = new Point(59, 160);
            BookBorrowLastYearButton.Name = "BookBorrowLastYearButton";
            BookBorrowLastYearButton.Size = new Size(200, 40);
            BookBorrowLastYearButton.TabIndex = 1;
            BookBorrowLastYearButton.Text = "گزارش امانت کتاب پارسال";
            BookBorrowLastYearButton.UseVisualStyleBackColor = false;
            BookBorrowLastYearButton.Click += BookBorrowLastYearButton_Click;
            // 
            // MemberThisYearButton
            // 
            MemberThisYearButton.BackColor = Color.LightGreen;
            MemberThisYearButton.Font = new Font("IRANSansWebFaNum", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            MemberThisYearButton.Location = new Point(59, 220);
            MemberThisYearButton.Name = "MemberThisYearButton";
            MemberThisYearButton.Size = new Size(200, 40);
            MemberThisYearButton.TabIndex = 2;
            MemberThisYearButton.Text = "گزارش اعضا امسال";
            MemberThisYearButton.UseVisualStyleBackColor = false;
            MemberThisYearButton.Click += MemberThisYearButton_Click;
            // 
            // MemberLastYearButton
            // 
            MemberLastYearButton.BackColor = Color.LightGreen;
            MemberLastYearButton.Font = new Font("IRANSansWebFaNum", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            MemberLastYearButton.Location = new Point(59, 280);
            MemberLastYearButton.Name = "MemberLastYearButton";
            MemberLastYearButton.Size = new Size(200, 40);
            MemberLastYearButton.TabIndex = 3;
            MemberLastYearButton.Text = "گزارش اعضا پارسال";
            MemberLastYearButton.UseVisualStyleBackColor = false;
            MemberLastYearButton.Click += MemberLastYearButton_Click;
            // 
            // StartButton
            // 
            StartButton.BackColor = Color.SpringGreen;
            StartButton.Font = new Font("IRANSansWebFaNum", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            StartButton.Location = new Point(130, 350);
            StartButton.Name = "StartButton";
            StartButton.Size = new Size(282, 50);
            StartButton.TabIndex = 4;
            StartButton.Text = "شروع";
            StartButton.UseVisualStyleBackColor = false;
            StartButton.Click += StartButton_Click;
            // 
            // BookBorrowThisYearLabel
            // 
            BookBorrowThisYearLabel.AutoSize = true;
            BookBorrowThisYearLabel.Font = new Font("IRANSansFaNum", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BookBorrowThisYearLabel.Location = new Point(280, 110);
            BookBorrowThisYearLabel.Name = "BookBorrowThisYearLabel";
            BookBorrowThisYearLabel.RightToLeft = RightToLeft.Yes;
            BookBorrowThisYearLabel.Size = new Size(200, 20);
            BookBorrowThisYearLabel.TabIndex = 5;
            BookBorrowThisYearLabel.Text = "فایلی انتخاب نشده";
            // 
            // BookBorrowLastYearLabel
            // 
            BookBorrowLastYearLabel.AutoSize = true;
            BookBorrowLastYearLabel.Font = new Font("IRANSansFaNum", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BookBorrowLastYearLabel.Location = new Point(280, 170);
            BookBorrowLastYearLabel.Name = "BookBorrowLastYearLabel";
            BookBorrowLastYearLabel.RightToLeft = RightToLeft.Yes;
            BookBorrowLastYearLabel.Size = new Size(200, 20);
            BookBorrowLastYearLabel.TabIndex = 6;
            BookBorrowLastYearLabel.Text = "فایلی انتخاب نشده";
            // 
            // MemberThisYearLabel
            // 
            MemberThisYearLabel.AutoSize = true;
            MemberThisYearLabel.Font = new Font("IRANSansFaNum", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            MemberThisYearLabel.Location = new Point(280, 230);
            MemberThisYearLabel.Name = "MemberThisYearLabel";
            MemberThisYearLabel.RightToLeft = RightToLeft.Yes;
            MemberThisYearLabel.Size = new Size(200, 20);
            MemberThisYearLabel.TabIndex = 7;
            MemberThisYearLabel.Text = "فایلی انتخاب نشده";
            // 
            // MemberLastYearLabel
            // 
            MemberLastYearLabel.AutoSize = true;
            MemberLastYearLabel.Font = new Font("IRANSansFaNum", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            MemberLastYearLabel.Location = new Point(280, 290);
            MemberLastYearLabel.Name = "MemberLastYearLabel";
            MemberLastYearLabel.RightToLeft = RightToLeft.Yes;
            MemberLastYearLabel.Size = new Size(200, 20);
            MemberLastYearLabel.TabIndex = 8;
            MemberLastYearLabel.Text = "فایلی انتخاب نشده";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("IRANSansFaNum", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(150, 30);
            label1.Name = "label1";
            label1.RightToLeft = RightToLeft.Yes;
            label1.Size = new Size(262, 26);
            label1.TabIndex = 9;
            label1.Text = "لطفا فایل‌های اکسل را انتخاب کنید:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("IRANSansFaNum", 8F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Gray;
            label2.Location = new Point(100, 60);
            label2.Name = "label2";
            label2.RightToLeft = RightToLeft.Yes;
            label2.Size = new Size(362, 20);
            label2.TabIndex = 10;
            label2.Text = "توجه: ردیف اول نادیده گرفته می‌شود و ردیف دوم باید شامل هدرها باشد";
            // 
            // openFileDialog
            // 
            openFileDialog.Filter = "Excel Files|*.xlsx;*.xls";
            openFileDialog.Title = "انتخاب فایل اکسل";
            // 
            // ExcelBuilderForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(549, 450);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(MemberLastYearLabel);
            Controls.Add(MemberThisYearLabel);
            Controls.Add(BookBorrowLastYearLabel);
            Controls.Add(BookBorrowThisYearLabel);
            Controls.Add(StartButton);
            Controls.Add(MemberLastYearButton);
            Controls.Add(MemberThisYearButton);
            Controls.Add(BookBorrowLastYearButton);
            Controls.Add(BookBorrowThisYearButton);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            MaximizeBox = false;
            Name = "ExcelBuilderForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ربات اکسل ساز";
            FormClosing += ExcelBuilderForm_FormClosing;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button BookBorrowThisYearButton;
        private Button BookBorrowLastYearButton;
        private Button MemberThisYearButton;
        private Button MemberLastYearButton;
        private Button StartButton;
        private Label BookBorrowThisYearLabel;
        private Label BookBorrowLastYearLabel;
        private Label MemberThisYearLabel;
        private Label MemberLastYearLabel;
        private Label label1;
        private Label label2;
        private OpenFileDialog openFileDialog;
    }
}
