namespace EstudyanteKaBa
{
    partial class gameForm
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            gameOver = new Button();
            lblVisitorName = new Label();
            lblLedgerId = new Label();
            lblCardId = new Label();
            lblScore = new Label();
            lblMistakes = new Label();
            btnApprove = new Button();
            btnDeny = new Button();
            SuspendLayout();
            // 
            // gameOver
            // 
            gameOver.AccessibleRole = AccessibleRole.None;
            gameOver.AutoSize = true;
            gameOver.Cursor = Cursors.Hand;
            gameOver.FlatStyle = FlatStyle.Popup;
            gameOver.ForeColor = SystemColors.ActiveCaptionText;
            gameOver.Location = new Point(41, 438);
            gameOver.Name = "gameOver";
            gameOver.RightToLeft = RightToLeft.No;
            gameOver.Size = new Size(46, 58);
            gameOver.TabIndex = 1;
            gameOver.Text = "^";
            gameOver.UseVisualStyleBackColor = true;
            gameOver.Click += gameOver_Click;
            // 
            // lblVisitorName
            // 
            lblVisitorName.AutoSize = true;
            lblVisitorName.Location = new Point(212, 191);
            lblVisitorName.Name = "lblVisitorName";
            lblVisitorName.Size = new Size(108, 20);
            lblVisitorName.TabIndex = 2;
            lblVisitorName.Text = "lblVisitorName";
            // 
            // lblLedgerId
            // 
            lblLedgerId.AutoSize = true;
            lblLedgerId.Location = new Point(216, 237);
            lblLedgerId.Name = "lblLedgerId";
            lblLedgerId.Size = new Size(85, 20);
            lblLedgerId.TabIndex = 3;
            lblLedgerId.Text = "lblLedgerId";
            // 
            // lblCardId
            // 
            lblCardId.AutoSize = true;
            lblCardId.Location = new Point(655, 249);
            lblCardId.Name = "lblCardId";
            lblCardId.Size = new Size(70, 20);
            lblCardId.TabIndex = 4;
            lblCardId.Text = "lblCardId";
            // 
            // lblScore
            // 
            lblScore.AutoSize = true;
            lblScore.Location = new Point(793, 39);
            lblScore.Name = "lblScore";
            lblScore.Size = new Size(63, 20);
            lblScore.TabIndex = 5;
            lblScore.Text = "lblScore";
            lblScore.Click += lblScore_Click;
            // 
            // lblMistakes
            // 
            lblMistakes.AutoSize = true;
            lblMistakes.Location = new Point(792, 68);
            lblMistakes.Name = "lblMistakes";
            lblMistakes.Size = new Size(83, 20);
            lblMistakes.TabIndex = 6;
            lblMistakes.Text = "lblMistakes";
            // 
            // btnApprove
            // 
            btnApprove.AccessibleRole = AccessibleRole.None;
            btnApprove.AutoSize = true;
            btnApprove.Cursor = Cursors.Hand;
            btnApprove.FlatStyle = FlatStyle.Popup;
            btnApprove.ForeColor = SystemColors.ActiveCaptionText;
            btnApprove.Location = new Point(393, 358);
            btnApprove.Name = "btnApprove";
            btnApprove.RightToLeft = RightToLeft.No;
            btnApprove.Size = new Size(76, 58);
            btnApprove.TabIndex = 7;
            btnApprove.Text = "Approve";
            btnApprove.UseVisualStyleBackColor = true;
            btnApprove.Click += btnApprove_Click;
            // 
            // btnDeny
            // 
            btnDeny.AccessibleRole = AccessibleRole.None;
            btnDeny.AutoSize = true;
            btnDeny.Cursor = Cursors.Hand;
            btnDeny.FlatStyle = FlatStyle.Popup;
            btnDeny.ForeColor = SystemColors.ActiveCaptionText;
            btnDeny.Location = new Point(484, 358);
            btnDeny.Name = "btnDeny";
            btnDeny.RightToLeft = RightToLeft.No;
            btnDeny.Size = new Size(53, 58);
            btnDeny.TabIndex = 8;
            btnDeny.Text = "Deny";
            btnDeny.UseVisualStyleBackColor = true;
            btnDeny.Click += btnDeny_Click;
            // 
            // gameForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDarkDark;
            Controls.Add(btnDeny);
            Controls.Add(btnApprove);
            Controls.Add(lblMistakes);
            Controls.Add(lblScore);
            Controls.Add(lblCardId);
            Controls.Add(lblLedgerId);
            Controls.Add(lblVisitorName);
            Controls.Add(gameOver);
            Name = "gameForm";
            Size = new Size(960, 540);
            Load += gameForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        public Button gameOver;
        private Label lblVisitorName;
        private Label lblLedgerId;
        private Label lblCardId;
        private Label lblScore;
        private Label lblMistakes;
        public Button btnApprove;
        public Button btnDeny;
    }
}
