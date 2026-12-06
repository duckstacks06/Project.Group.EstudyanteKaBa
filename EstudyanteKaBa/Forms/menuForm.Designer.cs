namespace EstudyanteKaBa.Forms
{
    partial class menuForm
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
            menuEnroll = new Button();
            SuspendLayout();
            // 
            // menuEnroll
            // 
            menuEnroll.AccessibleRole = AccessibleRole.None;
            menuEnroll.BackColor = Color.Transparent;
            menuEnroll.Cursor = Cursors.UpArrow;
            menuEnroll.FlatAppearance.BorderSize = 0;
            menuEnroll.FlatAppearance.MouseDownBackColor = Color.Transparent;
            menuEnroll.FlatAppearance.MouseOverBackColor = Color.Transparent;
            menuEnroll.FlatStyle = FlatStyle.Flat;
            menuEnroll.ForeColor = SystemColors.ActiveCaptionText;
            menuEnroll.Location = new Point(382, 346);
            menuEnroll.Name = "menuEnroll";
            menuEnroll.RightToLeft = RightToLeft.No;
            menuEnroll.Size = new Size(123, 152);
            menuEnroll.TabIndex = 0;
            menuEnroll.UseVisualStyleBackColor = false;
            menuEnroll.Click += menuEnroll_Click;
            // 
            // menuForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDark;
            Controls.Add(menuEnroll);
            Name = "menuForm";
            Size = new Size(960, 540);
            Load += menuForm_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button menuEnroll;
    }
}
