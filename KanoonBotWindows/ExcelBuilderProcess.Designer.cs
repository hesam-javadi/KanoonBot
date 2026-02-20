namespace KanoonBotWindows
{
    partial class ExcelBuilderProcess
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
            ProgressBar = new ProgressBar();
            ProgressLabel = new Label();
            label1 = new Label();
            CancelButton = new Button();
            SuspendLayout();
            // 
            // ProgressBar
            // 
            ProgressBar.Location = new Point(87, 150);
            ProgressBar.Margin = new Padding(3, 4, 3, 4);
            ProgressBar.Name = "ProgressBar";
            ProgressBar.Size = new Size(506, 35);
            ProgressBar.TabIndex = 0;
            // 
            // ProgressLabel
            // 
            ProgressLabel.AutoSize = true;
            ProgressLabel.Font = new Font("IRANSansFaNum", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ProgressLabel.Location = new Point(19, 153);
            ProgressLabel.Name = "ProgressLabel";
            ProgressLabel.RightToLeft = RightToLeft.Yes;
            ProgressLabel.Size = new Size(27, 24);
            ProgressLabel.TabIndex = 1;
            ProgressLabel.Text = "0%";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("IRANSansFaNum", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(200, 80);
            label1.Name = "label1";
            label1.RightToLeft = RightToLeft.Yes;
            label1.Size = new Size(280, 26);
            label1.TabIndex = 2;
            label1.Text = "در حال پردازش فایل‌های اکسل...";
            // 
            // CancelButton
            // 
            CancelButton.BackColor = Color.Red;
            CancelButton.Font = new Font("IRANSansWebFaNum", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            CancelButton.ForeColor = SystemColors.ButtonFace;
            CancelButton.Location = new Point(168, 250);
            CancelButton.Margin = new Padding(3, 4, 3, 4);
            CancelButton.Name = "CancelButton";
            CancelButton.Size = new Size(282, 53);
            CancelButton.TabIndex = 3;
            CancelButton.Text = "لغو";
            CancelButton.UseVisualStyleBackColor = false;
            CancelButton.Click += CancelButton_Click;
            // 
            // ExcelBuilderProcess
            // 
            AutoScaleDimensions = new SizeF(8F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(624, 359);
            Controls.Add(CancelButton);
            Controls.Add(label1);
            Controls.Add(ProgressLabel);
            Controls.Add(ProgressBar);
            Font = new Font("IRANSansFaNum", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Margin = new Padding(3, 4, 3, 4);
            Name = "ExcelBuilderProcess";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "پردازش اکسل";
            Load += ExcelBuilderProcess_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ProgressBar ProgressBar;
        private Label ProgressLabel;
        private Label label1;
        private Button CancelButton;
    }
}
