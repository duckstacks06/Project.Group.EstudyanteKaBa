using System;
using System.Windows.Forms;
using EstudyanteKaBa.Forms;
using EstudyanteKaBa.Models;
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

namespace EstudyanteKaBa
{
    public partial class gameForm : UserControl
    {
        private masterForm _mainForm; //

        public gameForm(masterForm mainForm) //
        {
            InitializeComponent(); //
            _mainForm = mainForm; //

            GameManager.Reset();   //
            StartNewRound(); //

            BackgroundImage = AssetManager.GetImage(AssetNames.BgOffice);
            BackgroundImageLayout = ImageLayout.Stretch;
            DoubleBuffered = true;
            AudioManager.PlayMusic(AssetNames.MusicGame);

            // Set panels to images
            pnlLedgerStage.BackgroundImage = AssetManager.GetImage(AssetNames.HoverLedger);
            pnlLedgerStage.BackgroundImageLayout = ImageLayout.Stretch;
            pnlCardStage.BackgroundImage = AssetManager.GetImage(AssetNames.HoverID);
            pnlCardStage.BackgroundImageLayout = ImageLayout.Stretch;


            // Set button styles to be flat and transparent
            btnInspectLedger.FlatAppearance.BorderSize = 0;
            btnInspectLedger.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnInspectLedger.FlatAppearance.MouseDownBackColor = Color.Transparent;

            Image? arrowLeftImage = AssetManager.GetImage(AssetNames.IconArrowLeft);
            // Icon Left (Game Over)
            if (arrowLeftImage != null)
            {
                gameOver.Image = new Bitmap(arrowLeftImage, new Size(100, 100));
            }

            Image? bookImage = AssetManager.GetImage(AssetNames.IconBook);
            // Icon Book
            if (bookImage != null)
            {
                btnInspectLedger.Image = new Bitmap(bookImage, new Size(120, 120));
            }
            // Icon Check
            Image? checkImage = AssetManager.GetImage(AssetNames.IconCheck);

            if (checkImage != null)
            {
                btnApprove.Image = new Bitmap(checkImage, new Size(100, 100));
            }

            btnApprove.AutoSize = false;
            btnApprove.Size = new Size(100, 100);
            btnApprove.Text = string.Empty;
            btnApprove.ImageAlign = ContentAlignment.MiddleCenter;
            btnApprove.FlatStyle = FlatStyle.Flat;
            btnApprove.FlatAppearance.BorderSize = 0;
            btnApprove.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnApprove.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnApprove.BackColor = Color.Transparent;


            // Icon Wrong
            Image? wrongImage = AssetManager.GetImage(AssetNames.IconWrong);

            if (wrongImage != null)
            {
                btnDeny.Image = new Bitmap(wrongImage, new Size(100, 100));
            }

            // Icon ID
            Image? idImage = AssetManager.GetImage(AssetNames.Icon_ID);

            if (idImage != null)
            {
                btnInspectCard.Image = new Bitmap(idImage, new Size(60, 60));
            }
            
        }

        private void gameForm_Load(object sender, EventArgs e) //
        {
        }

        private void gameOver_Click(object sender, EventArgs e) //
        {
            _mainForm.ShowScreen(new endingForm(_mainForm)); //
        }

        private void StartNewRound() //
        {
            GameManager.ProgressToNextVisitor();
            ShowVisitor();
            ShowStats();
            ResetInspectionDesk();

            string voiceName = AssetManager.GetVoice(GameManager.CurrentVisitor);
            AudioManager.PlaySfx(voiceName);
        }

        private void ShowVisitor()
        {
            Person visitor = GameManager.CurrentVisitor;
            StudentRecord record = GameManager.CurrentRecord;
            StudentIdCard card = visitor.PhysicalCard;

            picVisitor.Image = AssetManager.GetPortrait(visitor);

            lblVisitorName.Text = $"Name: {visitor.Name}";
            lblLedgerId.Text =
                $"System Record:\nAge: {record.Age}\nID: {record.IdNumber}\nCourse: {record.Major}";
            lblCardName.Text = $"Name: {visitor.Name}";
            lblCardId.Text =
                $"Student ID:\nAge: {visitor.Age}\n" +
                $"ID: {card.IdNumber}\nCourse: {card.Major}\nExpiry: {card.ExpiryYear}";
        }

