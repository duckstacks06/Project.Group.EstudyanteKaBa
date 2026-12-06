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

            AudioManager.PlayMusic(AssetNames.MusicEnding);
        }

        private void endingReturn_Click(object sender, EventArgs e)
        {
            AudioManager.PlayMusic(AssetNames.MusicMenu);
            _mainForm.ShowScreen(new menuForm(_mainForm));
        }
    }
}
