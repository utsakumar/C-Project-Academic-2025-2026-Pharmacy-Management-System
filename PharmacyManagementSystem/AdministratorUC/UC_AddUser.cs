using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PharmacyManagementSystem.AdministratorUC
{
    public partial class UC_AddUser : UserControl
    {
        function fn = new function();
        String query;
        public UC_AddUser()
        {
            InitializeComponent();
        }

        private void btnSignUp_Click(object sender, EventArgs e)
        {
            if (txtUserRole.SelectedIndex == -1 ||
        txtName.Text == "" ||
        txtDob.Text == "" ||
        txtMobileNo.Text == "" ||
        txtEmail.Text == "" ||
        txtUsername.Text == "" ||
        txtPassword.Text == "")
            {
                MessageBox.Show("Please fill all fields.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (txtMobileNo.Text.Length != 11 || !txtMobileNo.Text.All(char.IsDigit))
            {
                MessageBox.Show("Mobile number must be 11 digits.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!txtEmail.Text.EndsWith("@gmail.com"))
            {
                MessageBox.Show("Email must contain @gmail.com", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            String role = txtUserRole.Text;
            String name = txtName.Text;
            String dob = txtDob.Text;
            Int64 mobile = Int64.Parse(txtMobileNo.Text);
            String email = txtEmail.Text;
            String username = txtUsername.Text;
            String pass = txtPassword.Text;

            try
            {
                query = "insert into users (userRole,name,dob,mobile,email,username,pass) values ('"+role+ "','"+name+ "','"+dob+"',"+mobile+ ",'"+email+ "','"+username+ "','"+pass+"')";
                fn.setData(query, "Sign Up Successful.");
            }
            catch (Exception)
            {
                MessageBox.Show("Username Allready exist.","Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            clearAll();
        }

        public void clearAll()
        {
            txtName.Clear();
            txtDob.ResetText();
            txtMobileNo.Clear();
            txtEmail.Clear();
            txtUsername.Clear();
            txtPassword.Clear();
            txtUserRole.SelectedIndex = -1;
        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {
            query = "select * from users where username='"+txtUsername.Text+"'";
            DataSet ds = fn.getData(query);
            if (ds.Tables[0].Rows.Count == 0)
            {
                pictureBox1.ImageLocation = @"C:\Users\Dell\Desktop\pharmacy\m4\icon\yes.png";
            }
            else
            {
                pictureBox1.ImageLocation = @"C:\Users\Dell\Desktop\pharmacy\m4\icon\no.png";
            }
        }
    }
}
