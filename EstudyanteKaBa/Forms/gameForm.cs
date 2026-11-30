using EstudyanteKaBa.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EstudyanteKaBa
{
    public partial class gameForm : UserControl
    {
        private masterForm _mainForm;
        public gameForm(masterForm mainForm)
        {
            InitializeComponent();
            _mainForm = mainForm;
        }

        private void gameForm_Load(object sender, EventArgs e)
        {

        }

        private void gameOver_Click(object sender, EventArgs e)
        {
            // opens the ending form
            _mainForm.ShowScreen(new endingForm(_mainForm));
        }
    }
}
