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
    public partial class menuForm : UserControl
    {
        private masterForm _mainForm;
        public menuForm(masterForm mainForm)
        {
            InitializeComponent();
            _mainForm = mainForm;

            BackgroundImage = AssetManager.GetImage(AssetNames.BgMenu);
            BackgroundImageLayout = ImageLayout.Stretch;
            // Menu arrow icon (For menuEnroll button)
            menuEnroll.AutoSize = false;
            menuEnroll.Size = new Size(200, 200);

            Image? arrowImage = AssetManager.GetImage(AssetNames.IconArrowUp);

            if (arrowImage != null)
            {
                menuEnroll.Image = new Bitmap(arrowImage, new Size(160, 160));
            }

            menuEnroll.Text = string.Empty;
            menuEnroll.ImageAlign = ContentAlignment.MiddleCenter;
            menuEnroll.FlatStyle = FlatStyle.Flat;
            menuEnroll.FlatAppearance.BorderSize = 0;
            menuEnroll.FlatAppearance.MouseDownBackColor = Color.Transparent;
            menuEnroll.FlatAppearance.MouseOverBackColor = Color.Transparent;
            menuEnroll.BackColor = Color.Transparent;
        }

        private void menuForm_Load(object sender, EventArgs e)
        {

        }

        private void menuEnroll_Click(object sender, EventArgs e)
        {
            AudioManager.PlaySfx(AssetNames.SfxClick);
            // opens game form
            _mainForm.ShowScreen(new gameForm(_mainForm));
        }
    }
}
