namespace Payrollapi.Models
{
    public class EmployeeDetails
    {
       
        public string? ThumbCode { get; set; }
        public string EmployeeCode { get; set; }
        public string DeviceCode { get; set; }
        public string EmployeeName { get; set; }
        public List<ComponentsrEG> Components { get; set; }
        public string PayBasis { get; set; }
        public string Company { get; set; }
        public string Department { get; set; }
        public string Designation { get; set; }
        public string Location { get; set; }
        public string Category { get; set; }
        public string Gender { get; set; }
        public string DateOfJoining { get; set; }
        public string DateOfConfirmation { get; set; }
        public string DateOfBirth { get; set; }
        public string RFCardNo { get; set; }
        public string UIDorAadharNo { get; set; }
        public string PANNo { get; set; }
        public string Status { get; set; }
        public string DateOfResignation { get; set; }
        public string ShiftTiming { get; set; }
        public decimal CurrentSalary { get; set; }
        public decimal LeavePay { get; set; }
        public string Rejoin1 { get; set; }
        public string Rejoin2 { get; set; }
        public string BankName { get; set; }
        public string BankAccount { get; set; }
        public string BankIFSC { get; set; }
        public string BankHolderName { get; set; }
        public string MobileNo { get; set; }
        public string FatherOrHusbandName { get; set; }
        public string MotherName { get; set; }
        public string SpouseName { get; set; }
        public string CurrentAddress { get; set; }
        public string PermanentAddress { get; set; }
        public string ModeOfPayment { get; set; }
        public string ESI_NO { get; set; }
        public string UANorPFNo { get; set; }
        public string EmailID { get; set; }
        public string Remark { get; set; }
        public string Photo { get; set; }
        public string SalaryStructure { get; set; }
    }

    public class SalaryDetails
    {
        public int WorkingDays { get; set; }
        public decimal currentsalary { get; set;}

    }


    public class Wages
    {
        public string Formulaname { get; set; }
        public int nonofdays { get; set; }
        public string Action { get; set; }

    }


    public class ComponentsrEG
    {
        public int ComponentId { get; set; }
        public int EmployeeId { get; set; }


    }
    public class Components
    {
        public int ComponentId { get; set; }
        public string ComponentName { get; set; }
        public string Formula { get; set; }
        public int ConditionId { get; set; }
        public string ConditionType { get; set; }
        public int ConditionValue { get; set; }
      
    }

    public class EmployeeSalaryDetails
    {
        public string EmployeeCode { get; set; }
        public string EmployeeName { get; set; }
        public int Workingsince { get; set; }
        public DateTime DateOfJoining { get; set; }
        public decimal CurrentSalary { get; set; }
        public decimal Onedaysalary { get; set; }
        public int TotalWorkingDays { get; set; }
        public List<EmployeeSalaryComponent> salaryComponents { get; set; }
    }

    public class EmployeeSalaryComponent
    {
        public int ComponentId { get; set; }
        public string ComponentName { get; set; }
        public string ConditionType { get; set; }
        public int ConditionValue { get; set; }
        public int AddedDays { get; set; }
    }



    public class AllowancesDetails
    {
        public string Name { get; set; }
        public decimal Amount { get; set; }

    }
    public class DeductionDetails
    {
        public string Name { get; set; }
        public decimal Amount { get; set; }

    }
}
