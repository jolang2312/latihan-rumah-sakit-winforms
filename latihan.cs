using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;

namespace latihanRumahsakit
{
    public partial class latihan : Form
    {

        private string usernameBenar = "joko";
        private string passwordBenar = "12345";
        
        public latihan()
        {
            InitializeComponent();
        }
        private void Form2_Load(object sender, EventArgs e)
        {
           
            textBox2.UseSystemPasswordChar = true;
            
        }

        private void buttonView_Click(object sender, EventArgs e)
        {
            
   

           
                textBox2.UseSystemPasswordChar = false;
               
        }

        private void t-extBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text.Trim();
            string password = textBox2.Text;

            if (username == "")
            {
                MessageBox.Show(
                    "username tidak boleh kosong",
                    "peringatan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                textBox1.Focus();
                return;
            }

            if(password == "")
            {
                MessageBox.Show(
                    "password tidak boleh kosong",
                    "peringatan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                textBox2.Focus();
                return;
            }

            if (username == usernameBenar && password == passwordBenar)
            {
                MessageBox.Show(
                    "login berhasil!\nselamat datang " + username + ".",
                    "login berhasil",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

            }
            else if (username != usernameBenar && password != passwordBenar)
            { 
                MessageBox.Show(
                    "username dan password",
                    "login gagal",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                textBox1.Focus();
            }
            else if (username != usernameBenar)
            {
                MessageBox.Show(
                    "username salah",
                    "login gagal",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                textBox1.Focus();
            }
            else if(password != passwordBenar)
            {
                MessageBox.Show(
                    "password salah",
                    "login gagal",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                textBox1.Focus();
            }
        }
       

        private void latihan_Load(object sender, EventArgs e)
        {
            
            textBox2.UseSystemPasswordChar = true;
            
        }

        private void btnView_Click(object sender, EventArgs e)
        {
         
                textBox2.UseSystemPasswordChar = false;
                
           
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
