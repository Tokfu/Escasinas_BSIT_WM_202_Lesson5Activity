using System;
using System.Windows.Forms;

namespace Escasinas_BSIT_WM_202_Lesson5Activity
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnGrossIncome_Click(object sender, EventArgs e)
        {
            try
            {
                double basicRate = double.Parse(txtBasicRate.Text);
                double basicHours = double.Parse(txtBasicHours.Text);
                double basicIncome = basicRate * basicHours;
                txtBasicIncome.Text = basicIncome.ToString("F2");

                double honorRate = double.Parse(txtHonorRate.Text);
                double honorHours = double.Parse(txtHonorHours.Text);
                double honorIncome = honorRate * honorHours;
                txtHonorIncome.Text = honorIncome.ToString("F2");

                double otherRate = double.Parse(txtOtherRate.Text);
                double otherHours = double.Parse(txtOtherHours.Text);
                double otherIncome = otherRate * otherHours;
                txtOtherIncome.Text = otherIncome.ToString("F2");

                double grossIncome = basicIncome + honorIncome + otherIncome;
                txtGrossIncome.Text = grossIncome.ToString("F2");

                double sss = ComputeSSS(grossIncome);
                double philhealth = ComputePhilHealth(grossIncome);
                double pagibig = 200.00;
                double incomeTax = ComputeIncomeTax(grossIncome);

                txtSSS.Text = sss.ToString("F2");
                txtPhilHealth.Text = philhealth.ToString("F2");
                txtPagibig.Text = pagibig.ToString("F2");
                txtIncomeTax.Text = incomeTax.ToString("F2");
            }
            catch
            {
                MessageBox.Show("Please enter valid numeric values in all income fields.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnNetIncome_Click(object sender, EventArgs e)
        {
            try
            {
                double grossIncome = double.Parse(txtGrossIncome.Text);

                double sss = double.Parse(txtSSS.Text);
                double philhealth = double.Parse(txtPhilHealth.Text);
                double pagibig = double.Parse(txtPagibig.Text);
                double incomeTax = double.Parse(txtIncomeTax.Text);

                double sssLoan = string.IsNullOrWhiteSpace(txtSSSLoan.Text) ? 0 : double.Parse(txtSSSLoan.Text);
                double pagibigLoan = string.IsNullOrWhiteSpace(txtPagibigLoan.Text) ? 0 : double.Parse(txtPagibigLoan.Text);
                double facDeposit = string.IsNullOrWhiteSpace(txtFacultyDeposit.Text) ? 0 : double.Parse(txtFacultyDeposit.Text);
                double facLoan = string.IsNullOrWhiteSpace(txtFacultyLoan.Text) ? 0 : double.Parse(txtFacultyLoan.Text);
                double salaryLoan = string.IsNullOrWhiteSpace(txtSalaryLoan.Text) ? 0 : double.Parse(txtSalaryLoan.Text);
                double otherLoans = string.IsNullOrWhiteSpace(txtOtherLoans.Text) ? 0 : double.Parse(txtOtherLoans.Text);

                double totalDeductions = sss + philhealth + pagibig + incomeTax
                                       + sssLoan + pagibigLoan + facDeposit
                                       + facLoan + salaryLoan + otherLoans;

                txtTotalDeductions.Text = totalDeductions.ToString("F2");

                double netIncome = grossIncome - totalDeductions;
                txtNetIncome.Text = netIncome.ToString("F2");
            }
            catch
            {
                MessageBox.Show("Please compute Gross Income first and enter valid deduction values.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            txtFirstName.Clear(); txtMiddleName.Clear(); txtSurname.Clear();
            txtCivilStatus.Clear(); txtDependents.Clear(); txtPaydate.Clear();
            txtEmpStatus.Clear(); txtDesignation.Clear();
            txtEmpNumber.Clear(); txtDepartment.Clear();

            txtBasicRate.Clear(); txtBasicHours.Clear(); txtBasicIncome.Clear();
            txtHonorRate.Clear(); txtHonorHours.Clear(); txtHonorIncome.Clear();
            txtOtherRate.Clear(); txtOtherHours.Clear(); txtOtherIncome.Clear();

            txtGrossIncome.Clear(); txtNetIncome.Clear();

            txtSSS.Clear(); txtPhilHealth.Clear();
            txtPagibig.Clear(); txtIncomeTax.Clear();

            txtSSSLoan.Clear(); txtPagibigLoan.Clear();
            txtFacultyDeposit.Clear(); txtFacultyLoan.Clear();
            txtSalaryLoan.Clear(); txtOtherLoans.Clear();
            txtTotalDeductions.Clear();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtGrossIncome.Text) || string.IsNullOrWhiteSpace(txtNetIncome.Text))
            {
                MessageBox.Show("Please compute Gross Income and Net Income before saving.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            PayslipForm payslip = new PayslipForm();

            payslip.lblCompany.Text = "Lyceum of the Philippines University Cavite";
            payslip.lblEmpCode.Text = txtEmpNumber.Text;
            payslip.lblEmpName.Text = txtFirstName.Text + " " + txtMiddleName.Text + " " + txtSurname.Text;
            payslip.lblDepartment.Text = txtDepartment.Text;
            payslip.lblCutOff.Text = txtPaydate.Text;
            payslip.lblPayPeriod.Text = txtPaydate.Text;

            payslip.lblBasicPay.Text = txtBasicIncome.Text;
            payslip.lblOvertime.Text = txtOtherIncome.Text;
            payslip.lblHonorarium.Text = txtHonorIncome.Text;
            payslip.lblHonorariumAdj.Text = "0.00";
            payslip.lblSubstitution.Text = "0.00";
            payslip.lblTardy.Text = "0.00";
            payslip.lblTotalEarnings.Text = txtGrossIncome.Text;

            payslip.lblWithholdingTax.Text = txtIncomeTax.Text;
            payslip.lblSSS.Text = txtSSS.Text;
            payslip.lblHDMF.Text = txtPagibig.Text;
            payslip.lblPhilHealth.Text = txtPhilHealth.Text;
            payslip.lblSSSWISP.Text = "750.00";
            payslip.lblTotalDeductions.Text = txtTotalDeductions.Text;

            payslip.lblGrossEarnings.Text = txtGrossIncome.Text;
            payslip.lblDeductions.Text = txtTotalDeductions.Text;
            payslip.lblNetPay.Text = txtNetIncome.Text;

            payslip.ShowDialog();
        }

        private double ComputeSSS(double grossIncome)
        {
            if (grossIncome <= 3250) return 135.00;
            else if (grossIncome <= 3750) return 157.50;
            else if (grossIncome <= 4250) return 180.00;
            else if (grossIncome <= 4750) return 202.50;
            else if (grossIncome <= 5250) return 225.00;
            else if (grossIncome <= 5750) return 247.50;
            else if (grossIncome <= 6250) return 270.00;
            else if (grossIncome <= 6750) return 292.50;
            else if (grossIncome <= 7250) return 315.00;
            else if (grossIncome <= 7750) return 337.50;
            else if (grossIncome <= 8250) return 360.00;
            else if (grossIncome <= 8750) return 382.50;
            else if (grossIncome <= 9250) return 405.00;
            else if (grossIncome <= 9750) return 427.50;
            else if (grossIncome <= 10250) return 450.00;
            else if (grossIncome <= 10750) return 472.50;
            else if (grossIncome <= 11250) return 495.00;
            else if (grossIncome <= 11750) return 517.50;
            else if (grossIncome <= 12250) return 540.00;
            else if (grossIncome <= 12750) return 562.50;
            else if (grossIncome <= 13250) return 585.00;
            else if (grossIncome <= 13750) return 607.50;
            else if (grossIncome <= 14250) return 630.00;
            else if (grossIncome <= 14750) return 652.50;
            else if (grossIncome <= 15250) return 675.00;
            else if (grossIncome <= 15750) return 697.50;
            else if (grossIncome <= 16250) return 720.00;
            else if (grossIncome <= 16750) return 742.50;
            else if (grossIncome <= 17250) return 765.00;
            else if (grossIncome <= 17750) return 787.50;
            else if (grossIncome <= 18250) return 810.00;
            else if (grossIncome <= 18750) return 832.50;
            else if (grossIncome <= 19250) return 855.00;
            else if (grossIncome <= 19750) return 877.50;
            else return 900.00;
        }

        private double ComputePhilHealth(double grossIncome)
        {
            double contribution = grossIncome * 0.025 / 2;
            if (contribution < 312.50) return 312.50;
            if (contribution > 3750) return 3750;
            return Math.Round(contribution, 2);
        }

        private double ComputeIncomeTax(double grossIncome)
        {
            if (grossIncome <= 10417) return 0;
            else if (grossIncome <= 16667) return (grossIncome - 10417) * 0.20;
            else if (grossIncome <= 33333) return 1250 + (grossIncome - 16667) * 0.25;
            else if (grossIncome <= 83333) return 5417 + (grossIncome - 33333) * 0.30;
            else if (grossIncome <= 333333) return 20417 + (grossIncome - 83333) * 0.32;
            else return 100417 + (grossIncome - 333333) * 0.35;
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void lblEmpInfo_Click(object sender, EventArgs e)
        {

        }
    }
}
