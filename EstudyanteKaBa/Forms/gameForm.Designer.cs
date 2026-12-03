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
            btnInspectCard = new Button();
            btnInspectLedger = new Button();
            pnlLedgerStage = new Panel();
            pnlCardStage = new Panel();
            picVisitor = new PictureBox();
            pnlLedgerStage.SuspendLayout();
            pnlCardStage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picVisitor).BeginInit();
            SuspendLayout();
            // 
            // gameOver
            // 
            gameOver.AccessibleRole = AccessibleRole.None;
            gameOver.AutoSize = true;
            gameOver.BackColor = Color.Transparent;
            gameOver.Cursor = Cursors.Hand;
            gameOver.FlatStyle = FlatStyle.Popup;
            gameOver.ForeColor = SystemColors.ActiveCaptionText;
            gameOver.Location = new Point(36, 328);
            gameOver.Margin = new Padding(3, 2, 3, 2);
            gameOver.Name = "gameOver";
            gameOver.RightToLeft = RightToLeft.No;
            gameOver.Size = new Size(40, 44);
            gameOver.TabIndex = 1;
            gameOver.Text = "^";
            gameOver.UseVisualStyleBackColor = false;
            gameOver.Click += gameOver_Click;
            // 
            // lblVisitorName
            // 
            lblVisitorName.AutoSize = true;
            lblVisitorName.BackColor = Color.Transparent;
            lblVisitorName.Location = new Point(33, 26);
            lblVisitorName.Name = "lblVisitorName";
            lblVisitorName.Size = new Size(85, 15);
            lblVisitorName.TabIndex = 2;
            lblVisitorName.Text = "lblVisitorName";
            // 
            // lblLedgerId
            // 
            lblLedgerId.AutoSize = true;
            lblLedgerId.BackColor = Color.Transparent;
            lblLedgerId.Location = new Point(33, 52);
            lblLedgerId.Name = "lblLedgerId";
            lblLedgerId.Size = new Size(66, 15);
            lblLedgerId.TabIndex = 3;
            lblLedgerId.Text = "lblLedgerId";
            // 
            // lblCardId
            // 
            lblCardId.AutoSize = true;
            lblCardId.BackColor = Color.Transparent;
            lblCardId.Location = new Point(18, 23);
            lblCardId.Name = "lblCardId";
            lblCardId.Size = new Size(55, 15);
            lblCardId.TabIndex = 4;
            lblCardId.Text = "lblCardId";
            // 
            // lblScore
            // 
            lblScore.AutoSize = true;
            lblScore.BackColor = Color.Transparent;
            lblScore.Location = new Point(743, 328);
            lblScore.Name = "lblScore";
            lblScore.Size = new Size(49, 15);
            lblScore.TabIndex = 5;
            lblScore.Text = "lblScore";
            // 
            // lblMistakes
            // 
            lblMistakes.AutoSize = true;
            lblMistakes.BackColor = Color.Transparent;
            lblMistakes.Location = new Point(742, 350);
            lblMistakes.Name = "lblMistakes";
            lblMistakes.Size = new Size(66, 15);
            lblMistakes.TabIndex = 6;
            lblMistakes.Text = "lblMistakes";
            // 
            // btnApprove
            // 
            btnApprove.AccessibleRole = AccessibleRole.None;
            btnApprove.AutoSize = true;
            btnApprove.BackColor = Color.Transparent;
            btnApprove.Cursor = Cursors.Hand;
            btnApprove.FlatStyle = FlatStyle.Popup;
            btnApprove.ForeColor = SystemColors.ActiveCaptionText;
            btnApprove.Location = new Point(186, 328);
            btnApprove.Margin = new Padding(3, 2, 3, 2);
            btnApprove.Name = "btnApprove";
            btnApprove.RightToLeft = RightToLeft.No;
            btnApprove.Size = new Size(66, 44);
            btnApprove.TabIndex = 7;
            btnApprove.Text = "Approve";
            btnApprove.UseVisualStyleBackColor = false;
            btnApprove.Click += btnApprove_Click;
            // 
            // btnDeny
            // 
            btnDeny.AccessibleRole = AccessibleRole.None;
            btnDeny.AutoSize = true;
            btnDeny.BackColor = Color.Transparent;
            btnDeny.Cursor = Cursors.Hand;
            btnDeny.FlatStyle = FlatStyle.Popup;
            btnDeny.ForeColor = SystemColors.ActiveCaptionText;
            btnDeny.Location = new Point(603, 328);
            btnDeny.Margin = new Padding(3, 2, 3, 2);
            btnDeny.Name = "btnDeny";
            btnDeny.RightToLeft = RightToLeft.No;
            btnDeny.Size = new Size(46, 44);
            btnDeny.TabIndex = 8;
            btnDeny.Text = "Deny";
            btnDeny.UseVisualStyleBackColor = false;
            btnDeny.Click += btnDeny_Click;
            // 
            // btnInspectCard
            // 
            btnInspectCard.AccessibleRole = AccessibleRole.None;
            btnInspectCard.AutoSize = true;
            btnInspectCard.BackColor = Color.Transparent;
            btnInspectCard.Cursor = Cursors.Hand;
            btnInspectCard.FlatStyle = FlatStyle.Popup;
            btnInspectCard.ForeColor = SystemColors.ActiveCaptionText;
            btnInspectCard.Location = new Point(561, 268);
            btnInspectCard.Margin = new Padding(3, 2, 3, 2);
            btnInspectCard.Name = "btnInspectCard";
            btnInspectCard.RightToLeft = RightToLeft.No;
            btnInspectCard.Size = new Size(88, 44);
            btnInspectCard.TabIndex = 9;
            btnInspectCard.Text = "Inspect Card";
            btnInspectCard.UseVisualStyleBackColor = false;
            btnInspectCard.MouseEnter += btnInspectCard_MouseEnter;
            btnInspectCard.MouseLeave += btnInspectCard_MouseLeave;
            // 
            // btnInspectLedger
            // 
            btnInspectLedger.AccessibleRole = AccessibleRole.None;
            btnInspectLedger.AutoSize = true;
            btnInspectLedger.BackColor = Color.Transparent;
            btnInspectLedger.Cursor = Cursors.Hand;
            btnInspectLedger.FlatStyle = FlatStyle.Flat;
            btnInspectLedger.ForeColor = SystemColors.ActiveCaptionText;
            btnInspectLedger.Location = new Point(186, 268);
            btnInspectLedger.Margin = new Padding(3, 2, 3, 2);
            btnInspectLedger.Name = "btnInspectLedger";
            btnInspectLedger.RightToLeft = RightToLeft.No;
            btnInspectLedger.Size = new Size(102, 44);
            btnInspectLedger.TabIndex = 10;
            btnInspectLedger.Text = "Inspect Ledger";
            btnInspectLedger.UseVisualStyleBackColor = false;
            btnInspectLedger.Click += btnInspectLedger_Click;
            btnInspectLedger.MouseEnter += btnInspectLedger_MouseEnter;
            btnInspectLedger.MouseLeave += btnInspectLedger_MouseLeave;
            // 
            // pnlLedgerStage
            // 
            pnlLedgerStage.BackColor = SystemColors.Highlight;
            pnlLedgerStage.Controls.Add(lblLedgerId);
            pnlLedgerStage.Controls.Add(lblVisitorName);
            pnlLedgerStage.Location = new Point(3, 0);
            pnlLedgerStage.Margin = new Padding(3, 2, 3, 2);
            pnlLedgerStage.Name = "pnlLedgerStage";
            pnlLedgerStage.Size = new Size(261, 199);
            pnlLedgerStage.TabIndex = 11;
            pnlLedgerStage.MouseLeave += pnlLedgerStage_MouseLeave;
            // 
            // pnlCardStage
            // 
            pnlCardStage.BackColor = SystemColors.ActiveCaption;
            pnlCardStage.Controls.Add(lblCardId);
            pnlCardStage.Location = new Point(558, 2);
            pnlCardStage.Margin = new Padding(3, 2, 3, 2);
            pnlCardStage.Name = "pnlCardStage";
            pnlCardStage.Size = new Size(279, 196);
            pnlCardStage.TabIndex = 12;
            pnlCardStage.MouseLeave += pnlCardStage_MouseLeave;
            // 
            // picVisitor
            // 
            picVisitor.BackColor = Color.Transparent;
            picVisitor.Location = new Point(269, 0);
            picVisitor.Margin = new Padding(3, 2, 3, 2);
            picVisitor.Name = "picVisitor";
            picVisitor.Size = new Size(284, 199);
            picVisitor.SizeMode = PictureBoxSizeMode.Zoom;
            picVisitor.TabIndex = 13;
            picVisitor.TabStop = false;
            picVisitor.Click += picVisitor_Click;
            // 
            // gameForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDarkDark;
            Controls.Add(picVisitor);
            Controls.Add(pnlCardStage);
            Controls.Add(pnlLedgerStage);
            Controls.Add(btnInspectLedger);
            Controls.Add(btnInspectCard);
            Controls.Add(btnDeny);
            Controls.Add(btnApprove);
            Controls.Add(lblMistakes);
            Controls.Add(lblScore);
            Controls.Add(gameOver);
            Margin = new Padding(3, 2, 3, 2);
            Name = "gameForm";
            Size = new Size(840, 405);
            pnlLedgerStage.ResumeLayout(false);
            pnlLedgerStage.PerformLayout();
            pnlCardStage.ResumeLayout(false);
            pnlCardStage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picVisitor).EndInit();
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
        public Button btnInspectCard;
        public Button btnInspectLedger;
        private Panel pnlLedgerStage;
        private Panel pnlCardStage;
        private PictureBox picVisitor;
    }
}
