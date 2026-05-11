using AlgorithmVisualizer.Forms;

namespace AlgorithmVisualizer
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
        }

        private void btnSorting_Click(object sender, EventArgs e)
        {
            SortingVisualizerForm sortingForm = new SortingVisualizerForm();
            sortingForm.Show();
        }

        private void btnPathfinding_Click(object sender, EventArgs e)
        {
            PathfindingVisualizerForm pathfindingForm = new PathfindingVisualizerForm();
            pathfindingForm.Show();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
