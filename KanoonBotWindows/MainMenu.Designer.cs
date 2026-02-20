namespace KanoonBotWindows
{
    partial class MainMenu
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
            ReportGeneratorButton = new Button();
            ExcelBuilderButton = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // ReportGeneratorButton
            // 
            ReportGeneratorButton.BackColor = Color.SpringGreen;
            ReportGeneratorButton.Font = new Font("IRANSansWebFaNum", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ReportGeneratorButton.Location = new Point(130, 150);
            ReportGeneratorButton.Name = "ReportGeneratorButton";
            ReportGeneratorButton.Size = new Size(282, 60);
            ReportGeneratorButton.TabIndex = 0;
            ReportGeneratorButton.Text = "ربات گزارش گیری";
            ReportGeneratorButton.UseVisualStyleBackColor = false;
            ReportGeneratorButton.Click += ReportGeneratorButton_Click;
            // 
            // ExcelBuilderButton
            // 
            ExcelBuilderButton.BackColor = Color.LightBlue;
            ExcelBuilderButton.Font = new Font("IRANSansWebFaNum", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ExcelBuilderButton.Location = new Point(130, 230);
            ExcelBuilderButton.Name = "ExcelBuilderButton";
            ExcelBuilderButton.Size = new Size(282, 60);
            ExcelBuilderButton.TabIndex = 1;
            ExcelBuilderButton.Text = "ربات اکسل ساز";
            ExcelBuilderButton.UseVisualStyleBackColor = false;
            ExcelBuilderButton.Click += ExcelBuilderButton_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("IRANSansFaNum", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(150, 80);
            label1.Name = "label1";
            label1.RightToLeft = RightToLeft.Yes;
            label1.Size = new Size(242, 32);
            label1.TabIndex = 2;
            label1.Text = "لطفا یکی از گزینه‌ها را انتخاب کنید:";
            // 
            // MainMenu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(549, 381);
            Controls.Add(label1);
            Controls.Add(ExcelBuilderButton);
            Controls.Add(ReportGeneratorButton);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            MaximizeBox = false;
            Name = "MainMenu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "منوی اصلی";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button ReportGeneratorButton;
        private Button ExcelBuilderButton;
        private Label label1;
    }
}
