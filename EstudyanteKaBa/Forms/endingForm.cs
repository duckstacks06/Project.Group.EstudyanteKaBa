using EstudyanteKaBa.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.DataFormats;

namespace EstudyanteKaBa.Forms
{
    public partial class endingForm : UserControl
    {
        private masterForm _mainForm;

        public endingForm(masterForm mainForm)
        {
            InitializeComponent();
            _mainForm = mainForm;
        }

        private void endingForm_Load(object sender, EventArgs e)
        {

        }

        private void endingReturn_Click(object sender, EventArgs e)
        {
            AudioManager.PlayMusic(AssetNames.MusicMenu);
            _mainForm.ShowScreen(new menuForm(_mainForm));
        }
    }
}
