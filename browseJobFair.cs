using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DB_PROJECT
{
    public partial class browseJobFair : Form
    {
        public browseJobFair()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void browseJobFair_Load(object sender, EventArgs e)
        {
            cmbJobType.DropDownStyle = ComboBoxStyle.DropDownList;

            // Style Search Button
            btnSearch.BackColor = Color.MediumSlateBlue;
            btnSearch.ForeColor = Color.White;
            btnSearch.FlatStyle = FlatStyle.Flat;


        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            dgvJobFairs.Rows.Add("", "", "", "", "", "", "", "", "");
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void cmbJobType_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
