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
    public partial class doctors_edit : Form
    {
       clinic_dbEntities5 db = new clinic_dbEntities5();
        doctor_information _doctor_Information = null;
        public doctors_edit()
        {
            InitializeComponent();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            
           
        }

        private void button1_Click(object sender, EventArgs e)
        {
            db.doctor_information.Add(new doctor_information()
            {
                Name = textBox4.Text,
                Spicialization = textBox3.Text,
                Degree = textBox1.Text,
                Gender = radioButton1.Checked || false,
                Date_of_start = dateTimePicker1.Value,
                Mobile_Number = textBox2.Text,
                Work_time = (textBox5.Text),

            }) ;
            db.SaveChanges();
            MessageBox.Show("Information is Add");
            ClearData();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void doctors_edit_Load(object sender, EventArgs e)
        {

        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            int ID = Convert.ToInt32(textBox6.Text);
            _doctor_Information= db.doctor_information.Find(ID);
            if (_doctor_Information != null)
            {
                textBox4.Text = _doctor_Information.Name;
                textBox3.Text = _doctor_Information.Spicialization;
                textBox1.Text = _doctor_Information.Degree;
                if (_doctor_Information.Gender == true)
                {
                    radioButton1.Checked = true;
                }
                else
                {
                    radioButton2.Checked = true;
                }
                dateTimePicker1.Value = Convert.ToDateTime(_doctor_Information.Date_of_start);
                textBox2.Text = _doctor_Information.Mobile_Number;
                textBox5.Text = _doctor_Information.Work_time;


            }
            else {
                MessageBox.Show("doctor not found");
            }       
        }

        private void button3_Click(object sender, EventArgs e)
        {
            _doctor_Information.Name = textBox4.Text;
            _doctor_Information.Mobile_Number = textBox2.Text;
            _doctor_Information.Spicialization = textBox3.Text;
            _doctor_Information.Work_time = textBox5.Text;
            _doctor_Information.Degree = textBox1.Text;
            _doctor_Information.Gender = radioButton1.Checked || false;
            _doctor_Information.Date_of_start = dateTimePicker1.Value;
           
            db.SaveChanges();
            MessageBox.Show("information is update");
            ClearData();


        }
        private void ClearData() {
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
            textBox5.Text = "";
            radioButton1.Checked = false;
        
        }
        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            db.doctor_information.Remove(_doctor_Information);
            db.SaveChanges();
            MessageBox.Show("doctor information is delet");
            ClearData();
        }
    }
}
