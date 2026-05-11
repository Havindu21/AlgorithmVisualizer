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

        private Random random = new Random();
        private Queue<(int, int)> quickSortSwaps = new Queue<(int, int)>();

        private int[] array;
        private int i = 1;
        private int j = 1;

        private int comparisons = 0;

        private bool isSorting = false;

        private int currentIndex = -1;
        private int comparingIndex = -1;

        private int arraySize = 50;
        private int animationSpeed = 50;

        private void GenerateRandomArray()
        {
            array = new int[arraySize];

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

            // If the user changes the algorithm while sorting, stop and reset state.
            sortingTimer.Stop();
            isSorting = false;
            currentIndex = -1;
            comparingIndex = -1;
            i = 1;
            j = 1;
            quickSortSwaps.Clear();

            btnStart.Enabled = true;
            btnGenerate.Enabled = true;

            panelCanvas.Invalidate();
        }

        private void lblComparisons_Click(object sender, EventArgs e)
        {
            lblComparisons.Text = $"Comparisons: {comparisons}";
        }

        private void panelCanvas_Paint(object sender, PaintEventArgs e)
        {
            if (array == null)
                return;

            Graphics g = e.Graphics;

            int barWidth = panelCanvas.Width / array.Length;

            for (int index = 0; index < array.Length; index++)
            {
                int barHeight = array[index];
                int x = index * barWidth;
                int y = panelCanvas.Height - barHeight;

                Brush brush = Brushes.SteelBlue;

                // If sorting is finished → all bars green
                if (i >= array.Length)
                {
                    brush = Brushes.Green;
                }
                else if (index == currentIndex)
                {
                    brush = Brushes.Red;      // current element
                }
                else if (index == comparingIndex)
                {
                    brush = Brushes.Orange;   // comparing element
                }

                g.FillRectangle(brush, x, y, barWidth - 2, barHeight);
            }
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            GenerateRandomArray();
        }

        private void SortingVisualizerForm_Load(object sender, EventArgs e)
        {
            GenerateRandomArray();
            sortingTimer.Interval = animationSpeed;
            comboBox1.SelectedIndex = 0;
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            if (array == null || array.Length == 0)
                return;

            btnStart.Enabled = false;
            btnGenerate.Enabled = false;

            comparisons = 0;
            UpdateComparisonLabel();

            if (comboBox1.SelectedIndex == 0)
            {
                i = 1;
                j = 1;
            }
            else
            {
                quickSortSwaps.Clear();

                int[] tempArray = (int[])array.Clone();

                GenerateQuickSortSteps(tempArray, 0, tempArray.Length - 1);
            }

            sortingTimer.Start();
        }

        private void UpdateComparisonLabel()
        {
            lblComparisons.Text = $"Comparisons: {comparisons}";
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            sortingTimer.Stop();

            isSorting = false;

            i = 1;
            j = 1;

            comparisons = 0;

            UpdateComparisonLabel();

            currentIndex = -1;
            comparingIndex = -1;

            GenerateRandomArray();

            btnStart.Enabled = true;
            btnGenerate.Enabled = true;
        }

        private void GenerateQuickSortSteps(int[] arr, int low, int high)
        {
            if (low >= high)
                return;

            int pivot = arr[high];

            int partitionIndex = low;

            for (int k = low; k < high; k++)
            {
                if (arr[k] < pivot)
                {
                    quickSortSwaps.Enqueue((k, partitionIndex));

                    int temp = arr[k];
                    arr[k] = arr[partitionIndex];
                    arr[partitionIndex] = temp;

                    partitionIndex++;
                }
            }

            quickSortSwaps.Enqueue((partitionIndex, high));

            int swapTemp = arr[partitionIndex];
            arr[partitionIndex] = arr[high];
            arr[high] = swapTemp;

            GenerateQuickSortSteps(arr, low, partitionIndex - 1);
            GenerateQuickSortSteps(arr, partitionIndex + 1, high);
        }

        private void QuickSortStep()
        {
            if (quickSortSwaps.Count == 0)
            {
                sortingTimer.Stop();

                btnStart.Enabled = true;
                btnGenerate.Enabled = true;

                return;
            }

            var swap = quickSortSwaps.Dequeue();

            int temp = array[swap.Item1];
            array[swap.Item1] = array[swap.Item2];
            array[swap.Item2] = temp;

            currentIndex = swap.Item1;
            comparingIndex = swap.Item2;

            comparisons++;

            UpdateComparisonLabel();
        }

        private void InsertionSortStep()
        {
            if (i >= array.Length)
            {
                sortingTimer.Stop();

                isSorting = false;

                btnStart.Enabled = true;
                btnGenerate.Enabled = true;

                currentIndex = -1;
                comparingIndex = -1;

                return;
            }

            currentIndex = i;
            comparingIndex = j - 1;

            comparisons++;
            UpdateComparisonLabel();

            if (j > 0 && array[j] < array[j - 1])
            {
                int temp = array[j];
                array[j] = array[j - 1];
                array[j - 1] = temp;

                j--;
            }
            else
            {
                i++;
                j = i;
            }
        }

        private void sortingTimer_Tick(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex == 0)
            {
                InsertionSortStep();
            }
            else
            {
                QuickSortStep();
            }

            panelCanvas.Invalidate();
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            SettingsForm settingsForm = new SettingsForm(SettingsForm.SettingsMode.Sorting);

            if (settingsForm.ShowDialog() == DialogResult.OK)
            {
                arraySize = settingsForm.ArraySize;

                animationSpeed = settingsForm.AnimationSpeed;

                sortingTimer.Interval = animationSpeed;

                GenerateRandomArray();
            }
        }
    }
}
