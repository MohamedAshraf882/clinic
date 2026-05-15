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
   
    public partial class patientbook : Form
    {
        patient_information_1 _patient_information_1 = null;
        clinic_dbEntities5 db = new clinic_dbEntities5();
        
        public patientbook()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            patientbook myc = new patientbook();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            
           
        }

        private void patientbook_Load(object sender, EventArgs e)
        {

        }
        private void ClearData()
        {
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
            

        }
        private void button1_Click(object sender, EventArgs e)
        {
         
            db.patient_information_1.Add(new patient_information_1()
            {
                Name = textBox3.Text,
                Mobile_Number = textBox2.Text,
                Adress = textBox2.Text,
                Date_of_Reservation = dateTimePicker1.Value,
                Doctor_of_patient = textBox4.Text,
                Gender = radioButton1.Checked || false,
                Payment = checkBox1.Checked,


            });

             db.SaveChanges();
            MessageBox.Show("Information is Add");
            ClearData();

        }

        private void button3_Click(object sender, EventArgs e)
        {

            _patient_information_1.Name = textBox3.Text;
            _patient_information_1.Mobile_Number = textBox1.Text;
            _patient_information_1.Adress = textBox2.Text;
            _patient_information_1.Date_of_Reservation = dateTimePicker1.Value;
            _patient_information_1.Doctor_of_patient = textBox4.Text;
            _patient_information_1.Gender = radioButton1.Checked || false;
            _patient_information_1.Payment = checkBox1.Checked;
            db.SaveChanges();
            MessageBox.Show("information is update");
            ClearData();
        }

        private void button4_Click_1(object sender, EventArgs e)
        {


            int ID = Convert.ToInt32(textBox5.Text);



           _patient_information_1= db.patient_information_1.Find(ID);
            if (_patient_information_1 != null) 
            {

                textBox3.Text = _patient_information_1.Name;
                textBox1.Text = _patient_information_1.Mobile_Number;
                textBox2.Text = _patient_information_1.Adress;
                dateTimePicker1.Value = Convert.ToDateTime(_patient_information_1.Date_of_Reservation);
                if (_patient_information_1.Gender == true)
                {
                    radioButton1.Checked = true;
                }
                else
                {
                    radioButton2.Checked = true;
                }

                checkBox1.Checked = Convert.ToBoolean(_patient_information_1.Payment);


            }

            else
            {
                MessageBox.Show("patient is not found");
            }
        }
        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            db.patient_information_1.Remove(_patient_information_1);
            db.SaveChanges();
            MessageBox.Show("patient information is delet");
            ClearData();
        }
    }
}
