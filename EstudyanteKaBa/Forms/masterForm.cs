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
        public masterForm()
        {
            InitializeComponent();

            RunSystemTest();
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

        private void RunSystemTest()
        {
            Debug.WriteLine("=== STARTING ESTUDYANTE KABA SYSTEM TEST ===");

            // Run 5 simulation rounds
            for (int i = 1; i <= 5; i++)
            {
                Debug.WriteLine($"\n--- VISITOR #{i} APPROACHES THE DESK ---");

                // 1. The factory generates a random person and updates the system registry
                GameManager.ProgressToNextVisitor();
                Person visitor = GameManager.CurrentVisitor!;

                // 2. Retrieve their physical paper card data
                string physicalCardId = "";
                if (visitor is Student student)
                {
                    physicalCardId = student.PhysicalCard.IdNumber;
                }
                else if (visitor is Anomaly anomaly)
                {
                    physicalCardId = anomaly.PhysicalCard.IdNumber;
                }

                // 3. Retrieve what your desktop secure system says it SHOULD be
                string expectedRegistryId = GameManager.SystemDatabase[visitor.Name];

                // 4. Print out what the player "sees" on screen
                Debug.WriteLine($"Visitor Name: {visitor.Name}");
                Debug.WriteLine($"ID Printed on Card: {physicalCardId}");
                Debug.WriteLine($"ID in your Desk Registry: {expectedRegistryId}");

                // 5. Run the verification simulation check
                if (physicalCardId != expectedRegistryId)
                {
                    Debug.WriteLine(">>> PLAYER ACTION REQUIRED: This is an ANOMALY! Deny entry!");
                }
                else
                {
                    Debug.WriteLine(">>> PLAYER ACTION REQUIRED: Clear match! Approve entry.");
                }

                // 6. Double check our OOP Polymorphism rules work perfectly:
                // Anomaly should return false, Student should return true.
                Debug.WriteLine($"[System OOP Check] Underlying Object Class Type: {visitor.GetType().Name}");
                Debug.WriteLine($"[System OOP Check] VerifyDocuments() Evaluation Result: {visitor.VerifyDocuments()}");
            }

            Debug.WriteLine("\n=== SYSTEM TEST COMPLETE ===");
        }
    }
}
