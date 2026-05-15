using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace clinic
{
    public partial class doctorinformation : Form
    {
        clinic_dbEntities5 db = new clinic_dbEntities5();
        public doctorinformation()
        {
            InitializeComponent();
          
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            InitializeComponent();
           
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();

        }

        private void button4_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = db.doctor_information.ToList();
        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void doctorinformation_Load(object sender, EventArgs e)
        {

        }
    }
}
