namespace DB_PROJECT
{
    partial class browseJobFair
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
            btnSearch = new Button();
            textBox1 = new TextBox();
            cmbLocation = new ComboBox();
            cmbJobType = new ComboBox();
            dgvJobFairs = new DataGridView();
            colFairName = new DataGridViewTextBoxColumn();
            colDate = new DataGridViewTextBoxColumn();
            colTime = new DataGridViewTextBoxColumn();
            colCompany = new DataGridViewTextBoxColumn();
            colJobTitle = new DataGridViewTextBoxColumn();
            colJobType = new DataGridViewTextBoxColumn();
            colLocation = new DataGridViewTextBoxColumn();
            colSkills = new DataGridViewTextBoxColumn();
            colSalary = new DataGridViewTextBoxColumn();
            button1 = new Button();
            button2 = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvJobFairs).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Gill Sans Ultra Bold", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(203, 55);
            label1.Name = "label1";
            label1.Size = new Size(584, 39);
            label1.TabIndex = 0;
            label1.Text = "Explore Job Fairs - CareerConnect";
            // 
            // panel1
            // 
            panel1.BackgroundImageLayout = ImageLayout.None;
            panel1.Controls.Add(btnSearch);
            panel1.Controls.Add(textBox1);
            panel1.Controls.Add(cmbLocation);
            panel1.Controls.Add(cmbJobType);
            panel1.Location = new Point(35, 113);
            panel1.Name = "panel1";
            panel1.Size = new Size(919, 59);
            panel1.TabIndex = 2;
            panel1.Paint += panel1_Paint;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(716, 17);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(122, 23);
            btnSearch.TabIndex = 3;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(478, 18);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(134, 23);
            textBox1.TabIndex = 2;
            // 
            // cmbLocation
            // 
            cmbLocation.FormattingEnabled = true;
            cmbLocation.Items.AddRange(new object[] { "Islamabad", "Lahore", "Remote" });
            cmbLocation.Location = new Point(253, 18);
            cmbLocation.Name = "cmbLocation";
            cmbLocation.Size = new Size(126, 23);
            cmbLocation.TabIndex = 1;
            cmbLocation.Text = "           Location";
            // 
            // cmbJobType
            // 
            cmbJobType.FormattingEnabled = true;
            cmbJobType.Items.AddRange(new object[] { "All", "Intership", "Full-Time" });
            cmbJobType.Location = new Point(40, 18);
            cmbJobType.Name = "cmbJobType";
            cmbJobType.Size = new Size(126, 23);
            cmbJobType.TabIndex = 0;
            cmbJobType.Text = "           Job Type";
            cmbJobType.SelectedIndexChanged += cmbJobType_SelectedIndexChanged;
            // 
            // dgvJobFairs
            // 
            dgvJobFairs.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvJobFairs.Columns.AddRange(new DataGridViewColumn[] { colFairName, colDate, colTime, colCompany, colJobTitle, colJobType, colLocation, colSkills, colSalary });
            dgvJobFairs.Location = new Point(35, 215);
            dgvJobFairs.Name = "dgvJobFairs";
            dgvJobFairs.Size = new Size(942, 459);
            dgvJobFairs.TabIndex = 3;
            dgvJobFairs.CellContentClick += dataGridView1_CellContentClick_1;
            // 
            // colFairName
            // 
            colFairName.HeaderText = "Job Fair Name";
            colFairName.Name = "colFairName";
            // 
            // colDate
            // 
            colDate.HeaderText = "Date";
            colDate.Name = "colDate";
            // 
            // colTime
            // 
            colTime.HeaderText = "Time";
            colTime.Name = "colTime";
            // 
            // colCompany
            // 
            colCompany.HeaderText = "Company Name";
            colCompany.Name = "colCompany";
            // 
            // colJobTitle
            // 
            colJobTitle.HeaderText = "Job Title";
            colJobTitle.Name = "colJobTitle";
            // 
            // colJobType
            // 
            colJobType.HeaderText = "Job Type";
            colJobType.Name = "colJobType";
            // 
            // colLocation
            // 
            colLocation.HeaderText = "Location";
            colLocation.Name = "colLocation";
            // 
            // colSkills
            // 
            colSkills.HeaderText = "Required Skills";
            colSkills.Name = "colSkills";
            // 
            // colSalary
            // 
            colSalary.HeaderText = "Salary Range";
            colSalary.Name = "colSalary";
            // 
            // button1
            // 
            button1.Location = new Point(732, 703);
            button1.Name = "button1";
            button1.Size = new Size(127, 34);
            button1.TabIndex = 4;
            button1.Text = "Back to Dashboard";
            button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Location = new Point(75, 703);
            button2.Name = "button2";
            button2.Size = new Size(127, 34);
            button2.TabIndex = 5;
            button2.Text = "View Details";
            button2.UseVisualStyleBackColor = true;
            // 
            // browseJobFair
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(230, 245, 255);
            ClientSize = new Size(1006, 761);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(dgvJobFairs);
            Controls.Add(panel1);
            Controls.Add(label1);
            Name = "browseJobFair";
            Text = "browseJobFair";
            Load += browseJobFair_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvJobFairs).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Panel panel1;
        private ComboBox cmbJobType;
        private Button btnSearch;
        private TextBox textBox1;
        private ComboBox cmbLocation;
        private DataGridView dgvJobFairs;
        private DataGridViewTextBoxColumn colFairName;
        private DataGridViewTextBoxColumn colDate;
        private DataGridViewTextBoxColumn colTime;
        private DataGridViewTextBoxColumn colCompany;
        private DataGridViewTextBoxColumn colJobTitle;
        private DataGridViewTextBoxColumn colJobType;
        private DataGridViewTextBoxColumn colLocation;
        private DataGridViewTextBoxColumn colSkills;
        private DataGridViewTextBoxColumn colSalary;
        private Button button1;
        private Button button2;
    }
}