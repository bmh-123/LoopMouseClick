namespace CollectionOfFunctionTests
{
    partial class FormMouseClick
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMouseClick));
            lblClickCount = new Label();
            txtClickCount = new TextBox();
            lblInterval = new Label();
            txtInterval = new TextBox();
            btnStart = new Button();
            btnCancel = new Button();
            lblStatus = new Label();
            lblTitle = new Label();
            panel1 = new Panel();
            TheCurrentNumberOfClicksExecuted = new Label();
            label1 = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // lblClickCount
            // 
            lblClickCount.AutoSize = true;
            lblClickCount.Location = new Point(30, 70);
            lblClickCount.Name = "lblClickCount";
            lblClickCount.Size = new Size(86, 24);
            lblClickCount.TabIndex = 0;
            lblClickCount.Text = "点击次数:";
            // 
            // txtClickCount
            // 
            txtClickCount.Location = new Point(120, 67);
            txtClickCount.Name = "txtClickCount";
            txtClickCount.Size = new Size(200, 30);
            txtClickCount.TabIndex = 1;
            txtClickCount.Text = "10";
            // 
            // lblInterval
            // 
            lblInterval.AutoSize = true;
            lblInterval.Location = new Point(30, 123);
            lblInterval.Name = "lblInterval";
            lblInterval.Size = new Size(123, 24);
            lblInterval.TabIndex = 2;
            lblInterval.Text = "间隔时长(ms):";
            // 
            // txtInterval
            // 
            txtInterval.Location = new Point(159, 120);
            txtInterval.Name = "txtInterval";
            txtInterval.Size = new Size(161, 30);
            txtInterval.TabIndex = 3;
            txtInterval.Text = "500";
            // 
            // btnStart
            // 
            btnStart.Location = new Point(89, 180);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(100, 40);
            btnStart.TabIndex = 4;
            btnStart.Text = "开始点击";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += btnStart_Click;
            // 
            // btnCancel
            // 
            btnCancel.Enabled = false;
            btnCancel.Location = new Point(220, 180);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(100, 40);
            btnCancel.TabIndex = 5;
            btnCancel.Text = "取消";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // lblStatus
            // 
            lblStatus.Location = new Point(30, 240);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(331, 60);
            lblStatus.TabIndex = 6;
            lblStatus.Text = "等待开始...";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Microsoft YaHei UI", 14F, FontStyle.Bold);
            lblTitle.Location = new Point(67, 11);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(241, 37);
            lblTitle.TabIndex = 7;
            lblTitle.Text = "鼠标自动点击程序";
            // 
            // panel1
            // 
            panel1.Controls.Add(TheCurrentNumberOfClicksExecuted);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(30, 303);
            panel1.Name = "panel1";
            panel1.Size = new Size(331, 46);
            panel1.TabIndex = 8;
            // 
            // TheCurrentNumberOfClicksExecuted
            // 
            TheCurrentNumberOfClicksExecuted.AutoSize = true;
            TheCurrentNumberOfClicksExecuted.ForeColor = SystemColors.ControlDarkDark;
            TheCurrentNumberOfClicksExecuted.Location = new Point(196, 10);
            TheCurrentNumberOfClicksExecuted.Name = "TheCurrentNumberOfClicksExecuted";
            TheCurrentNumberOfClicksExecuted.Size = new Size(21, 24);
            TheCurrentNumberOfClicksExecuted.TabIndex = 1;
            TheCurrentNumberOfClicksExecuted.Text = "0";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = SystemColors.MenuHighlight;
            label1.Location = new Point(0, 10);
            label1.Name = "label1";
            label1.Size = new Size(190, 24);
            label1.TabIndex = 0;
            label1.Text = "当前已执行点击次数：";
            // 
            // FormMouseClick
            // 
            AutoScaleDimensions = new SizeF(11F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(390, 354);
            Controls.Add(panel1);
            Controls.Add(lblTitle);
            Controls.Add(lblStatus);
            Controls.Add(btnCancel);
            Controls.Add(btnStart);
            Controls.Add(txtInterval);
            Controls.Add(lblInterval);
            Controls.Add(txtClickCount);
            Controls.Add(lblClickCount);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormMouseClick";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "鼠标自动点击程序";
            TopMost = true;
            FormClosing += FormMouseClick_FormClosing;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblClickCount;
        private TextBox txtClickCount;
        private Label lblInterval;
        private TextBox txtInterval;
        private Button btnStart;
        private Button btnCancel;
        private Label lblStatus;
        private Label lblTitle;
        private Panel panel1;
        private Label TheCurrentNumberOfClicksExecuted;
        private Label label1;
    }
}

