using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;
using System.Data.SqlClient;



namespace EMPLOYEE_PAYROLL
{
    public partial class Form1 : Form
    {

        string cs = ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;

        public Form1()
        {
            InitializeComponent();
            total_NetSalary();
            BindGridView();
            total_Employee();
        }

        private void txtId_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtId.Text))
            {
                txtId.Focus();
                errorProvider1.SetError(this.txtId, "Please Enter ID!!");
            }
            else
            {
                errorProvider1.Clear();
            }
        }

        private void txtName_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtName.Text))
            {
                txtName.Focus();
                errorProvider1.SetError(this.txtName, "Please Enter Name !!");
            }
            else
            {
                errorProvider1.Clear();
            }
        }

        private void txtDesgn_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtDesgn.Text))
            {
                txtDesgn.Focus();
                errorProvider1.SetError(this.txtDesgn, "Please Enter Designation!!");
            }
            else
            {
                errorProvider1.Clear();
            }
        }

        private void txtBpay_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtBpay.Text))
            {
                txtBpay.Focus();
                errorProvider1.SetError(this.txtBpay, "Please Enter Basic Pay!!");
            }
            else
            { 
                errorProvider1.Clear();
        }
    }

        private void txtBpay_TextChanged(object sender, EventArgs e)
        {
            int CA, MA, HR,grossPay,IT,netSalary;
            int  basicpay = 0;
            if(string.IsNullOrEmpty(txtBpay.Text))
            {
                txtBpay.Focus();
                errorProvider4.SetError(this.txtBpay, "Please Fill Required Field !!");
            }
            else
            {
                errorProvider4.Clear();
                basicpay = Convert.ToInt32(txtBpay.Text);
            }
            
            if (basicpay >= 40000) 
            {
                CA = (int)(basicpay * 0.40);
                txtConv.Text=CA.ToString();
                MA = (int)(basicpay * 0.30);
                txtMed.Text = MA.ToString();
                HR = (int)(basicpay * 0.20);
                txtRent.Text = HR.ToString();
                grossPay = basicpay + CA + MA + HR;
                txtGpay.Text = grossPay.ToString();
                if(grossPay>=60000)
                {
                    IT = (int)(grossPay * 0.03);
                    txtItax.Text = IT.ToString();
                    netSalary = grossPay - IT;
                    txtNet.Text = netSalary.ToString();
                }
                else if (grossPay >= 50000)
                {
                    IT = (int)(grossPay * 0.02);
                    txtItax.Text = IT.ToString();
                    netSalary = grossPay - IT;
                    txtNet.Text = netSalary.ToString();
                }
            }
            else if (basicpay >= 30000)
            {
                CA = (int)(basicpay * 0.35);
                txtConv.Text = CA.ToString();
                MA = (int)(basicpay * 0.25);
                txtMed.Text = MA.ToString();
                HR = (int)(basicpay * 0.15);
                txtRent.Text = HR.ToString();
                grossPay = basicpay + CA + MA + HR;
                txtGpay.Text = grossPay.ToString();
                if (grossPay >= 60000)
                {
                    IT = (int)(grossPay * 0.03);
                    txtItax.Text = IT.ToString();
                    netSalary = grossPay - IT;
                    txtNet.Text = netSalary.ToString();
                }
                else if (grossPay >= 50000)
                {
                    IT = (int)(grossPay * 0.02);
                    txtItax.Text = IT.ToString();
                    netSalary = grossPay - IT;
                    txtNet.Text = netSalary.ToString();
                }
            }
            else
            {
                
                    CA = 3000;
                    txtConv.Text = CA.ToString();
                    MA =2000;
                    txtMed.Text = MA.ToString();
                    HR = 1000;
                    txtRent.Text = HR.ToString();
                    grossPay = basicpay + CA + MA + HR;
                    txtGpay.Text = grossPay.ToString();


                    txtItax.Text = "No Tax Applied";
                    netSalary = grossPay ;
                    txtNet.Text = netSalary.ToString();
                    
                }
            }

        private void button1_Click(object sender, EventArgs e)
        {
            txtId.Clear();
            txtName.Clear();
            txtDesgn.Clear();
            txtBpay.Clear();
            txtConv.Clear();
            txtMed.Clear();
            txtRent.Clear();
            txtItax.Clear();
            txtNet.Clear();

        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
         

            string query = @"INSERT INTO EmployeePayroll
        (EmpId, EmpName, Designation, BasicPay, Conveyance, Medical, HouseRent, GrossPay, IncomeTax, NetSalary)
        VALUES
        (@EmpId, @EmpName, @Designation, @BasicPay, @Conv, @Med, @Rent, @Gross, @ITax, @Net)";

            using (SqlConnection con = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@EmpId", Convert.ToInt32(txtId.Text));
                cmd.Parameters.AddWithValue("@EmpName", txtName.Text);
                cmd.Parameters.AddWithValue("@Designation", txtDesgn.Text);
                cmd.Parameters.AddWithValue("@BasicPay", Convert.ToInt32(txtBpay.Text));
                cmd.Parameters.AddWithValue("@Conv", Convert.ToInt32(txtConv.Text));
                cmd.Parameters.AddWithValue("@Med", Convert.ToInt32(txtMed.Text));
                cmd.Parameters.AddWithValue("@Rent", Convert.ToInt32(txtRent.Text));
                cmd.Parameters.AddWithValue("@Gross", Convert.ToInt32(txtGpay.Text));
                cmd.Parameters.AddWithValue("@ITax", txtItax.Text);
                cmd.Parameters.AddWithValue("@Net", Convert.ToInt32(txtNet.Text));

                con.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Employee record saved successfully");
            BindGridView();
            total_Employee();
            total_NetSalary();
        }
        void total_NetSalary()
        {
            SqlConnection con = new SqlConnection(cs);
            string query = "select sum(NetSalary) from EmployeePayroll";
            SqlCommand cmd = new SqlCommand(query, con);
            con.Open();

            int count = Convert.ToInt32(cmd.ExecuteScalar());
            textBox2.Text = count.ToString();
            con.Close();
        }
        void total_Employee()
        {
            SqlConnection con = new SqlConnection(cs);
            string query = "select count(EmpId) from EmployeePayroll";
            SqlCommand cmd = new SqlCommand(query, con);
            con.Open();

            int count = Convert.ToInt32(cmd.ExecuteScalar());
            textBox1.Text = count.ToString();
            con.Close();
        }
        void BindGridView()
        {
            SqlConnection con = new SqlConnection(cs);
            string query = "select * from EmployeePayroll";
            SqlDataAdapter sda = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            dataGridView1.DataSource = dt;
           
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.RowTemplate.Height = 50;


        }

    }
}
    
    
    

