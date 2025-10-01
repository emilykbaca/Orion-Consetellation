// Programmer: Emily Baca
// Class: CIS 3000
// Purpose of Program: Orion Constellation Project

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Orion_Consetellation_Baca
{
    public partial class Form1 : Form
    {
        private Label[] starLabels; // Array to hold labels for star names in the Orion Constellation
        public Form1()
        {
            InitializeComponent();
            starLabels = new[] {betelgeuseLabel,meissaLabel,aalnitakLabel, alnilamLabel, miltakaLabel,saiphLabel,rigelLabel};
        } // Initialize the starLabels array with label control for each star 
        // misspelled alnitika wrong in label name by accident
        private void showStarNamesButton_Click(object sender, EventArgs e)
        {
            foreach (var starNames in starLabels) // Iterate through each label in the starLabels array
            {
               starNames.Visible = true; // Shows star names
            }
        }

        private void hideStarNamesButton_Click(object sender, EventArgs e)
        {
            foreach (var starNames in starLabels)
            {
                starNames.Visible = false; // Hides star names
            }
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
