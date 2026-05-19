using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EmployeeApplication
{
    public partial class frmComputeSalary : Form
    {
        public frmComputeSalary()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string fname = textBox1.Text;
            string lname = textBox2.Text;
            string e_dept = textBox3.Text;
            string title = textBox4.Text;
            double rate = Convert.ToDouble(textBox5.Text);
            int hours = Convert.ToInt32(textBox6.Text);

            PartTimeEmployee compute = new PartTimeEmployee(fname, lname, e_dept, title);
            compute.computeSalary(hours, rate);
            label10.Text = fname;
            label11.Text = lname;
            label12.Text = compute.getSalary().ToString("");

        }
    }
}
