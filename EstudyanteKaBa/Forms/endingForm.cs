using EstudyanteKaBa.Services;
using System.Windows.Forms;

namespace EstudyanteKaBa.Forms
{
    public partial class endingForm : UserControl
    {
        private readonly masterForm _mainForm;

        public endingForm(masterForm mainForm)
        {
            InitializeComponent();
            _mainForm = mainForm;

            BackgroundImage = AssetManager.GetImage(AssetNames.BgEnding);
            BackgroundImageLayout = ImageLayout.Stretch;
            AudioManager.PlayMusic(AssetNames.MusicEnding);

            // End arrow icon (For endingReturn button)
            endingReturn.AutoSize = false;
            endingReturn.Size = new Size(200, 200);

            Image? arrowImage = AssetManager.GetImage(AssetNames.IconArrowDown);

            if (arrowImage != null)
            {
                endingReturn.Image = new Bitmap(arrowImage, new Size(160, 160));
            }

            endingReturn.Text = string.Empty;
            endingReturn.ImageAlign = ContentAlignment.MiddleCenter;
            endingReturn.FlatStyle = FlatStyle.Flat;
            endingReturn.FlatAppearance.BorderSize = 0;
            endingReturn.FlatAppearance.MouseDownBackColor = Color.Transparent;
            endingReturn.FlatAppearance.MouseOverBackColor = Color.Transparent;
            endingReturn.BackColor = Color.Transparent;
        }

        private void endingReturn_Click(object sender, EventArgs e)
        {
            AudioManager.PlayMusic(AssetNames.MusicMenu);
            _mainForm.ShowScreen(new menuForm(_mainForm));
        }
    }
}
