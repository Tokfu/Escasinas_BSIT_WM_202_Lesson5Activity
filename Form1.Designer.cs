namespace Escasinas_BSIT_WM_202_Lesson5Activity
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            lblTitle = new System.Windows.Forms.Label();
            lblEmpNumber = new System.Windows.Forms.Label();
            txtEmpNumber = new System.Windows.Forms.TextBox();
            lblDepartment = new System.Windows.Forms.Label();
            txtDepartment = new System.Windows.Forms.TextBox();
            lblFirstName = new System.Windows.Forms.Label();
            txtFirstName = new System.Windows.Forms.TextBox();
            lblMiddleName = new System.Windows.Forms.Label();
            txtMiddleName = new System.Windows.Forms.TextBox();
            lblSurname = new System.Windows.Forms.Label();
            txtSurname = new System.Windows.Forms.TextBox();
            lblCivilStatus = new System.Windows.Forms.Label();
            txtCivilStatus = new System.Windows.Forms.TextBox();
            lblDependents = new System.Windows.Forms.Label();
            txtDependents = new System.Windows.Forms.TextBox();
            lblPaydate = new System.Windows.Forms.Label();
            txtPaydate = new System.Windows.Forms.TextBox();
            lblEmpStatus = new System.Windows.Forms.Label();
            txtEmpStatus = new System.Windows.Forms.TextBox();
            lblDesignation = new System.Windows.Forms.Label();
            txtDesignation = new System.Windows.Forms.TextBox();
            lblBasicIncome = new System.Windows.Forms.Label();
            lblBasicRate = new System.Windows.Forms.Label();
            txtBasicRate = new System.Windows.Forms.TextBox();
            lblBasicHours = new System.Windows.Forms.Label();
            txtBasicHours = new System.Windows.Forms.TextBox();
            lblBasicIncomeCO = new System.Windows.Forms.Label();
            txtBasicIncome = new System.Windows.Forms.TextBox();
            lblHonorIncome = new System.Windows.Forms.Label();
            lblHonorRate = new System.Windows.Forms.Label();
            txtHonorRate = new System.Windows.Forms.TextBox();
            lblHonorHours = new System.Windows.Forms.Label();
            txtHonorHours = new System.Windows.Forms.TextBox();
            lblHonorIncomeCO = new System.Windows.Forms.Label();
            txtHonorIncome = new System.Windows.Forms.TextBox();
            lblOtherIncome = new System.Windows.Forms.Label();
            lblOtherRate = new System.Windows.Forms.Label();
            txtOtherRate = new System.Windows.Forms.TextBox();
            lblOtherHours = new System.Windows.Forms.Label();
            txtOtherHours = new System.Windows.Forms.TextBox();
            lblOtherIncomeCO = new System.Windows.Forms.Label();
            txtOtherIncome = new System.Windows.Forms.TextBox();
            lblSummaryIncome = new System.Windows.Forms.Label();
            lblGrossIncome = new System.Windows.Forms.Label();
            txtGrossIncome = new System.Windows.Forms.TextBox();
            lblNetIncome = new System.Windows.Forms.Label();
            txtNetIncome = new System.Windows.Forms.TextBox();
            lblRegDeductions = new System.Windows.Forms.Label();
            lblSSS = new System.Windows.Forms.Label();
            txtSSS = new System.Windows.Forms.TextBox();
            lblPhilHealth = new System.Windows.Forms.Label();
            txtPhilHealth = new System.Windows.Forms.TextBox();
            lblPagibig = new System.Windows.Forms.Label();
            txtPagibig = new System.Windows.Forms.TextBox();
            lblIncomeTax = new System.Windows.Forms.Label();
            txtIncomeTax = new System.Windows.Forms.TextBox();
            lblOtherDeductions = new System.Windows.Forms.Label();
            lblSSSLoan = new System.Windows.Forms.Label();
            txtSSSLoan = new System.Windows.Forms.TextBox();
            lblPagibigLoan = new System.Windows.Forms.Label();
            txtPagibigLoan = new System.Windows.Forms.TextBox();
            lblFacultyDeposit = new System.Windows.Forms.Label();
            txtFacultyDeposit = new System.Windows.Forms.TextBox();
            lblFacultyLoan = new System.Windows.Forms.Label();
            txtFacultyLoan = new System.Windows.Forms.TextBox();
            lblSalaryLoan = new System.Windows.Forms.Label();
            txtSalaryLoan = new System.Windows.Forms.TextBox();
            lblOtherLoans = new System.Windows.Forms.Label();
            txtOtherLoans = new System.Windows.Forms.TextBox();
            lblDeductionSummary = new System.Windows.Forms.Label();
            lblTotalDeductions = new System.Windows.Forms.Label();
            txtTotalDeductions = new System.Windows.Forms.TextBox();
            btnGrossIncome = new System.Windows.Forms.Button();
            btnNetIncome = new System.Windows.Forms.Button();
            btnSave = new System.Windows.Forms.Button();
            btnNew = new System.Windows.Forms.Button();
            lblEmpInfo = new System.Windows.Forms.Label();
            pictureBox1 = new System.Windows.Forms.PictureBox();
            save = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Font = new System.Drawing.Font("Arial", 16F, System.Drawing.FontStyle.Bold);
            lblTitle.Location = new System.Drawing.Point(285, 19);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(231, 35);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Escasinas's Payroll";
            lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            lblTitle.Click += lblTitle_Click;
            // 
            // lblEmpNumber
            // 
            lblEmpNumber.AutoSize = true;
            lblEmpNumber.Location = new System.Drawing.Point(52, 242);
            lblEmpNumber.Name = "lblEmpNumber";
            lblEmpNumber.Size = new System.Drawing.Size(177, 23);
            lblEmpNumber.TabIndex = 2;
            lblEmpNumber.Text = "Employee Number:";
            // 
            // txtEmpNumber
            // 
            txtEmpNumber.Location = new System.Drawing.Point(195, 239);
            txtEmpNumber.Name = "txtEmpNumber";
            txtEmpNumber.Size = new System.Drawing.Size(150, 30);
            txtEmpNumber.TabIndex = 3;
            // 
            // lblDepartment
            // 
            lblDepartment.AutoSize = true;
            lblDepartment.Location = new System.Drawing.Point(52, 270);
            lblDepartment.Name = "lblDepartment";
            lblDepartment.Size = new System.Drawing.Size(119, 23);
            lblDepartment.TabIndex = 4;
            lblDepartment.Text = "Department:";
            // 
            // txtDepartment
            // 
            txtDepartment.Location = new System.Drawing.Point(195, 267);
            txtDepartment.Name = "txtDepartment";
            txtDepartment.Size = new System.Drawing.Size(150, 30);
            txtDepartment.TabIndex = 5;
            // 
            // lblFirstName
            // 
            lblFirstName.AutoSize = true;
            lblFirstName.Location = new System.Drawing.Point(455, 86);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new System.Drawing.Size(103, 23);
            lblFirstName.TabIndex = 6;
            lblFirstName.Text = "Firstname:";
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new System.Drawing.Point(625, 83);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new System.Drawing.Size(150, 30);
            txtFirstName.TabIndex = 7;
            // 
            // lblMiddleName
            // 
            lblMiddleName.AutoSize = true;
            lblMiddleName.Location = new System.Drawing.Point(455, 114);
            lblMiddleName.Name = "lblMiddleName";
            lblMiddleName.Size = new System.Drawing.Size(131, 23);
            lblMiddleName.TabIndex = 8;
            lblMiddleName.Text = "Middle Name:";
            // 
            // txtMiddleName
            // 
            txtMiddleName.Location = new System.Drawing.Point(625, 111);
            txtMiddleName.Name = "txtMiddleName";
            txtMiddleName.Size = new System.Drawing.Size(150, 30);
            txtMiddleName.TabIndex = 9;
            // 
            // lblSurname
            // 
            lblSurname.AutoSize = true;
            lblSurname.Location = new System.Drawing.Point(455, 142);
            lblSurname.Name = "lblSurname";
            lblSurname.Size = new System.Drawing.Size(94, 23);
            lblSurname.TabIndex = 10;
            lblSurname.Text = "Surname:";
            // 
            // txtSurname
            // 
            txtSurname.Location = new System.Drawing.Point(625, 139);
            txtSurname.Name = "txtSurname";
            txtSurname.Size = new System.Drawing.Size(150, 30);
            txtSurname.TabIndex = 11;
            // 
            // lblCivilStatus
            // 
            lblCivilStatus.AutoSize = true;
            lblCivilStatus.Location = new System.Drawing.Point(455, 170);
            lblCivilStatus.Name = "lblCivilStatus";
            lblCivilStatus.Size = new System.Drawing.Size(113, 23);
            lblCivilStatus.TabIndex = 12;
            lblCivilStatus.Text = "Civil Status:";
            // 
            // txtCivilStatus
            // 
            txtCivilStatus.Location = new System.Drawing.Point(625, 167);
            txtCivilStatus.Name = "txtCivilStatus";
            txtCivilStatus.Size = new System.Drawing.Size(150, 30);
            txtCivilStatus.TabIndex = 13;
            // 
            // lblDependents
            // 
            lblDependents.AutoSize = true;
            lblDependents.Location = new System.Drawing.Point(455, 198);
            lblDependents.Name = "lblDependents";
            lblDependents.Size = new System.Drawing.Size(266, 23);
            lblDependents.TabIndex = 14;
            lblDependents.Text = "Qualified Dependents Status:";
            // 
            // txtDependents
            // 
            txtDependents.Location = new System.Drawing.Point(625, 195);
            txtDependents.Name = "txtDependents";
            txtDependents.Size = new System.Drawing.Size(150, 30);
            txtDependents.TabIndex = 15;
            // 
            // lblPaydate
            // 
            lblPaydate.AutoSize = true;
            lblPaydate.Location = new System.Drawing.Point(455, 226);
            lblPaydate.Name = "lblPaydate";
            lblPaydate.Size = new System.Drawing.Size(89, 23);
            lblPaydate.TabIndex = 16;
            lblPaydate.Text = "Paydate:";
            // 
            // txtPaydate
            // 
            txtPaydate.Location = new System.Drawing.Point(625, 223);
            txtPaydate.Name = "txtPaydate";
            txtPaydate.Size = new System.Drawing.Size(150, 30);
            txtPaydate.TabIndex = 17;
            // 
            // lblEmpStatus
            // 
            lblEmpStatus.AutoSize = true;
            lblEmpStatus.Location = new System.Drawing.Point(455, 254);
            lblEmpStatus.Name = "lblEmpStatus";
            lblEmpStatus.Size = new System.Drawing.Size(165, 23);
            lblEmpStatus.TabIndex = 18;
            lblEmpStatus.Text = "Employee Status:";
            // 
            // txtEmpStatus
            // 
            txtEmpStatus.Location = new System.Drawing.Point(625, 251);
            txtEmpStatus.Name = "txtEmpStatus";
            txtEmpStatus.Size = new System.Drawing.Size(150, 30);
            txtEmpStatus.TabIndex = 19;
            // 
            // lblDesignation
            // 
            lblDesignation.AutoSize = true;
            lblDesignation.Location = new System.Drawing.Point(455, 282);
            lblDesignation.Name = "lblDesignation";
            lblDesignation.Size = new System.Drawing.Size(118, 23);
            lblDesignation.TabIndex = 20;
            lblDesignation.Text = "Designation:";
            // 
            // txtDesignation
            // 
            txtDesignation.Location = new System.Drawing.Point(625, 279);
            txtDesignation.Name = "txtDesignation";
            txtDesignation.Size = new System.Drawing.Size(150, 30);
            txtDesignation.TabIndex = 21;
            // 
            // lblBasicIncome
            // 
            lblBasicIncome.AutoSize = true;
            lblBasicIncome.Font = new System.Drawing.Font("Arial", 8.5F, System.Drawing.FontStyle.Bold);
            lblBasicIncome.Location = new System.Drawing.Point(43, 309);
            lblBasicIncome.Name = "lblBasicIncome";
            lblBasicIncome.Size = new System.Drawing.Size(161, 24);
            lblBasicIncome.TabIndex = 22;
            lblBasicIncome.Text = "BASIC INCOME:";
            // 
            // lblBasicRate
            // 
            lblBasicRate.AutoSize = true;
            lblBasicRate.Location = new System.Drawing.Point(53, 332);
            lblBasicRate.Name = "lblBasicRate";
            lblBasicRate.Size = new System.Drawing.Size(117, 23);
            lblBasicRate.TabIndex = 23;
            lblBasicRate.Text = "Rate / Hour:";
            // 
            // txtBasicRate
            // 
            txtBasicRate.Location = new System.Drawing.Point(195, 329);
            txtBasicRate.Name = "txtBasicRate";
            txtBasicRate.Size = new System.Drawing.Size(150, 30);
            txtBasicRate.TabIndex = 24;
            // 
            // lblBasicHours
            // 
            lblBasicHours.AutoSize = true;
            lblBasicHours.Location = new System.Drawing.Point(53, 358);
            lblBasicHours.Name = "lblBasicHours";
            lblBasicHours.Size = new System.Drawing.Size(208, 23);
            lblBasicHours.TabIndex = 25;
            lblBasicHours.Text = "No. of Hours / Cut Off:";
            // 
            // txtBasicHours
            // 
            txtBasicHours.Location = new System.Drawing.Point(195, 355);
            txtBasicHours.Name = "txtBasicHours";
            txtBasicHours.Size = new System.Drawing.Size(150, 30);
            txtBasicHours.TabIndex = 26;
            // 
            // lblBasicIncomeCO
            // 
            lblBasicIncomeCO.AutoSize = true;
            lblBasicIncomeCO.Location = new System.Drawing.Point(53, 384);
            lblBasicIncomeCO.Name = "lblBasicIncomeCO";
            lblBasicIncomeCO.Size = new System.Drawing.Size(162, 23);
            lblBasicIncomeCO.TabIndex = 27;
            lblBasicIncomeCO.Text = "Income / Cut Off:";
            // 
            // txtBasicIncome
            // 
            txtBasicIncome.BackColor = System.Drawing.Color.LightYellow;
            txtBasicIncome.Location = new System.Drawing.Point(195, 381);
            txtBasicIncome.Name = "txtBasicIncome";
            txtBasicIncome.ReadOnly = true;
            txtBasicIncome.Size = new System.Drawing.Size(150, 30);
            txtBasicIncome.TabIndex = 28;
            // 
            // lblHonorIncome
            // 
            lblHonorIncome.AutoSize = true;
            lblHonorIncome.Font = new System.Drawing.Font("Arial", 8.5F, System.Drawing.FontStyle.Bold);
            lblHonorIncome.Location = new System.Drawing.Point(43, 415);
            lblHonorIncome.Name = "lblHonorIncome";
            lblHonorIncome.Size = new System.Drawing.Size(239, 24);
            lblHonorIncome.TabIndex = 29;
            lblHonorIncome.Text = "HONORARIUM INCOME:";
            // 
            // lblHonorRate
            // 
            lblHonorRate.AutoSize = true;
            lblHonorRate.Location = new System.Drawing.Point(53, 438);
            lblHonorRate.Name = "lblHonorRate";
            lblHonorRate.Size = new System.Drawing.Size(117, 23);
            lblHonorRate.TabIndex = 30;
            lblHonorRate.Text = "Rate / Hour:";
            // 
            // txtHonorRate
            // 
            txtHonorRate.Location = new System.Drawing.Point(195, 435);
            txtHonorRate.Name = "txtHonorRate";
            txtHonorRate.Size = new System.Drawing.Size(150, 30);
            txtHonorRate.TabIndex = 31;
            // 
            // lblHonorHours
            // 
            lblHonorHours.AutoSize = true;
            lblHonorHours.Location = new System.Drawing.Point(53, 464);
            lblHonorHours.Name = "lblHonorHours";
            lblHonorHours.Size = new System.Drawing.Size(208, 23);
            lblHonorHours.TabIndex = 32;
            lblHonorHours.Text = "No. of Hours / Cut Off:";
            // 
            // txtHonorHours
            // 
            txtHonorHours.Location = new System.Drawing.Point(195, 461);
            txtHonorHours.Name = "txtHonorHours";
            txtHonorHours.Size = new System.Drawing.Size(150, 30);
            txtHonorHours.TabIndex = 33;
            // 
            // lblHonorIncomeCO
            // 
            lblHonorIncomeCO.AutoSize = true;
            lblHonorIncomeCO.Location = new System.Drawing.Point(53, 490);
            lblHonorIncomeCO.Name = "lblHonorIncomeCO";
            lblHonorIncomeCO.Size = new System.Drawing.Size(162, 23);
            lblHonorIncomeCO.TabIndex = 34;
            lblHonorIncomeCO.Text = "Income / Cut Off:";
            // 
            // txtHonorIncome
            // 
            txtHonorIncome.BackColor = System.Drawing.Color.LightYellow;
            txtHonorIncome.Location = new System.Drawing.Point(195, 487);
            txtHonorIncome.Name = "txtHonorIncome";
            txtHonorIncome.ReadOnly = true;
            txtHonorIncome.Size = new System.Drawing.Size(150, 30);
            txtHonorIncome.TabIndex = 35;
            // 
            // lblOtherIncome
            // 
            lblOtherIncome.AutoSize = true;
            lblOtherIncome.Font = new System.Drawing.Font("Arial", 8.5F, System.Drawing.FontStyle.Bold);
            lblOtherIncome.Location = new System.Drawing.Point(43, 521);
            lblOtherIncome.Name = "lblOtherIncome";
            lblOtherIncome.Size = new System.Drawing.Size(172, 24);
            lblOtherIncome.TabIndex = 36;
            lblOtherIncome.Text = "OTHER INCOME:";
            // 
            // lblOtherRate
            // 
            lblOtherRate.AutoSize = true;
            lblOtherRate.Location = new System.Drawing.Point(53, 544);
            lblOtherRate.Name = "lblOtherRate";
            lblOtherRate.Size = new System.Drawing.Size(117, 23);
            lblOtherRate.TabIndex = 37;
            lblOtherRate.Text = "Rate / Hour:";
            // 
            // txtOtherRate
            // 
            txtOtherRate.Location = new System.Drawing.Point(195, 541);
            txtOtherRate.Name = "txtOtherRate";
            txtOtherRate.Size = new System.Drawing.Size(150, 30);
            txtOtherRate.TabIndex = 38;
            // 
            // lblOtherHours
            // 
            lblOtherHours.AutoSize = true;
            lblOtherHours.Location = new System.Drawing.Point(53, 570);
            lblOtherHours.Name = "lblOtherHours";
            lblOtherHours.Size = new System.Drawing.Size(208, 23);
            lblOtherHours.TabIndex = 39;
            lblOtherHours.Text = "No. of Hours / Cut Off:";
            // 
            // txtOtherHours
            // 
            txtOtherHours.Location = new System.Drawing.Point(195, 567);
            txtOtherHours.Name = "txtOtherHours";
            txtOtherHours.Size = new System.Drawing.Size(150, 30);
            txtOtherHours.TabIndex = 40;
            // 
            // lblOtherIncomeCO
            // 
            lblOtherIncomeCO.AutoSize = true;
            lblOtherIncomeCO.Location = new System.Drawing.Point(53, 596);
            lblOtherIncomeCO.Name = "lblOtherIncomeCO";
            lblOtherIncomeCO.Size = new System.Drawing.Size(162, 23);
            lblOtherIncomeCO.TabIndex = 41;
            lblOtherIncomeCO.Text = "Income / Cut Off:";
            // 
            // txtOtherIncome
            // 
            txtOtherIncome.BackColor = System.Drawing.Color.LightYellow;
            txtOtherIncome.Location = new System.Drawing.Point(195, 593);
            txtOtherIncome.Name = "txtOtherIncome";
            txtOtherIncome.ReadOnly = true;
            txtOtherIncome.Size = new System.Drawing.Size(150, 30);
            txtOtherIncome.TabIndex = 42;
            // 
            // lblSummaryIncome
            // 
            lblSummaryIncome.AutoSize = true;
            lblSummaryIncome.Font = new System.Drawing.Font("Arial", 8.5F, System.Drawing.FontStyle.Bold);
            lblSummaryIncome.Location = new System.Drawing.Point(43, 627);
            lblSummaryIncome.Name = "lblSummaryIncome";
            lblSummaryIncome.Size = new System.Drawing.Size(202, 24);
            lblSummaryIncome.TabIndex = 43;
            lblSummaryIncome.Text = "SUMMARY INCOME:";
            // 
            // lblGrossIncome
            // 
            lblGrossIncome.AutoSize = true;
            lblGrossIncome.Location = new System.Drawing.Point(53, 650);
            lblGrossIncome.Name = "lblGrossIncome";
            lblGrossIncome.Size = new System.Drawing.Size(173, 23);
            lblGrossIncome.TabIndex = 44;
            lblGrossIncome.Text = "GROSS INCOME:";
            // 
            // txtGrossIncome
            // 
            txtGrossIncome.BackColor = System.Drawing.Color.LightGreen;
            txtGrossIncome.Location = new System.Drawing.Point(195, 647);
            txtGrossIncome.Name = "txtGrossIncome";
            txtGrossIncome.ReadOnly = true;
            txtGrossIncome.Size = new System.Drawing.Size(150, 30);
            txtGrossIncome.TabIndex = 45;
            // 
            // lblNetIncome
            // 
            lblNetIncome.AutoSize = true;
            lblNetIncome.Location = new System.Drawing.Point(53, 676);
            lblNetIncome.Name = "lblNetIncome";
            lblNetIncome.Size = new System.Drawing.Size(139, 23);
            lblNetIncome.TabIndex = 46;
            lblNetIncome.Text = "NET INCOME:";
            // 
            // txtNetIncome
            // 
            txtNetIncome.BackColor = System.Drawing.Color.LightGreen;
            txtNetIncome.Location = new System.Drawing.Point(195, 673);
            txtNetIncome.Name = "txtNetIncome";
            txtNetIncome.ReadOnly = true;
            txtNetIncome.Size = new System.Drawing.Size(150, 30);
            txtNetIncome.TabIndex = 47;
            // 
            // lblRegDeductions
            // 
            lblRegDeductions.AutoSize = true;
            lblRegDeductions.Font = new System.Drawing.Font("Arial", 8.5F, System.Drawing.FontStyle.Bold);
            lblRegDeductions.Location = new System.Drawing.Point(445, 335);
            lblRegDeductions.Name = "lblRegDeductions";
            lblRegDeductions.Size = new System.Drawing.Size(249, 24);
            lblRegDeductions.TabIndex = 48;
            lblRegDeductions.Text = "REGULAR DEDUCTIONS:";
            // 
            // lblSSS
            // 
            lblSSS.AutoSize = true;
            lblSSS.Location = new System.Drawing.Point(455, 358);
            lblSSS.Name = "lblSSS";
            lblSSS.Size = new System.Drawing.Size(165, 23);
            lblSSS.TabIndex = 49;
            lblSSS.Text = "SSS Contribution:";
            // 
            // txtSSS
            // 
            txtSSS.BackColor = System.Drawing.Color.LightYellow;
            txtSSS.Location = new System.Drawing.Point(625, 355);
            txtSSS.Name = "txtSSS";
            txtSSS.ReadOnly = true;
            txtSSS.Size = new System.Drawing.Size(130, 30);
            txtSSS.TabIndex = 50;
            // 
            // lblPhilHealth
            // 
            lblPhilHealth.AutoSize = true;
            lblPhilHealth.Location = new System.Drawing.Point(455, 386);
            lblPhilHealth.Name = "lblPhilHealth";
            lblPhilHealth.Size = new System.Drawing.Size(212, 23);
            lblPhilHealth.TabIndex = 51;
            lblPhilHealth.Text = "PhilHealth Contribution:";
            // 
            // txtPhilHealth
            // 
            txtPhilHealth.BackColor = System.Drawing.Color.LightYellow;
            txtPhilHealth.Location = new System.Drawing.Point(625, 383);
            txtPhilHealth.Name = "txtPhilHealth";
            txtPhilHealth.ReadOnly = true;
            txtPhilHealth.Size = new System.Drawing.Size(130, 30);
            txtPhilHealth.TabIndex = 52;
            // 
            // lblPagibig
            // 
            lblPagibig.AutoSize = true;
            lblPagibig.Location = new System.Drawing.Point(455, 414);
            lblPagibig.Name = "lblPagibig";
            lblPagibig.Size = new System.Drawing.Size(191, 23);
            lblPagibig.TabIndex = 53;
            lblPagibig.Text = "Pagibig Contribution:";
            // 
            // txtPagibig
            // 
            txtPagibig.BackColor = System.Drawing.Color.LightYellow;
            txtPagibig.Location = new System.Drawing.Point(625, 411);
            txtPagibig.Name = "txtPagibig";
            txtPagibig.ReadOnly = true;
            txtPagibig.Size = new System.Drawing.Size(130, 30);
            txtPagibig.TabIndex = 54;
            // 
            // lblIncomeTax
            // 
            lblIncomeTax.AutoSize = true;
            lblIncomeTax.Location = new System.Drawing.Point(455, 442);
            lblIncomeTax.Name = "lblIncomeTax";
            lblIncomeTax.Size = new System.Drawing.Size(226, 23);
            lblIncomeTax.TabIndex = 55;
            lblIncomeTax.Text = "Income Tax Contribution:";
            // 
            // txtIncomeTax
            // 
            txtIncomeTax.BackColor = System.Drawing.Color.LightYellow;
            txtIncomeTax.Location = new System.Drawing.Point(625, 439);
            txtIncomeTax.Name = "txtIncomeTax";
            txtIncomeTax.ReadOnly = true;
            txtIncomeTax.Size = new System.Drawing.Size(130, 30);
            txtIncomeTax.TabIndex = 56;
            // 
            // lblOtherDeductions
            // 
            lblOtherDeductions.AutoSize = true;
            lblOtherDeductions.Font = new System.Drawing.Font("Arial", 8.5F, System.Drawing.FontStyle.Bold);
            lblOtherDeductions.Location = new System.Drawing.Point(445, 478);
            lblOtherDeductions.Name = "lblOtherDeductions";
            lblOtherDeductions.Size = new System.Drawing.Size(223, 24);
            lblOtherDeductions.TabIndex = 57;
            lblOtherDeductions.Text = "OTHER DEDUCTIONS:";
            // 
            // lblSSSLoan
            // 
            lblSSSLoan.AutoSize = true;
            lblSSSLoan.Location = new System.Drawing.Point(455, 501);
            lblSSSLoan.Name = "lblSSSLoan";
            lblSSSLoan.Size = new System.Drawing.Size(104, 23);
            lblSSSLoan.TabIndex = 58;
            lblSSSLoan.Text = "SSS Loan:";
            // 
            // txtSSSLoan
            // 
            txtSSSLoan.Location = new System.Drawing.Point(625, 498);
            txtSSSLoan.Name = "txtSSSLoan";
            txtSSSLoan.Size = new System.Drawing.Size(130, 30);
            txtSSSLoan.TabIndex = 59;
            // 
            // lblPagibigLoan
            // 
            lblPagibigLoan.AutoSize = true;
            lblPagibigLoan.Location = new System.Drawing.Point(455, 529);
            lblPagibigLoan.Name = "lblPagibigLoan";
            lblPagibigLoan.Size = new System.Drawing.Size(130, 23);
            lblPagibigLoan.TabIndex = 60;
            lblPagibigLoan.Text = "Pagibig Loan:";
            // 
            // txtPagibigLoan
            // 
            txtPagibigLoan.Location = new System.Drawing.Point(625, 526);
            txtPagibigLoan.Name = "txtPagibigLoan";
            txtPagibigLoan.Size = new System.Drawing.Size(130, 30);
            txtPagibigLoan.TabIndex = 61;
            // 
            // lblFacultyDeposit
            // 
            lblFacultyDeposit.AutoSize = true;
            lblFacultyDeposit.Location = new System.Drawing.Point(455, 557);
            lblFacultyDeposit.Name = "lblFacultyDeposit";
            lblFacultyDeposit.Size = new System.Drawing.Size(226, 23);
            lblFacultyDeposit.TabIndex = 62;
            lblFacultyDeposit.Text = "Faculty Savings Deposit:";
            // 
            // txtFacultyDeposit
            // 
            txtFacultyDeposit.Location = new System.Drawing.Point(625, 554);
            txtFacultyDeposit.Name = "txtFacultyDeposit";
            txtFacultyDeposit.Size = new System.Drawing.Size(130, 30);
            txtFacultyDeposit.TabIndex = 63;
            // 
            // lblFacultyLoan
            // 
            lblFacultyLoan.AutoSize = true;
            lblFacultyLoan.Location = new System.Drawing.Point(455, 585);
            lblFacultyLoan.Name = "lblFacultyLoan";
            lblFacultyLoan.Size = new System.Drawing.Size(202, 23);
            lblFacultyLoan.TabIndex = 64;
            lblFacultyLoan.Text = "Faculty Savings Loan:";
            // 
            // txtFacultyLoan
            // 
            txtFacultyLoan.Location = new System.Drawing.Point(625, 582);
            txtFacultyLoan.Name = "txtFacultyLoan";
            txtFacultyLoan.Size = new System.Drawing.Size(130, 30);
            txtFacultyLoan.TabIndex = 65;
            // 
            // lblSalaryLoan
            // 
            lblSalaryLoan.AutoSize = true;
            lblSalaryLoan.Location = new System.Drawing.Point(455, 613);
            lblSalaryLoan.Name = "lblSalaryLoan";
            lblSalaryLoan.Size = new System.Drawing.Size(121, 23);
            lblSalaryLoan.TabIndex = 66;
            lblSalaryLoan.Text = "Salary Loan:";
            // 
            // txtSalaryLoan
            // 
            txtSalaryLoan.Location = new System.Drawing.Point(625, 610);
            txtSalaryLoan.Name = "txtSalaryLoan";
            txtSalaryLoan.Size = new System.Drawing.Size(130, 30);
            txtSalaryLoan.TabIndex = 67;
            // 
            // lblOtherLoans
            // 
            lblOtherLoans.AutoSize = true;
            lblOtherLoans.Location = new System.Drawing.Point(455, 641);
            lblOtherLoans.Name = "lblOtherLoans";
            lblOtherLoans.Size = new System.Drawing.Size(125, 23);
            lblOtherLoans.TabIndex = 68;
            lblOtherLoans.Text = "Other Loans:";
            // 
            // txtOtherLoans
            // 
            txtOtherLoans.Location = new System.Drawing.Point(625, 638);
            txtOtherLoans.Name = "txtOtherLoans";
            txtOtherLoans.Size = new System.Drawing.Size(130, 30);
            txtOtherLoans.TabIndex = 69;
            // 
            // lblDeductionSummary
            // 
            lblDeductionSummary.AutoSize = true;
            lblDeductionSummary.Font = new System.Drawing.Font("Arial", 8.5F, System.Drawing.FontStyle.Bold);
            lblDeductionSummary.Location = new System.Drawing.Point(445, 675);
            lblDeductionSummary.Name = "lblDeductionSummary";
            lblDeductionSummary.Size = new System.Drawing.Size(239, 24);
            lblDeductionSummary.TabIndex = 70;
            lblDeductionSummary.Text = "DEDUCTION SUMMARY:";
            // 
            // lblTotalDeductions
            // 
            lblTotalDeductions.AutoSize = true;
            lblTotalDeductions.Location = new System.Drawing.Point(455, 698);
            lblTotalDeductions.Name = "lblTotalDeductions";
            lblTotalDeductions.Size = new System.Drawing.Size(161, 23);
            lblTotalDeductions.TabIndex = 71;
            lblTotalDeductions.Text = "Total Deductions:";
            // 
            // txtTotalDeductions
            // 
            txtTotalDeductions.BackColor = System.Drawing.Color.LightCoral;
            txtTotalDeductions.Location = new System.Drawing.Point(625, 695);
            txtTotalDeductions.Name = "txtTotalDeductions";
            txtTotalDeductions.ReadOnly = true;
            txtTotalDeductions.Size = new System.Drawing.Size(130, 30);
            txtTotalDeductions.TabIndex = 72;
            // 
            // btnGrossIncome
            // 
            btnGrossIncome.BackColor = System.Drawing.Color.SteelBlue;
            btnGrossIncome.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnGrossIncome.ForeColor = System.Drawing.Color.White;
            btnGrossIncome.Location = new System.Drawing.Point(416, 743);
            btnGrossIncome.Name = "btnGrossIncome";
            btnGrossIncome.Size = new System.Drawing.Size(105, 28);
            btnGrossIncome.TabIndex = 73;
            btnGrossIncome.Text = "GROSS INCOME";
            btnGrossIncome.UseVisualStyleBackColor = false;
            btnGrossIncome.Click += btnGrossIncome_Click;
            // 
            // btnNetIncome
            // 
            btnNetIncome.BackColor = System.Drawing.Color.ForestGreen;
            btnNetIncome.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnNetIncome.ForeColor = System.Drawing.Color.White;
            btnNetIncome.Location = new System.Drawing.Point(526, 743);
            btnNetIncome.Name = "btnNetIncome";
            btnNetIncome.Size = new System.Drawing.Size(90, 28);
            btnNetIncome.TabIndex = 74;
            btnNetIncome.Text = "NET INCOME";
            btnNetIncome.UseVisualStyleBackColor = false;
            btnNetIncome.Click += btnNetIncome_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = System.Drawing.Color.DarkOrange;
            btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSave.ForeColor = System.Drawing.Color.White;
            btnSave.Location = new System.Drawing.Point(621, 743);
            btnSave.Name = "btnSave";
            btnSave.Size = new System.Drawing.Size(50, 28);
            btnSave.TabIndex = 75;
            btnSave.Text = "SAVE";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnNew
            // 
            btnNew.BackColor = System.Drawing.Color.Gray;
            btnNew.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnNew.ForeColor = System.Drawing.Color.White;
            btnNew.Location = new System.Drawing.Point(752, 743);
            btnNew.Name = "btnNew";
            btnNew.Size = new System.Drawing.Size(50, 28);
            btnNew.TabIndex = 76;
            btnNew.Text = "NEW";
            btnNew.UseVisualStyleBackColor = false;
            btnNew.Click += btnNew_Click;
            // 
            // lblEmpInfo
            // 
            lblEmpInfo.AutoSize = true;
            lblEmpInfo.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            lblEmpInfo.Location = new System.Drawing.Point(52, 65);
            lblEmpInfo.Name = "lblEmpInfo";
            lblEmpInfo.Size = new System.Drawing.Size(282, 27);
            lblEmpInfo.TabIndex = 1;
            lblEmpInfo.Text = "EMPLOYEE BASIC INFO:";
            lblEmpInfo.Click += lblEmpInfo_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (System.Drawing.Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new System.Drawing.Point(52, 83);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new System.Drawing.Size(177, 147);
            pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 77;
            pictureBox1.TabStop = false;
            // 
            // save
            // 
            save.BackColor = System.Drawing.SystemColors.AppWorkspace;
            save.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            save.ForeColor = System.Drawing.Color.White;
            save.Location = new System.Drawing.Point(677, 743);
            save.Name = "save";
            save.Size = new System.Drawing.Size(67, 28);
            save.TabIndex = 78;
            save.Text = "UPDATE";
            save.UseVisualStyleBackColor = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(11F, 23F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            AutoScroll = true;
            ClientSize = new System.Drawing.Size(826, 796);
            Controls.Add(save);
            Controls.Add(pictureBox1);
            Controls.Add(lblTitle);
            Controls.Add(lblEmpInfo);
            Controls.Add(lblEmpNumber);
            Controls.Add(txtEmpNumber);
            Controls.Add(lblDepartment);
            Controls.Add(txtDepartment);
            Controls.Add(lblFirstName);
            Controls.Add(txtFirstName);
            Controls.Add(lblMiddleName);
            Controls.Add(txtMiddleName);
            Controls.Add(lblSurname);
            Controls.Add(txtSurname);
            Controls.Add(lblCivilStatus);
            Controls.Add(txtCivilStatus);
            Controls.Add(lblDependents);
            Controls.Add(txtDependents);
            Controls.Add(lblPaydate);
            Controls.Add(txtPaydate);
            Controls.Add(lblEmpStatus);
            Controls.Add(txtEmpStatus);
            Controls.Add(lblDesignation);
            Controls.Add(txtDesignation);
            Controls.Add(lblBasicIncome);
            Controls.Add(lblBasicRate);
            Controls.Add(txtBasicRate);
            Controls.Add(lblBasicHours);
            Controls.Add(txtBasicHours);
            Controls.Add(lblBasicIncomeCO);
            Controls.Add(txtBasicIncome);
            Controls.Add(lblHonorIncome);
            Controls.Add(lblHonorRate);
            Controls.Add(txtHonorRate);
            Controls.Add(lblHonorHours);
            Controls.Add(txtHonorHours);
            Controls.Add(lblHonorIncomeCO);
            Controls.Add(txtHonorIncome);
            Controls.Add(lblOtherIncome);
            Controls.Add(lblOtherRate);
            Controls.Add(txtOtherRate);
            Controls.Add(lblOtherHours);
            Controls.Add(txtOtherHours);
            Controls.Add(lblOtherIncomeCO);
            Controls.Add(txtOtherIncome);
            Controls.Add(lblSummaryIncome);
            Controls.Add(lblGrossIncome);
            Controls.Add(txtGrossIncome);
            Controls.Add(lblNetIncome);
            Controls.Add(txtNetIncome);
            Controls.Add(lblRegDeductions);
            Controls.Add(lblSSS);
            Controls.Add(txtSSS);
            Controls.Add(lblPhilHealth);
            Controls.Add(txtPhilHealth);
            Controls.Add(lblPagibig);
            Controls.Add(txtPagibig);
            Controls.Add(lblIncomeTax);
            Controls.Add(txtIncomeTax);
            Controls.Add(lblOtherDeductions);
            Controls.Add(lblSSSLoan);
            Controls.Add(txtSSSLoan);
            Controls.Add(lblPagibigLoan);
            Controls.Add(txtPagibigLoan);
            Controls.Add(lblFacultyDeposit);
            Controls.Add(txtFacultyDeposit);
            Controls.Add(lblFacultyLoan);
            Controls.Add(txtFacultyLoan);
            Controls.Add(lblSalaryLoan);
            Controls.Add(txtSalaryLoan);
            Controls.Add(lblOtherLoans);
            Controls.Add(txtOtherLoans);
            Controls.Add(lblDeductionSummary);
            Controls.Add(lblTotalDeductions);
            Controls.Add(txtTotalDeductions);
            Controls.Add(btnGrossIncome);
            Controls.Add(btnNetIncome);
            Controls.Add(btnSave);
            Controls.Add(btnNew);
            Font = new System.Drawing.Font("Arial", 8.5F);
            Name = "Form1";
            Text = "Escasinas's Payroll";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        // ===================== FIELD DECLARATIONS =====================
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblEmpNumber;
        private System.Windows.Forms.TextBox txtEmpNumber;
        private System.Windows.Forms.Label lblDepartment;
        private System.Windows.Forms.TextBox txtDepartment;
        private System.Windows.Forms.Label lblFirstName;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.Label lblMiddleName;
        private System.Windows.Forms.TextBox txtMiddleName;
        private System.Windows.Forms.Label lblSurname;
        private System.Windows.Forms.TextBox txtSurname;
        private System.Windows.Forms.Label lblCivilStatus;
        private System.Windows.Forms.TextBox txtCivilStatus;
        private System.Windows.Forms.Label lblDependents;
        private System.Windows.Forms.TextBox txtDependents;
        private System.Windows.Forms.Label lblPaydate;
        private System.Windows.Forms.TextBox txtPaydate;
        private System.Windows.Forms.Label lblEmpStatus;
        private System.Windows.Forms.TextBox txtEmpStatus;
        private System.Windows.Forms.Label lblDesignation;
        private System.Windows.Forms.TextBox txtDesignation;
        private System.Windows.Forms.Label lblBasicIncome;
        private System.Windows.Forms.Label lblBasicRate;
        private System.Windows.Forms.TextBox txtBasicRate;
        private System.Windows.Forms.Label lblBasicHours;
        private System.Windows.Forms.TextBox txtBasicHours;
        private System.Windows.Forms.Label lblBasicIncomeCO;
        private System.Windows.Forms.TextBox txtBasicIncome;
        private System.Windows.Forms.Label lblHonorIncome;
        private System.Windows.Forms.Label lblHonorRate;
        private System.Windows.Forms.TextBox txtHonorRate;
        private System.Windows.Forms.Label lblHonorHours;
        private System.Windows.Forms.TextBox txtHonorHours;
        private System.Windows.Forms.Label lblHonorIncomeCO;
        private System.Windows.Forms.TextBox txtHonorIncome;
        private System.Windows.Forms.Label lblOtherIncome;
        private System.Windows.Forms.Label lblOtherRate;
        private System.Windows.Forms.TextBox txtOtherRate;
        private System.Windows.Forms.Label lblOtherHours;
        private System.Windows.Forms.TextBox txtOtherHours;
        private System.Windows.Forms.Label lblOtherIncomeCO;
        private System.Windows.Forms.TextBox txtOtherIncome;
        private System.Windows.Forms.Label lblSummaryIncome;
        private System.Windows.Forms.Label lblGrossIncome;
        private System.Windows.Forms.TextBox txtGrossIncome;
        private System.Windows.Forms.Label lblNetIncome;
        private System.Windows.Forms.TextBox txtNetIncome;
        private System.Windows.Forms.Label lblRegDeductions;
        private System.Windows.Forms.Label lblSSS;
        private System.Windows.Forms.TextBox txtSSS;
        private System.Windows.Forms.Label lblPhilHealth;
        private System.Windows.Forms.TextBox txtPhilHealth;
        private System.Windows.Forms.Label lblPagibig;
        private System.Windows.Forms.TextBox txtPagibig;
        private System.Windows.Forms.Label lblIncomeTax;
        private System.Windows.Forms.TextBox txtIncomeTax;
        private System.Windows.Forms.Label lblOtherDeductions;
        private System.Windows.Forms.Label lblSSSLoan;
        private System.Windows.Forms.TextBox txtSSSLoan;
        private System.Windows.Forms.Label lblPagibigLoan;
        private System.Windows.Forms.TextBox txtPagibigLoan;
        private System.Windows.Forms.Label lblFacultyDeposit;
        private System.Windows.Forms.TextBox txtFacultyDeposit;
        private System.Windows.Forms.Label lblFacultyLoan;
        private System.Windows.Forms.TextBox txtFacultyLoan;
        private System.Windows.Forms.Label lblSalaryLoan;
        private System.Windows.Forms.TextBox txtSalaryLoan;
        private System.Windows.Forms.Label lblOtherLoans;
        private System.Windows.Forms.TextBox txtOtherLoans;
        private System.Windows.Forms.Label lblDeductionSummary;
        private System.Windows.Forms.Label lblTotalDeductions;
        private System.Windows.Forms.TextBox txtTotalDeductions;
        private System.Windows.Forms.Button btnGrossIncome;
        private System.Windows.Forms.Button btnNetIncome;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Label lblEmpInfo;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button save;
    }
}
