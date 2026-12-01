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
        private masterForm _mainForm;

        public gameForm(masterForm mainForm)
        {
            InitializeComponent();
            _mainForm = mainForm;

            GameManager.Reset();   // any path into this screen = a fresh game
            StartNewRound();
        }

        private void gameForm_Load(object sender, EventArgs e)
        {
        }

        private void gameOver_Click(object sender, EventArgs e)
        {
            _mainForm.ShowScreen(new endingForm(_mainForm));
        }

        private void StartNewRound()
        {
            GameManager.ProgressToNextVisitor();
            ShowVisitor();
            ShowStats();
        }

        // DISPLAY ONLY: reads data, never decides anything
        private void ShowVisitor()
        {
            Person visitor = GameManager.CurrentVisitor;
            StudentRecord record = GameManager.CurrentRecord;
            StudentIdCard card = visitor.PhysicalCard;   // no "is Student / is Anomaly" needed

            lblVisitorName.Text = $"Name: {visitor.Name}";
            lblLedgerId.Text = $"System Record: ID {record.IdNumber} | {record.Major}";
            lblCardId.Text = $"ID Card: {card.IdNumber} | {card.Major} | Valid until {card.ExpiryYear}";
        }

        private void ShowStats()
        {
            lblScore.Text = $"Score: {GameManager.Score}";
            lblMistakes.Text = $"Mistakes: {GameManager.Mistakes}";
        }

        private void btnApprove_Click(object sender, EventArgs e)
        {
            ProcessPlayerDecision(true);
        }

        private void btnDeny_Click(object sender, EventArgs e)
        {
            ProcessPlayerDecision(false);
        }

        private void ProcessPlayerDecision(bool approved)
        {
            DecisionResult result = GameManager.Decide(approved);

            if (result.Correct)
            {
                MessageBox.Show("Correct choice!\n" + result.Explanation,
                    "Security Guard Desk", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Wrong choice! Security breach detected!\n" + result.Explanation,
                    "WARNING", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            if (GameManager.IsGameOver)
                _mainForm.ShowScreen(new endingForm(_mainForm));
            else
                StartNewRound();
        }

        private void lblScore_Click(object sender, EventArgs e)
        {

        }
    }
}
