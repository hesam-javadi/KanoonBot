namespace KanoonBotWindows
{
    partial class MainProcess
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            SearchPercentProgressBar = new ProgressBar();
            SearchPercentNumber = new Label();
            FileCreationNumber = new Label();
            FileCreationProgressBar = new ProgressBar();
            label3 = new Label();
            button1 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("IRANSansFaNum", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(495, 28);
            label1.Name = "label1";
            label1.RightToLeft = RightToLeft.Yes;
            label1.Size = new Size(98, 24);
            label1.TabIndex = 0;
            label1.Text = "درصد جستجو:";
            // 
            // SearchPercentProgressBar
            // 
            SearchPercentProgressBar.Location = new Point(87, 74);
            SearchPercentProgressBar.Margin = new Padding(3, 4, 3, 4);
            SearchPercentProgressBar.Name = "SearchPercentProgressBar";
            SearchPercentProgressBar.Size = new Size(506, 35);
            SearchPercentProgressBar.TabIndex = 1;
            // 
            // SearchPercentNumber
            // 
            SearchPercentNumber.AutoSize = true;
            SearchPercentNumber.Font = new Font("IRANSansFaNum", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            SearchPercentNumber.Location = new Point(19, 77);
            SearchPercentNumber.Name = "SearchPercentNumber";
            SearchPercentNumber.RightToLeft = RightToLeft.Yes;
            SearchPercentNumber.Size = new Size(27, 24);
            SearchPercentNumber.TabIndex = 3;
            SearchPercentNumber.Text = "0%";
            // 
            // FileCreationNumber
            // 
            FileCreationNumber.AutoSize = true;
            FileCreationNumber.Font = new Font("IRANSansFaNum", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FileCreationNumber.Location = new Point(19, 186);
            FileCreationNumber.Name = "FileCreationNumber";
            FileCreationNumber.RightToLeft = RightToLeft.Yes;
            FileCreationNumber.Size = new Size(27, 24);
            FileCreationNumber.TabIndex = 6;
            FileCreationNumber.Text = "0%";
            // 
            // FileCreationProgressBar
            // 
            FileCreationProgressBar.Location = new Point(87, 181);
            FileCreationProgressBar.Margin = new Padding(3, 4, 3, 4);
            FileCreationProgressBar.Name = "FileCreationProgressBar";
            FileCreationProgressBar.Size = new Size(506, 35);
            FileCreationProgressBar.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("IRANSansFaNum", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(440, 137);
            label3.Name = "label3";
            label3.RightToLeft = RightToLeft.Yes;
            label3.Size = new Size(153, 24);
            label3.TabIndex = 4;
            label3.Text = "درصد ساخت فایل وورد:";
            // 
            // button1
            // 
            button1.BackColor = Color.Red;
            button1.Font = new Font("IRANSansWebFaNum", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.ForeColor = SystemColors.ButtonFace;
            button1.Location = new Point(168, 262);
            button1.Margin = new Padding(3, 4, 3, 4);
            button1.Name = "button1";
            button1.Size = new Size(282, 53);
            button1.TabIndex = 7;
            button1.Text = "لغو";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // MainProcess
            // 
            AutoScaleDimensions = new SizeF(8F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(624, 359);
            Controls.Add(button1);
            Controls.Add(FileCreationNumber);
            Controls.Add(FileCreationProgressBar);
            Controls.Add(label3);
            Controls.Add(SearchPercentNumber);
            Controls.Add(SearchPercentProgressBar);
            Controls.Add(label1);
            Font = new Font("IRANSansFaNum", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Margin = new Padding(3, 4, 3, 4);
            Name = "MainProcess";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "عملیات اصلی";
            Load += MainProcess_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ProgressBar SearchPercentProgressBar;
        private Label SearchPercentNumber;
        private Label FileCreationNumber;
        private ProgressBar FileCreationProgressBar;
        private Label label3;
        private Button button1;
    }
}