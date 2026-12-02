using EstudyanteKaBa.Models;
using EstudyanteKaBa.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EstudyanteKaBa.Forms
{
    public partial class masterForm : Form
    {
        // Remember which screen is showing instead of guessing with Controls[0]
        private UserControl? _currentScreen;

        public masterForm()
        {
            InitializeComponent();
            FormClosing += (s, e) => AudioManager.StopMusic();
        }

        private void masterForm_Load(object sender, EventArgs e)
        {
            AudioManager.PlayMusic(AssetNames.MusicMenu);
            ShowScreen(new menuForm(this));
        }

        // The ONLY place screens are swapped
        public void ShowScreen(UserControl nextScreen)
        {
            if (_currentScreen != null)
            {
                Controls.Remove(_currentScreen);
                _currentScreen.Dispose();
            }

            nextScreen.Dock = DockStyle.Fill;
            Controls.Add(nextScreen);
            _currentScreen = nextScreen;
        }
    }
}
