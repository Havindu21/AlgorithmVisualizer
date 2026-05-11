namespace AlgorithmVisualizer.Forms
{
    partial class SortingVisualizerForm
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
            comboBox1 = new ComboBox();
            btnGenerate = new Button();
            btnStart = new Button();
            btnReset = new Button();
            lblComparisons = new Label();
            panelCanvas = new Panel();
            sortingTimer = new System.Windows.Forms.Timer(components);
            btnSettings = new Button();
            SuspendLayout();
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Insertion Sort", "Quick Sort" });
            comboBox1.Location = new Point(23, 26);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(151, 28);
            comboBox1.TabIndex = 0;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // btnGenerate
            // 
            btnGenerate.Location = new Point(193, 26);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(103, 28);
            btnGenerate.TabIndex = 1;
            btnGenerate.Text = "Generate Array";
            btnGenerate.UseVisualStyleBackColor = true;
            btnGenerate.Click += btnGenerate_Click;
            // 
            // btnStart
            // 
            btnStart.Location = new Point(312, 26);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(113, 28);
            btnStart.TabIndex = 2;
            btnStart.Text = "Start";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += btnStart_Click;
            // 
            // btnReset
            // 
            btnReset.Location = new Point(441, 26);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(97, 28);
            btnReset.TabIndex = 3;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // lblComparisons
            // 
            lblComparisons.AutoSize = true;
            lblComparisons.Location = new Point(667, 30);
            lblComparisons.Name = "lblComparisons";
            lblComparisons.Size = new Size(110, 20);
            lblComparisons.TabIndex = 4;
            lblComparisons.Text = "Comparisons: 0";
            lblComparisons.Click += lblComparisons_Click;
            // 
            // panelCanvas
            // 
            panelCanvas.BackColor = SystemColors.Window;
            panelCanvas.Location = new Point(23, 86);
            panelCanvas.Name = "panelCanvas";
            panelCanvas.Size = new Size(754, 333);
            panelCanvas.TabIndex = 5;
            panelCanvas.Paint += panelCanvas_Paint;
            // 
            // sortingTimer
            // 
            sortingTimer.Interval = 50;
            sortingTimer.Tick += sortingTimer_Tick;
            // 
            // btnSettings
            // 
            btnSettings.Location = new Point(556, 25);
            btnSettings.Name = "btnSettings";
            btnSettings.Size = new Size(94, 29);
            btnSettings.TabIndex = 6;
            btnSettings.Text = "Settings";
            btnSettings.UseVisualStyleBackColor = true;
            btnSettings.Click += btnSettings_Click;
            // 
            // SortingVisualizerForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSettings);
            Controls.Add(panelCanvas);
            Controls.Add(lblComparisons);
            Controls.Add(btnReset);
            Controls.Add(btnStart);
            Controls.Add(btnGenerate);
            Controls.Add(comboBox1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "SortingVisualizerForm";
            Text = "SortingVisualizerForm";
            Load += SortingVisualizerForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox comboBox1;
        private Button btnGenerate;
        private Button btnStart;
        private Button btnReset;
        private Label lblComparisons;
        private Panel panelCanvas;
        private System.Windows.Forms.Timer sortingTimer;
        private Button btnSettings;
    }
}