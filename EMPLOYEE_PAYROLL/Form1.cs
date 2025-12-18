using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EMPLOYEE_PAYROLL
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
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
    }
    }
    
    

