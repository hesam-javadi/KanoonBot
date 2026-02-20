namespace KanoonBotWindows
{
    partial class StartWindows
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
            searchText = new TextBox();
            label1 = new Label();
            button1 = new Button();
            label2 = new Label();
            FromDate = new TextBox();
            label3 = new Label();
            ToDate = new TextBox();
            SuspendLayout();
            // 
            // searchText
            // 
            searchText.Location = new Point(59, 78);
            searchText.Name = "searchText";
            searchText.RightToLeft = RightToLeft.Yes;
            searchText.Size = new Size(432, 27);
            searchText.TabIndex = 0;
            searchText.KeyDown += searchText_KeyDown;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("IRANSansFaNum", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(407, 37);
            label1.Name = "label1";
            label1.RightToLeft = RightToLeft.Yes;
            label1.Size = new Size(90, 24);
            label1.TabIndex = 0;
            label1.Text = "متن جستجو:";
            label1.Click += label1_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.SpringGreen;
            button1.Font = new Font("IRANSansWebFaNum", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.Location = new Point(130, 253);
            button1.Name = "button1";
            button1.Size = new Size(282, 44);
            button1.TabIndex = 3;
            button1.Text = "شروع";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("IRANSansFaNum", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(433, 130);
            label2.Name = "label2";
            label2.RightToLeft = RightToLeft.Yes;
            label2.Size = new Size(58, 24);
            label2.TabIndex = 0;
            label2.Text = "از تاریخ:";
            label2.Click += label2_Click;
            // 
            // FromDate
            // 
            FromDate.Location = new Point(276, 167);
            FromDate.Name = "FromDate";
            FromDate.PlaceholderText = "مثلا: 1402/12/25";
            FromDate.RightToLeft = RightToLeft.Yes;
            FromDate.Size = new Size(215, 27);
            FromDate.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("IRANSansFaNum", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(216, 130);
            label3.Name = "label3";
            label3.RightToLeft = RightToLeft.Yes;
            label3.Size = new Size(59, 24);
            label3.TabIndex = 0;
            label3.Text = "تا تاریخ:";
            // 
            // ToDate
            // 
            ToDate.Location = new Point(59, 167);
            ToDate.Name = "ToDate";
            ToDate.PlaceholderText = "مثلا: 1403/12/25";
            ToDate.RightToLeft = RightToLeft.Yes;
            ToDate.Size = new Size(215, 27);
            ToDate.TabIndex = 2;
            ToDate.TextChanged += ToDateTextChanged;
            // 
            // StartWindows
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(549, 381);
            Controls.Add(ToDate);
            Controls.Add(label3);
            Controls.Add(FromDate);
            Controls.Add(label2);
            Controls.Add(button1);
            Controls.Add(label1);
            Controls.Add(searchText);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            MaximizeBox = false;
            Name = "StartWindows";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "شروع";
            Load += Form1_Load;
            FormClosing += StartWindows_FormClosing;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox searchText;
        private Label label1;
        private Button button1;
        private Label label2;
        private TextBox FromDate;
        private Label label3;
        private TextBox ToDate;
    }
}
