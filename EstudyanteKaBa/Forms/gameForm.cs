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
            StartNewRound();
        }

        private void gameForm_Load(object sender, EventArgs e)
        {

        }

        private void gameOver_Click(object sender, EventArgs e)
        {
            // opens the ending form
            _mainForm.ShowScreen(new endingForm(_mainForm));
        }

        private void StartNewRound()
        {
            // 1. Generate the person and register them
            GameManager.ProgressToNextVisitor();

            // 2. Clear UI to mirror the new Person's properties
            Person visitor = GameManager.CurrentVisitor;
            lblVisitorName.Text = $"Name: {visitor.Name}";
            lblLedgerId.Text = $"System Record ID: {GameManager.SystemDatabase[visitor.Name]}";

            // 3. Extract the card data depending on the implementation class
            if (visitor is Student student)
            {
                lblCardId.Text = $"ID Card: {student.PhysicalCard.IdNumber}";
            }
            else if (visitor is Anomaly anomaly)
            {
                lblCardId.Text = $"ID Card: {anomaly.PhysicalCard.IdNumber}";
            }

            // Update stats layout
            lblScore.Text = $"Score: {GameManager.Score}";
            lblMistakes.Text = $"Mistakes: {GameManager.Mistakes}";
        }

        private void btnApprove_Click(object sender, EventArgs e)
        {
            // Polymorphism in action: VerifyDocuments tells us if they are safe (True = Student)
            bool isCorrectDecision = GameManager.CurrentVisitor.VerifyDocuments();

            ProcessPlayerDecision(isCorrectDecision);
        }

        private void btnDeny_Click(object sender, EventArgs e)
        {
            // If VerifyDocuments is false, it's an Anomaly. Denying them means a correct choice!
            bool isCorrectDecision = !GameManager.CurrentVisitor.VerifyDocuments();

            ProcessPlayerDecision(isCorrectDecision);
        }
        private void ProcessPlayerDecision(bool isCorrect)
        {
            if (isCorrect)
            {
                GameManager.Score += 1;
                MessageBox.Show("Correct choice!", "Security Guard Desk", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                GameManager.Mistakes += 1;
                MessageBox.Show("Wrong choice! Security breach detected!", "WARNING", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            // Check Lose Condition (e.g., 3 mistakes and game over)
            if (GameManager.Mistakes >= 3)
            {
                _mainForm.ShowScreen(new endingForm(_mainForm)); ;
                // Trigger your endingPanel load sequence here
            }
            else
            {
                StartNewRound(); // Load next character
            }
        }
    }
}
