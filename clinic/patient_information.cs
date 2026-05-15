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

    public partial class patient_information : Form
    {
        clinic_dbEntities5 db = new clinic_dbEntities5();
        public patient_information()
        {
            InitializeComponent();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = db.patient_information_1.ToList();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void patient_information_Load(object sender, EventArgs e)
        {

        }
    }
}
