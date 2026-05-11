using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AlgorithmVisualizer.Forms
{
    public partial class SortingVisualizerForm : Form
    {

        private int[] array;
        private Random random = new Random();

        private void GenerateRandomArray()
        {
            array = new int[50];

            for (int i = 0; i < array.Length; i++)
            {
                array[i] = random.Next(10, 400);
            }

            panelCanvas.Invalidate();
        }

        public SortingVisualizerForm()
        {
            InitializeComponent();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lblComparisons_Click(object sender, EventArgs e)
        {

        }

        private void panelCanvas_Paint(object sender, PaintEventArgs e)
        {
            if (array == null)
                return;

            Graphics g = e.Graphics;

            int barWidth = panelCanvas.Width / array.Length;

            for (int i = 0; i < array.Length; i++)
            {
                int barHeight = array[i];

                int x = i * barWidth;

                int y = panelCanvas.Height - barHeight;

                g.FillRectangle(
                    Brushes.SteelBlue,
                    x,
                    y,
                    barWidth - 2,
                    barHeight
                );
            }
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            GenerateRandomArray();
        }

        private void SortingVisualizerForm_Load(object sender, EventArgs e)
        {
            GenerateRandomArray();
        }
    }
}
