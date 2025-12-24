namespace WinFormsApp6
{
    partial class Form1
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
            btnBMI = new Button();
            height = new Label();
            weight = new Label();
            lblOutput = new Label();
            txtHeight = new TextBox();
            txtWeight = new TextBox();
            SuspendLayout();
            // 
            // btnBMI
            // 
            btnBMI.Location = new Point(285, 43);
            btnBMI.Name = "btnBMI";
            btnBMI.Size = new Size(70, 52);
            btnBMI.TabIndex = 0;
            btnBMI.Text = "計算BMI";
            btnBMI.UseVisualStyleBackColor = true;
            btnBMI.Click += btnBMI_Click;
            // 
            // height
            // 
            height.Location = new Point(33, 27);
            height.Name = "height";
            height.Size = new Size(100, 20);
            height.TabIndex = 1;
            height.Text = "身高（公分）:";
            // 
            // weight
            // 
            weight.Location = new Point(33, 75);
            weight.Name = "weight";
            weight.Size = new Size(100, 23);
            weight.TabIndex = 2;
            weight.Text = "體重（公斤） :";
            // 
            // lblOutput
            // 
            lblOutput.Location = new Point(33, 123);
            lblOutput.Name = "lblOutput";
            lblOutput.Size = new Size(322, 48);
            lblOutput.TabIndex = 3;
            // 
            // txtHeight
            // 
            txtHeight.Location = new Point(129, 27);
            txtHeight.Name = "txtHeight";
            txtHeight.Size = new Size(124, 23);
            txtHeight.TabIndex = 4;
            // 
            // txtWeight
            // 
            txtWeight.Location = new Point(129, 72);
            txtWeight.Name = "txtWeight";
            txtWeight.Size = new Size(124, 23);
            txtWeight.TabIndex = 5;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(424, 214);
            Controls.Add(txtWeight);
            Controls.Add(txtHeight);
            Controls.Add(lblOutput);
            Controls.Add(weight);
            Controls.Add(height);
            Controls.Add(btnBMI);
            Name = "Form1";
            Text = "BMI計算機";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnBMI;
        private Label height;
        private Label weight;
        private Label lblOutput;
        private TextBox txtHeight;
        private TextBox txtWeight;
    }
}
