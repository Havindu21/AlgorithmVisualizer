namespace AlgorithmVisualizer
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnSorting = new Button();
            btnPathfinding = new Button();
            btnExit = new Button();
            SuspendLayout();
            // 
            // btnSorting
            // 
            btnSorting.Location = new Point(293, 106);
            btnSorting.Name = "btnSorting";
            btnSorting.Size = new Size(204, 42);
            btnSorting.TabIndex = 0;
            btnSorting.Text = "Sorting Visualizer";
            btnSorting.UseVisualStyleBackColor = true;
            btnSorting.Click += btnSorting_Click;
            // 
            // btnPathfinding
            // 
            btnPathfinding.Location = new Point(293, 201);
            btnPathfinding.Name = "btnPathfinding";
            btnPathfinding.Size = new Size(204, 42);
            btnPathfinding.TabIndex = 1;
            btnPathfinding.Text = "Pathfinding Visualizer";
            btnPathfinding.UseVisualStyleBackColor = true;
            btnPathfinding.Click += btnPathfinding_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(293, 295);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(204, 42);
            btnExit.TabIndex = 2;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnExit);
            Controls.Add(btnPathfinding);
            Controls.Add(btnSorting);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Algorithm Visualizer";
            Load += MainForm_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button btnSorting;
        private Button btnPathfinding;
        private Button btnExit;
    }
}
