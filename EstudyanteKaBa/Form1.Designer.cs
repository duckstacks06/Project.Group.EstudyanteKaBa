namespace EstudyanteKaBa
{
    partial class Form1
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
            menuTitle = new Label();
            button1 = new Button();
            button2 = new Button();
            SuspendLayout();
            // 
            // menuTitle
            // 
            menuTitle.AutoSize = true;
            menuTitle.Font = new Font("Cooper Black", 34.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            menuTitle.Location = new Point(86, 96);
            menuTitle.Name = "menuTitle";
            menuTitle.Size = new Size(630, 66);
            menuTitle.TabIndex = 0;
            menuTitle.Text = "\"Estudyante Ka Ba?\"";
            menuTitle.Click += label1_Click;
            // 
            // button1
            // 
            button1.Location = new Point(86, 255);
            button1.Name = "button1";
            button1.Size = new Size(162, 50);
            button1.TabIndex = 1;
            button1.Text = "Enroll";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(86, 307);
            button2.Name = "button2";
            button2.Size = new Size(162, 50);
            button2.TabIndex = 2;
            button2.Text = "Exit";
            button2.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(menuTitle);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label menuTitle;
        private Button button1;
        private Button button2;
    }
}
