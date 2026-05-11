namespace AlgorithmVisualizer.Forms
{
    partial class SettingsForm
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
            label1 = new Label();
            numArraySize = new NumericUpDown();
            numSpeed = new NumericUpDown();
            label2 = new Label();
            btnSave = new Button();
            ((System.ComponentModel.ISupportInitialize)numArraySize).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numSpeed).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(298, 130);
            label1.Name = "label1";
            label1.Size = new Size(82, 20);
            label1.TabIndex = 0;
            label1.Text = "Array Size :";
            // 
            // numArraySize
            // 
            numArraySize.Location = new Point(408, 123);
            numArraySize.Maximum = new decimal(new int[] { 200, 0, 0, 0 });
            numArraySize.Minimum = new decimal(new int[] { 10, 0, 0, 0 });
            numArraySize.Name = "numArraySize";
            numArraySize.Size = new Size(150, 27);
            numArraySize.TabIndex = 1;
            numArraySize.Value = new decimal(new int[] { 50, 0, 0, 0 });
            // 
            // numSpeed
            // 
            numSpeed.Location = new Point(408, 185);
            numSpeed.Maximum = new decimal(new int[] { 500, 0, 0, 0 });
            numSpeed.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numSpeed.Name = "numSpeed";
            numSpeed.Size = new Size(150, 27);
            numSpeed.TabIndex = 3;
            numSpeed.Value = new decimal(new int[] { 50, 0, 0, 0 });
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(216, 187);
            label2.Name = "label2";
            label2.Size = new Size(164, 20);
            label2.TabIndex = 2;
            label2.Text = "Animation Speed (ms) :";
            // 
            // btnSave
            // 
            btnSave.Location = new Point(337, 260);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(113, 38);
            btnSave.TabIndex = 4;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // SettingsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSave);
            Controls.Add(numSpeed);
            Controls.Add(label2);
            Controls.Add(numArraySize);
            Controls.Add(label1);
            Name = "SettingsForm";
            Text = "SettingsForm";
            Load += SettingsForm_Load;
            ((System.ComponentModel.ISupportInitialize)numArraySize).EndInit();
            ((System.ComponentModel.ISupportInitialize)numSpeed).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private NumericUpDown numArraySize;
        private NumericUpDown numSpeed;
        private Label label2;
        private Button btnSave;
    }
}