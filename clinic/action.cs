using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace clinic
{
    public partial class action : Form
    {
        public action()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            patientbook mycc = new patientbook();
            mycc.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            doctorinformation myc = new doctorinformation();
            myc.ShowDialog();
           

           
        }

        private void button4_Click(object sender, EventArgs e)
        {
            doctors_edit mydd = new doctors_edit();
            mydd.ShowDialog();

        }

        private void button3_Click(object sender, EventArgs e)
        {
            patient_information mypp = new patient_information();
            mypp.ShowDialog();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            patient_information pp = new patient_information();
            pp.ShowDialog();
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            doctorinformation dd = new doctorinformation();
            dd.ShowDialog();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void toolStripContainer1_TopToolStripPanel_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void action_Load(object sender, EventArgs e)
        {

        }
    }
}
