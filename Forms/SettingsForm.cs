using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AlgorithmVisualizer.Forms
{
    public partial class SettingsForm : Form
    {
        public enum SettingsMode
        {
            Sorting,
            Pathfinding
        }

        private readonly SettingsMode mode;

        public SettingsForm()
            : this(SettingsMode.Sorting)
        {
        }

        public SettingsForm(SettingsMode mode)
        {
            InitializeComponent();
            this.mode = mode;
        }

        private void SettingsForm_Load(object sender, EventArgs e)
        {
            if (mode == SettingsMode.Pathfinding)
            {
                Text = "Pathfinding Settings";
                label1.Text = "Grid Size :";

                // Reasonable bounds for grid sizing.
                numArraySize.Minimum = 10;
                numArraySize.Maximum = 60;

                label2.Text = "Animation Speed (ms) :";
                numSpeed.Minimum = 1;
                numSpeed.Maximum = 500;
            }
            else
            {
                Text = "Sorting Settings";
                label1.Text = "Array Size :";
                label2.Text = "Animation Speed (ms) :";
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }

        public int ArraySize
        {
            get { return (int)numArraySize.Value; }
        }

        public int GridSize
        {
            get { return (int)numArraySize.Value; }
        }

        public int AnimationSpeed
        {
            get { return (int)numSpeed.Value; }
        }
    }
}
