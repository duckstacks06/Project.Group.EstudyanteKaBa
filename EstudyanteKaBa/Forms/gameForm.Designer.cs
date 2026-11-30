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
            SuspendLayout();
            // 
            // gameOver
            // 
            gameOver.AccessibleRole = AccessibleRole.None;
            gameOver.AutoSize = true;
            gameOver.Cursor = Cursors.Hand;
            gameOver.FlatStyle = FlatStyle.Popup;
            gameOver.ForeColor = SystemColors.ActiveCaptionText;
            gameOver.Location = new Point(454, 325);
            gameOver.Name = "gameOver";
            gameOver.RightToLeft = RightToLeft.No;
            gameOver.Size = new Size(46, 58);
            gameOver.TabIndex = 1;
            gameOver.Text = "^";
            gameOver.UseVisualStyleBackColor = true;
            gameOver.Click += gameOver_Click;
            // 
            // gameForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDarkDark;
            Controls.Add(gameOver);
            Name = "gameForm";
            Size = new Size(960, 540);
            Load += gameForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        public Button gameOver;
    }
}
