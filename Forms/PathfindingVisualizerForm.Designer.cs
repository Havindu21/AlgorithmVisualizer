namespace AlgorithmVisualizer.Forms
{
    partial class PathfindingVisualizerForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            panelGrid = new Panel();
            btnStart = new Button();
            btnClear = new Button();
            btnSettings = new Button();
            lblMode = new Label();
            pathTimer = new System.Windows.Forms.Timer(components);
            SuspendLayout();
            // 
            // panelGrid
            // 
            panelGrid.BackColor = SystemColors.Window;
            panelGrid.Location = new Point(24, 72);
            panelGrid.Name = "panelGrid";
            panelGrid.Size = new Size(752, 314);
            panelGrid.TabIndex = 0;
            panelGrid.Paint += panelGrid_Paint;
            panelGrid.MouseDown += panelGrid_MouseDown;
            panelGrid.MouseMove += panelGrid_MouseMove;
            panelGrid.MouseUp += panelGrid_MouseUp;
            // 
            // btnStart
            // 
            btnStart.Location = new Point(24, 24);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(94, 29);
            btnStart.TabIndex = 1;
            btnStart.Text = "Start";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += btnStart_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(132, 24);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(94, 29);
            btnClear.TabIndex = 2;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnSettings
            // 
            btnSettings.Location = new Point(240, 24);
            btnSettings.Name = "btnSettings";
            btnSettings.Size = new Size(94, 29);
            btnSettings.TabIndex = 3;
            btnSettings.Text = "Settings";
            btnSettings.UseVisualStyleBackColor = true;
            btnSettings.Click += btnSettings_Click;
            // 
            // lblMode
            // 
            lblMode.AutoSize = true;
            lblMode.Location = new Point(103, 402);
            lblMode.Name = "lblMode";
            lblMode.Size = new Size(600, 20);
            lblMode.TabIndex = 4;
            lblMode.Text = "Please place both a Start tile (Shift+Left click) and an End tile (Right click) before starting.";
            lblMode.Click += lblMode_Click;
            // 
            // pathTimer
            // 
            pathTimer.Interval = 30;
            pathTimer.Tick += pathTimer_Tick;
            // 
            // PathfindingVisualizerForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblMode);
            Controls.Add(btnSettings);
            Controls.Add(btnClear);
            Controls.Add(btnStart);
            Controls.Add(panelGrid);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "PathfindingVisualizerForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Pathfinding Visualizer";
            FormClosing += PathfindingVisualizerForm_FormClosing;
            Load += PathfindingVisualizerForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panelGrid;
        private Button btnStart;
        private Button btnClear;
        private Button btnSettings;
        private Label lblMode;
        private System.Windows.Forms.Timer pathTimer;
    }
}