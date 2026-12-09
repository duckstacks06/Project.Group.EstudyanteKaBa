namespace EstudyanteKaBa.Forms
{
    partial class endingForm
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
            endingReturn = new Button();
            SuspendLayout();
            // 
            // endingReturn
            // 
            endingReturn.AccessibleRole = AccessibleRole.None;
            endingReturn.BackColor = SystemColors.ActiveCaptionText;
            endingReturn.Cursor = Cursors.Hand;
            endingReturn.FlatStyle = FlatStyle.Popup;
            endingReturn.ForeColor = SystemColors.ButtonHighlight;
            endingReturn.Location = new Point(389, 322);
            endingReturn.Name = "endingReturn";
            endingReturn.RightToLeft = RightToLeft.No;
            endingReturn.Size = new Size(46, 58);
            endingReturn.TabIndex = 1;
            endingReturn.Text = "^";
            endingReturn.UseVisualStyleBackColor = false;
            endingReturn.Click += endingReturn_Click;
            // 
            // endingForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlText;
            Controls.Add(endingReturn);
            Name = "endingForm";
            Size = new Size(960, 540);
            ResumeLayout(false);
        }

        #endregion

        private Button endingReturn;
    }
}