        private void ShowStats() //
        {
            lblScore.Text = $"Score: {GameManager.Score}"; //
            lblMistakes.Text = $"Mistakes: {GameManager.Mistakes}"; //
        }

        private void ResetInspectionDesk()
        {
            pnlCardStage.Visible = false;
            pnlLedgerStage.Visible = false;
        }

        // --- 🖱️ BUG-FREE SEPARATED HOVER MECHANICS (FIXED FOR CHILD LABELS) ---

        // CARD TRIGGER
        private void btnInspectCard_MouseEnter(object sender, EventArgs e)
        {
            pnlCardStage.BringToFront();
            pnlCardStage.Visible = true;
        }

        private void btnInspectCard_MouseLeave(object sender, EventArgs e)
        {
            // Only hide if the cursor didn't move onto the panel surface
            if (!pnlCardStage.ClientRectangle.Contains(pnlCardStage.PointToClient(Cursor.Position)))
            {
                pnlCardStage.Visible = false;
            }
        }

        private void pnlCardStage_MouseLeave(object sender, EventArgs e)
        {
            // Clear check: Did the mouse REALLY leave the panel's outer boundaries?
            if (!pnlCardStage.ClientRectangle.Contains(pnlCardStage.PointToClient(Cursor.Position)))
            {
                pnlCardStage.Visible = false;
            }
        }

        // LEDGER TRIGGER (FIXED)
        private void btnInspectLedger_MouseEnter(object sender, EventArgs e)
        {
            pnlLedgerStage.BringToFront();
            pnlLedgerStage.Visible = true;
        }

        private void btnInspectLedger_MouseLeave(object sender, EventArgs e)
        {
            // Only hide if the cursor didn't move onto the ledger panel area
            if (!pnlLedgerStage.ClientRectangle.Contains(pnlLedgerStage.PointToClient(Cursor.Position)))
            {
                pnlLedgerStage.Visible = false;
            }
        }

        private void pnlLedgerStage_MouseLeave(object sender, EventArgs e)
        {
            // Clear check: Stops child text labels from triggering accidental close calls!
            if (!pnlLedgerStage.ClientRectangle.Contains(pnlLedgerStage.PointToClient(Cursor.Position)))
            {
                pnlLedgerStage.Visible = false;
            }
        }

        // --- ACTION CONTROLS ---

        private void btnApprove_Click(object sender, EventArgs e) //
        {
            ProcessPlayerDecision(true); //
        }

        private void btnDeny_Click(object sender, EventArgs e) //
        {
            ProcessPlayerDecision(false); //
        }

        private void ProcessPlayerDecision(bool approved) //
        {
            DecisionResult result = GameManager.Decide(approved); //

            AudioManager.PlaySfx(result.Correct ? AssetNames.SfxCorrect : AssetNames.SfxWrong);

            if (result.Correct) //
            {
                MessageBox.Show("Correct choice!\n" + result.Explanation, //
                    "Security Guard Desk", MessageBoxButtons.OK, MessageBoxIcon.Information); //
            }
            else
            {
                MessageBox.Show("Wrong choice! Security breach detected!\n" + result.Explanation, //
                    "WARNING", MessageBoxButtons.OK, MessageBoxIcon.Error); //
            }

            if (GameManager.IsGameOver) //
                _mainForm.ShowScreen(new endingForm(_mainForm)); //
            else
                StartNewRound(); //
        }

        private void picVisitor_Click(object sender, EventArgs e)
        {

        }

        private void btnInspectLedger_Click(object sender, EventArgs e)
        {

        }

        private void lblLedgerId_Click(object sender, EventArgs e)
        {

        }

        private void pnlLedgerStage_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}

