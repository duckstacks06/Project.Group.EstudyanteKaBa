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
            btnApprove = new Button();
            btnDeny = new Button();
            btnInspectCard = new Button();
            btnInspectLedger = new Button();
            pnlLedgerStage = new Panel();
            pnlCardStage = new Panel();
            picVisitor = new PictureBox();
            lblScore = new Label();
            lblMistakes = new Label();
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
            gameOver.FlatAppearance.BorderSize = 0;
            gameOver.FlatAppearance.MouseDownBackColor = Color.Transparent;
            gameOver.FlatAppearance.MouseOverBackColor = Color.Transparent;
            gameOver.FlatStyle = FlatStyle.Flat;
            gameOver.ForeColor = SystemColors.ActiveCaptionText;
            gameOver.Location = new Point(91, 315);
            gameOver.Name = "gameOver";
            gameOver.RightToLeft = RightToLeft.No;
            gameOver.Size = new Size(58, 73);
            gameOver.TabIndex = 1;
            gameOver.UseVisualStyleBackColor = false;
            gameOver.Click += gameOver_Click;
            // 
            // lblVisitorName
            // 
            lblVisitorName.AutoSize = true;
            lblVisitorName.BackColor = Color.Transparent;
            lblVisitorName.Font = new Font("Trebuchet MS", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblVisitorName.Location = new Point(38, 35);
            lblVisitorName.Name = "lblVisitorName";
            lblVisitorName.Size = new Size(128, 23);
            lblVisitorName.TabIndex = 2;
            lblVisitorName.Text = "lblVisitorName";
            // 
            // lblLedgerId
            // 
            lblLedgerId.AutoSize = true;
            lblLedgerId.BackColor = Color.Transparent;
            lblLedgerId.Font = new Font("Trebuchet MS", 9F, FontStyle.Bold);
            lblLedgerId.Location = new Point(38, 69);
            lblLedgerId.Name = "lblLedgerId";
            lblLedgerId.Size = new Size(88, 20);
            lblLedgerId.TabIndex = 3;
            lblLedgerId.Text = "lblLedgerId";
            lblLedgerId.Click += lblLedgerId_Click;
            // 
            // lblCardId
            // 
            lblCardId.AutoSize = true;
            lblCardId.BackColor = Color.Transparent;
            lblCardId.Font = new Font("Trebuchet MS", 9F, FontStyle.Bold);
            lblCardId.Location = new Point(21, 31);
            lblCardId.Name = "lblCardId";
            lblCardId.Size = new Size(71, 20);
            lblCardId.TabIndex = 4;
            lblCardId.Text = "lblCardId";
            // 
            // btnApprove
            // 
            btnApprove.AccessibleRole = AccessibleRole.None;
            btnApprove.AutoSize = true;
            btnApprove.BackColor = Color.Transparent;
            btnApprove.Cursor = Cursors.Hand;
            btnApprove.FlatAppearance.BorderSize = 0;
            btnApprove.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnApprove.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnApprove.FlatStyle = FlatStyle.Flat;
            btnApprove.ForeColor = SystemColors.ActiveCaptionText;
            btnApprove.Location = new Point(571, 307);
            btnApprove.Name = "btnApprove";
            btnApprove.RightToLeft = RightToLeft.No;
            btnApprove.Size = new Size(78, 61);
            btnApprove.TabIndex = 7;
            btnApprove.UseVisualStyleBackColor = false;
            btnApprove.Click += btnApprove_Click;
            // 
            // btnDeny
            // 
            btnDeny.AccessibleRole = AccessibleRole.None;
            btnDeny.AutoSize = true;
            btnDeny.BackColor = Color.Transparent;
            btnDeny.Cursor = Cursors.Hand;
            btnDeny.FlatAppearance.BorderSize = 0;
            btnDeny.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnDeny.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnDeny.FlatStyle = FlatStyle.Flat;
            btnDeny.ForeColor = SystemColors.ActiveCaptionText;
            btnDeny.Location = new Point(492, 309);
            btnDeny.Name = "btnDeny";
            btnDeny.RightToLeft = RightToLeft.No;
            btnDeny.Size = new Size(76, 58);
            btnDeny.TabIndex = 8;
            btnDeny.UseVisualStyleBackColor = false;
            btnDeny.Click += btnDeny_Click;
            // 
            // btnInspectCard
            // 
            btnInspectCard.AccessibleRole = AccessibleRole.None;
            btnInspectCard.AutoSize = true;
            btnInspectCard.BackColor = Color.Transparent;
            btnInspectCard.Cursor = Cursors.Hand;
            btnInspectCard.FlatAppearance.BorderSize = 0;
            btnInspectCard.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnInspectCard.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnInspectCard.FlatStyle = FlatStyle.Flat;
            btnInspectCard.ForeColor = SystemColors.ActiveCaptionText;
            btnInspectCard.Location = new Point(347, 318);
            btnInspectCard.Name = "btnInspectCard";
            btnInspectCard.RightToLeft = RightToLeft.No;
            btnInspectCard.Size = new Size(101, 64);
            btnInspectCard.TabIndex = 9;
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
            btnInspectLedger.FlatAppearance.BorderSize = 0;
            btnInspectLedger.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnInspectLedger.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnInspectLedger.FlatStyle = FlatStyle.Flat;
            btnInspectLedger.ForeColor = SystemColors.ActiveCaptionText;
            btnInspectLedger.Location = new Point(206, 291);
            btnInspectLedger.Name = "btnInspectLedger";
            btnInspectLedger.RightToLeft = RightToLeft.No;
            btnInspectLedger.Size = new Size(118, 89);
            btnInspectLedger.TabIndex = 10;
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
            pnlLedgerStage.Location = new Point(11, 36);
            pnlLedgerStage.Name = "pnlLedgerStage";
            pnlLedgerStage.Size = new Size(298, 265);
            pnlLedgerStage.TabIndex = 11;
            pnlLedgerStage.Paint += pnlLedgerStage_Paint;
            pnlLedgerStage.MouseLeave += pnlLedgerStage_MouseLeave;
            // 
            // pnlCardStage
            // 
            pnlCardStage.BackColor = SystemColors.ActiveCaption;
            pnlCardStage.Controls.Add(lblCardId);
            pnlCardStage.Location = new Point(659, 35);
            pnlCardStage.Name = "pnlCardStage";
            pnlCardStage.Size = new Size(298, 265);
            pnlCardStage.TabIndex = 12;
            pnlCardStage.MouseLeave += pnlCardStage_MouseLeave;
            // 
            // picVisitor
            // 
            picVisitor.BackColor = Color.Transparent;
            picVisitor.Location = new Point(330, 35);
            picVisitor.Name = "picVisitor";
            picVisitor.Size = new Size(309, 265);
            picVisitor.SizeMode = PictureBoxSizeMode.Zoom;
            picVisitor.TabIndex = 13;
            picVisitor.TabStop = false;
            picVisitor.Click += picVisitor_Click;
            // 
            // lblScore
            // 
            lblScore.AutoSize = true;
            lblScore.BackColor = Color.Transparent;
            lblScore.Font = new Font("Trebuchet MS", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblScore.Location = new Point(688, 315);
            lblScore.Name = "lblScore";
            lblScore.Size = new Size(65, 20);
            lblScore.TabIndex = 5;
            lblScore.Text = "lblScore";
            // 
            // lblMistakes
            // 
            lblMistakes.AutoSize = true;
            lblMistakes.BackColor = Color.Transparent;
            lblMistakes.Font = new Font("Trebuchet MS", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMistakes.Location = new Point(687, 345);
            lblMistakes.Name = "lblMistakes";
            lblMistakes.Size = new Size(85, 20);
            lblMistakes.TabIndex = 6;
            lblMistakes.Text = "lblMistakes";
            // 
            // gameForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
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
            Name = "gameForm";
            Size = new Size(960, 540);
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
        public Button btnApprove;
        public Button btnDeny;
        public Button btnInspectCard;
        public Button btnInspectLedger;
        private Panel pnlLedgerStage;
        private Panel pnlCardStage;
        private PictureBox picVisitor;
        private Label lblScore;
        private Label lblMistakes;
    }
}
