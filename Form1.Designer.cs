namespace Lab_23
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox inputA;
        private System.Windows.Forms.Button btnPlot;
        private System.Windows.Forms.Label lblA;


        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.inputA = new System.Windows.Forms.TextBox();
            this.btnPlot = new System.Windows.Forms.Button();
            this.lblA = new System.Windows.Forms.Label();
            this.SuspendLayout();

            this.inputA.Location = new System.Drawing.Point(80, 12);
            this.inputA.Name = "inputA";
            this.inputA.Size = new System.Drawing.Size(100, 22);
            this.inputA.TabIndex = 0;
            this.inputA.Text = "40";

            this.btnPlot.Location = new System.Drawing.Point(200, 10);
            this.btnPlot.Name = "btnPlot";
            this.btnPlot.Size = new System.Drawing.Size(120, 25);
            this.btnPlot.TabIndex = 1;
            this.btnPlot.Text = "Побудувати графік";
            this.btnPlot.UseVisualStyleBackColor = true;
            this.btnPlot.Click += new System.EventHandler(this.buttonDraw_Click);

            this.lblA.AutoSize = true;
            this.lblA.Location = new System.Drawing.Point(30, 15);
            this.lblA.Name = "lblA";
            this.lblA.Size = new System.Drawing.Size(20, 16);
            this.lblA.Text = "a:";

            this.ClientSize = new System.Drawing.Size(800, 600);
            this.Controls.Add(this.lblA);
            this.Controls.Add(this.btnPlot);
            this.Controls.Add(this.inputA);
            this.Name = "Form1";
            this.Text = "Графік параметричної кривої (варіант 11)";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}