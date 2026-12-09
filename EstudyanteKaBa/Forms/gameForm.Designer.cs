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
            lblCardName = new Label();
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
            gameOver.Location = new Point(114, 394);
            gameOver.Margin = new Padding(4);
            gameOver.Name = "gameOver";
            gameOver.RightToLeft = RightToLeft.No;
            gameOver.Size = new Size(72, 91);
            gameOver.TabIndex = 1;
            gameOver.UseVisualStyleBackColor = false;
            gameOver.Click += gameOver_Click;
            // 
            // lblVisitorName
            // 
            lblVisitorName.AutoSize = true;
            lblVisitorName.BackColor = Color.Transparent;
            lblVisitorName.Font = new Font("Trebuchet MS", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblVisitorName.Location = new Point(70, 38);
            lblVisitorName.Margin = new Padding(4, 0, 4, 0);
            lblVisitorName.Name = "lblVisitorName";
            lblVisitorName.Size = new Size(155, 27);
            lblVisitorName.TabIndex = 2;
            lblVisitorName.Text = "lblVisitorName";
            // 
            // lblLedgerId
            // 
            lblLedgerId.AutoSize = true;
            lblLedgerId.BackColor = Color.Transparent;
            lblLedgerId.Font = new Font("Trebuchet MS", 9F, FontStyle.Bold);
            lblLedgerId.Location = new Point(70, 65);
            lblLedgerId.Margin = new Padding(4, 0, 4, 0);
            lblLedgerId.Name = "lblLedgerId";
            lblLedgerId.Size = new Size(102, 23);
            lblLedgerId.TabIndex = 3;
            lblLedgerId.Text = "lblLedgerId";
            lblLedgerId.Click += lblLedgerId_Click;
            // 
            // lblCardId
            // 
            lblCardId.AutoSize = true;
            lblCardId.BackColor = Color.Transparent;
            lblCardId.Font = new Font("Trebuchet MS", 9F, FontStyle.Bold);
            lblCardId.Location = new Point(70, 65);
            lblCardId.Margin = new Padding(4, 0, 4, 0);
            lblCardId.Name = "lblCardId";
            lblCardId.Size = new Size(84, 23);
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
            btnApprove.Location = new Point(714, 384);
            btnApprove.Margin = new Padding(4);
            btnApprove.Name = "btnApprove";
            btnApprove.RightToLeft = RightToLeft.No;
            btnApprove.Size = new Size(98, 76);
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
            btnDeny.Location = new Point(615, 386);
            btnDeny.Margin = new Padding(4);
            btnDeny.Name = "btnDeny";
            btnDeny.RightToLeft = RightToLeft.No;
            btnDeny.Size = new Size(95, 72);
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
            btnInspectCard.Location = new Point(434, 398);
            btnInspectCard.Margin = new Padding(4);
            btnInspectCard.Name = "btnInspectCard";
            btnInspectCard.RightToLeft = RightToLeft.No;
            btnInspectCard.Size = new Size(126, 80);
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
            btnInspectLedger.Location = new Point(258, 364);
            btnInspectLedger.Margin = new Padding(4);
            btnInspectLedger.Name = "btnInspectLedger";
            btnInspectLedger.RightToLeft = RightToLeft.No;
            btnInspectLedger.Size = new Size(148, 111);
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
            pnlLedgerStage.Location = new Point(14, 45);
            pnlLedgerStage.Margin = new Padding(4);
            pnlLedgerStage.Name = "pnlLedgerStage";
            pnlLedgerStage.Size = new Size(372, 331);
            pnlLedgerStage.TabIndex = 11;
            pnlLedgerStage.Paint += pnlLedgerStage_Paint;
            pnlLedgerStage.MouseLeave += pnlLedgerStage_MouseLeave;
            // 
            // pnlCardStage
            // 
            pnlCardStage.BackColor = SystemColors.ActiveCaption;
            pnlCardStage.Controls.Add(lblCardName);
            pnlCardStage.Controls.Add(lblCardId);
            pnlCardStage.Location = new Point(824, 44);
            pnlCardStage.Margin = new Padding(4);
            pnlCardStage.Name = "pnlCardStage";
            pnlCardStage.Size = new Size(372, 331);
            pnlCardStage.TabIndex = 12;
            pnlCardStage.MouseLeave += pnlCardStage_MouseLeave;
            // 
            // lblCardName
            // 
            lblCardName.AutoSize = true;
            lblCardName.BackColor = Color.Transparent;
            lblCardName.Font = new Font("Trebuchet MS", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCardName.Location = new Point(70, 38);
            lblCardName.Margin = new Padding(4, 0, 4, 0);
            lblCardName.Name = "lblCardName";
            lblCardName.Size = new Size(136, 27);
            lblCardName.TabIndex = 5;
            lblCardName.Text = "lblCardName";
            // 
            // picVisitor
            // 
            picVisitor.BackColor = Color.Transparent;
            picVisitor.Location = new Point(412, 44);
            picVisitor.Margin = new Padding(4);
            picVisitor.Name = "picVisitor";
            picVisitor.Size = new Size(386, 331);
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
            lblScore.Location = new Point(860, 394);
            lblScore.Margin = new Padding(4, 0, 4, 0);
            lblScore.Name = "lblScore";
            lblScore.Size = new Size(76, 23);
            lblScore.TabIndex = 5;
            lblScore.Text = "lblScore";
            // 
            // lblMistakes
            // 
            lblMistakes.AutoSize = true;
            lblMistakes.BackColor = Color.Transparent;
            lblMistakes.Font = new Font("Trebuchet MS", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMistakes.Location = new Point(859, 431);
            lblMistakes.Margin = new Padding(4, 0, 4, 0);
            lblMistakes.Name = "lblMistakes";
            lblMistakes.Size = new Size(101, 23);
            lblMistakes.TabIndex = 6;
            lblMistakes.Text = "lblMistakes";
            // 
            // gameForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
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
            Margin = new Padding(4);
            Name = "gameForm";
            Size = new Size(1200, 675);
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
        private Label lblCardName;
    }
}
