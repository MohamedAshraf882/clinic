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
    public partial class login : Form
    {
        public login()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            action myf = new action();
            
            string Email = textBox1.Text;
            string Pass = textBox2.Text;
            myf.ShowDialog();
            /*if ((Email=="mohamedashraf"&&Pass=="0000")||(Email=="dinamohame"&&Pass=="2222")) {
                 myf.ShowDialog();
             }
             else if (Email==""||Pass=="") {
                 MessageBox.Show(" please enter your user name and passward ");

             }
             else {
                 MessageBox.Show("invalid login");
             }*/
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void login_Load(object sender, EventArgs e)
        {

        }
    }
}
