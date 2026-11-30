using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EstudyanteKaBa.Forms
{
    public partial class masterForm : Form
    {
        public masterForm()
        {
            InitializeComponent();
        }

        private void masterForm_Load(object sender, EventArgs e)
        {
            // shows the main menu
            ShowScreen(new menuForm(this));
        }

        // the function that handles switching of screens
        public void ShowScreen(UserControl nextScreen)
        {
            // clean up the previous screen
            if (this.Controls.Count > 0)
            {
                Control currentControl = this.Controls[0];
                this.Controls.Remove(currentControl);
                currentControl.Dispose();
            }

            // configure the new screen to fill the stage
            nextScreen.Dock = DockStyle.Fill;

            // add and display it
            this.Controls.Add(nextScreen);
        }
    }
}
