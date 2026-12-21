using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lightweight_quiz
{
    public partial class FormStart : Form
    {
        public bool dark;
        public FormStart()
        {
            InitializeComponent();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnDm_Click(object sender, EventArgs e)
        {
            if (dark == false)
            {
                dark = true;
                this.BackColor = Color.DimGray;
                foreach(Control c in this.Controls)
                {
                    c.BackColor = Color.DimGray;
                }
            }
            else
            {
                MessageBox.Show("You are already in Dark Mode." + Environment.NewLine +
                                "Please switch to Light Mode before returning to Dark Mode.", 
                                "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnLm_Click(object sender, EventArgs e)
        {
            if (dark == true)
            {
                dark = false;
                this.BackColor = Color.White;
                foreach(Control c in this.Controls)
                {
                    c.BackColor = Color.White;
                }
            }
            else
            {
                MessageBox.Show("You are already in Light Mode." + Environment.NewLine +
                                "Please switch to Dark Mode before returning to Light Mode.",
                                "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Are you sure to exit?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (DialogResult == DialogResult.Yes)
            {
                this.Close();
            }
            if (DialogResult == DialogResult.No)
            {

            }
        }
    }
}
