namespace WinFormsApp_trc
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
            lblModel = new Label();
            lblValues = new Label();
            lblResult = new Label();
            txtModel = new TextBox();
            txtValues = new TextBox();
            btnCalculate = new Button();
            SuspendLayout();
            // 
            // lblModel
            // 
            lblModel.AutoSize = true;
            lblModel.Location = new Point(91, 81);
            lblModel.Name = "lblModel";
            lblModel.Size = new Size(54, 28);
            lblModel.TabIndex = 0;
            lblModel.Text = "型号";
            // 
            // lblValues
            // 
            lblValues.AutoSize = true;
            lblValues.Location = new Point(91, 183);
            lblValues.Name = "lblValues";
            lblValues.Size = new Size(73, 28);
            lblValues.TabIndex = 1;
            lblValues.Text = "TCR值";
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Location = new Point(79, 339);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(75, 28);
            lblResult.TabIndex = 2;
            lblResult.Text = "结果：";
            // 
            // txtModel
            // 
            txtModel.Location = new Point(210, 81);
            txtModel.Name = "txtModel";
            txtModel.Size = new Size(175, 34);
            txtModel.TabIndex = 3;
            // 
            // txtValues
            // 
            txtValues.Location = new Point(210, 177);
            txtValues.Name = "txtValues";
            txtValues.Size = new Size(175, 34);
            txtValues.TabIndex = 4;
            // 
            // btnCalculate
            // 
            btnCalculate.Location = new Point(210, 260);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(131, 40);
            btnCalculate.TabIndex = 5;
            btnCalculate.Text = "计算";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(910, 584);
            Controls.Add(btnCalculate);
            Controls.Add(txtValues);
            Controls.Add(txtModel);
            Controls.Add(lblResult);
            Controls.Add(lblValues);
            Controls.Add(lblModel);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblModel;
        private Label lblValues;
        private Label lblResult;
        private TextBox txtModel;
        private TextBox txtValues;
        private Button btnCalculate;
    }
}
