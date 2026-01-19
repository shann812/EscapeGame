namespace EscapeRun
{
    partial class BadEndForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BadEndForm));
            NameLabel = new Label();
            DayLabel = new Label();
            MonthLabel = new Label();
            YearLabel = new Label();
            ExitButton = new Button();
            PlayAgainButton = new Button();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // NameLabel
            // 
            NameLabel.BackColor = Color.White;
            NameLabel.Location = new Point(66, 9);
            NameLabel.Name = "NameLabel";
            NameLabel.Size = new Size(506, 17);
            NameLabel.TabIndex = 0;
            NameLabel.Text = "Player";
            // 
            // DayLabel
            // 
            DayLabel.AutoSize = true;
            DayLabel.BackColor = Color.White;
            DayLabel.Location = new Point(72, 108);
            DayLabel.Name = "DayLabel";
            DayLabel.Size = new Size(19, 15);
            DayLabel.TabIndex = 1;
            DayLabel.Text = "29";
            // 
            // MonthLabel
            // 
            MonthLabel.BackColor = Color.White;
            MonthLabel.Location = new Point(97, 108);
            MonthLabel.Name = "MonthLabel";
            MonthLabel.Size = new Size(75, 15);
            MonthLabel.TabIndex = 2;
            MonthLabel.Text = "29";
            // 
            // YearLabel
            // 
            YearLabel.AutoSize = true;
            YearLabel.BackColor = Color.White;
            YearLabel.Font = new Font("Segoe UI", 9F);
            YearLabel.Location = new Point(178, 108);
            YearLabel.Name = "YearLabel";
            YearLabel.Size = new Size(19, 15);
            YearLabel.TabIndex = 3;
            YearLabel.Text = "25";
            // 
            // ExitButton
            // 
            ExitButton.BackColor = Color.White;
            ExitButton.FlatStyle = FlatStyle.Popup;
            ExitButton.Font = new Font("Microsoft JhengHei", 10F);
            ExitButton.Location = new Point(12, 214);
            ExitButton.Name = "ExitButton";
            ExitButton.Size = new Size(117, 39);
            ExitButton.TabIndex = 9;
            ExitButton.Text = "Exit";
            ExitButton.UseVisualStyleBackColor = false;
            ExitButton.Click += ExitButton_Click;
            // 
            // PlayAgainButton
            // 
            PlayAgainButton.BackColor = Color.White;
            PlayAgainButton.FlatStyle = FlatStyle.Popup;
            PlayAgainButton.Font = new Font("Microsoft JhengHei", 10F);
            PlayAgainButton.Location = new Point(537, 214);
            PlayAgainButton.Name = "PlayAgainButton";
            PlayAgainButton.Size = new Size(117, 39);
            PlayAgainButton.TabIndex = 10;
            PlayAgainButton.Text = "Play again";
            PlayAgainButton.UseVisualStyleBackColor = false;
            PlayAgainButton.Click += PlayAgainButton_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 2);
            label1.Name = "label1";
            label1.Size = new Size(48, 15);
            label1.TabIndex = 11;
            label1.Text = "Nice try";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(3, 108);
            label2.Name = "label2";
            label2.Size = new Size(67, 15);
            label2.TabIndex = 12;
            label2.Text = "Today date:";
            // 
            // BadEndForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(246, 246, 246);
            BackgroundImageLayout = ImageLayout.None;
            ClientSize = new Size(666, 265);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(PlayAgainButton);
            Controls.Add(ExitButton);
            Controls.Add(YearLabel);
            Controls.Add(MonthLabel);
            Controls.Add(DayLabel);
            Controls.Add(NameLabel);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "BadEndForm";
            Text = "Bad ending";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label NameLabel;
        private Label DayLabel;
        private Label MonthLabel;
        private Label YearLabel;
        private Button ExitButton;
        private Button PlayAgainButton;
        private Label label1;
        private Label label2;
    }
}