namespace DB_PROJECT
{
    partial class Job_Posting_Details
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
            panel1 = new Panel();
            label3 = new Label();
            label2 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(270, 72);
            label1.Name = "label1";
            label1.Size = new Size(425, 32);
            label1.TabIndex = 0;
            label1.Text = "Job Posting Details - CareerConnect";
            // 
            // panel1
            // 
            panel1.Controls.Add(label8);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label3);
            panel1.Location = new Point(90, 132);
            panel1.Name = "panel1";
            panel1.Size = new Size(806, 595);
            panel1.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.PeachPuff;
            label3.Font = new Font("Elephant", 15.7499981F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.Location = new Point(72, 28);
            label3.Name = "label3";
            label3.Size = new Size(123, 27);
            label3.TabIndex = 2;
            label3.Text = "Job Title:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.PeachPuff;
            label2.Font = new Font("Elephant", 15.7499981F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.Location = new Point(72, 77);
            label2.Name = "label2";
            label2.Size = new Size(129, 27);
            label2.TabIndex = 3;
            label2.Text = "Company:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.PeachPuff;
            label4.Font = new Font("Elephant", 15.7499981F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label4.Location = new Point(72, 131);
            label4.Name = "label4";
            label4.Size = new Size(125, 27);
            label4.TabIndex = 4;
            label4.Text = "Job Type:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.PeachPuff;
            label5.Font = new Font("Elephant", 15.7499981F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label5.Location = new Point(72, 189);
            label5.Name = "label5";
            label5.Size = new Size(101, 27);
            label5.TabIndex = 5;
            label5.Text = "Salary:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.PeachPuff;
            label6.Font = new Font("Elephant", 15.7499981F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label6.Location = new Point(72, 246);
            label6.Name = "label6";
            label6.Size = new Size(202, 27);
            label6.TabIndex = 6;
            label6.Text = "Skills Required:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.PeachPuff;
            label7.Font = new Font("Elephant", 15.7499981F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label7.Location = new Point(72, 304);
            label7.Name = "label7";
            label7.Size = new Size(124, 27);
            label7.TabIndex = 7;
            label7.Text = "Location:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.PeachPuff;
            label8.Font = new Font("Elephant", 15.7499981F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label8.Location = new Point(72, 358);
            label8.Name = "label8";
            label8.Size = new Size(156, 27);
            label8.TabIndex = 8;
            label8.Text = "Description:";
            // 
            // Job_Posting_Details
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(240, 245, 255);
            ClientSize = new Size(984, 761);
            Controls.Add(panel1);
            Controls.Add(label1);
            Name = "Job_Posting_Details";
            Text = "Job_Posting_Details";
            Load += Job_Posting_Details_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Panel panel1;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label2;
        private Label label3;
    }
}