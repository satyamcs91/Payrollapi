
using SelectPdf;
using System.Data.SqlClient;
using System.Data;
using Payroll_Management_System.DBHelper;
using Payrollapi.Models;
using System.Text;

public interface IPdfService
{
    byte[] GeneratePdf(string empcode, int year, int month);
}

public class Pdf : IPdfService
{
    public byte[] GeneratePdf(string empcode,int year,int month)
    {
        helper _dbHelper = new helper();
        var Paramsempdetail = new List<SqlParameter>()
        {
          new SqlParameter("@empcode", SqlDbType.NVarChar, 255) { Value = empcode}                
        };
           DataTable dataTableemployee = _dbHelper.FetchData("GetEmployeeDetail", Paramsempdetail);
       
        List<EmployeeDetails> employees = new List<EmployeeDetails>();
        foreach (DataRow row in dataTableemployee.Rows)
        {
            EmployeeDetails employee = new EmployeeDetails
            {
                EmployeeCode = row["EmployeeCode"].ToString(),
                EmployeeName = row["EmployeeName"].ToString(),
                Company = row["Company"].ToString(),
                Department = row["Department"].ToString(),
                Designation = row["Designation"].ToString(),
                DateOfJoining = row["DateOfJoining"].ToString(),
                PANNo = row["PANNo"].ToString(),
                CurrentSalary = Convert.ToDecimal(row["CurrentSalary"].ToString()),
                BankName = row["BankName"].ToString(),
                BankAccount = row["BankAccount"].ToString(),
                BankIFSC = row["BankIFSC"].ToString(),
                MobileNo = row["MobileNo"].ToString(),
                PermanentAddress = row["PermanentAddress"].ToString(),
                EmailID = row["EmailID"].ToString(),


            };

            employees.Add(employee);
        }


        
        var Paramssalarydetai = new List<SqlParameter>()
        {
           new SqlParameter("@Year", SqlDbType.Int) { Value = year },
           new SqlParameter("@Month", SqlDbType.Int) { Value = month },
           new SqlParameter("@empcode", SqlDbType.VarChar,50) { Value = empcode },
        };
          
        DataTable dataTablesalaryslip = _dbHelper.FetchData("calculatesalaryslip", Paramssalarydetai);      
        List<SalaryDetails> salaries = new List<SalaryDetails>();
        foreach (DataRow row in dataTablesalaryslip.Rows)
        {
            SalaryDetails salary = new SalaryDetails
            {
                WorkingDays = Convert.ToInt32(row["WorkingDays"].ToString()),
                currentsalary = Convert.ToDecimal(row["MonthlySalary"].ToString()),
            };
            salaries.Add(salary);
        }


        var Paramsempallowances = new List<SqlParameter>()
        {
          new SqlParameter("@empcode", SqlDbType.NVarChar, 255) { Value = empcode}
        };
        DataTable dataTableallowances = _dbHelper.FetchData("GetAllowances", Paramsempallowances);
        List<AllowancesDetails> allowances = new List<AllowancesDetails>();
        foreach (DataRow row in dataTableallowances.Rows)
        {
            AllowancesDetails allowanc = new AllowancesDetails
            {
                Name = row["Name"].ToString(),
                Amount = Convert.ToDecimal(row["Amount"].ToString()),
            };
            allowances.Add(allowanc);
        }


        var Paramsdeductions = new List<SqlParameter>()
        {
          new SqlParameter("@empcode", SqlDbType.NVarChar, 255) { Value = empcode}
        };
        DataTable dataTabledeductions = _dbHelper.FetchData("GetDeductions", Paramsdeductions);
        List<DeductionDetails> deductions = new List<DeductionDetails>();
        foreach (DataRow row in dataTabledeductions.Rows)
        {
            DeductionDetails deduction = new DeductionDetails
            {
                Name = row["Name"].ToString(),
                Amount = Convert.ToDecimal(row["Amount"].ToString()),
            };
            deductions.Add(deduction);
        }

        string htmlString = $@"
<!DOCTYPE html>
<html lang=""en"">
<head>
<meta charset=""UTF-8"">
<meta http-equiv=""X-UA-Compatible"" content=""IE=edge"">
<meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
<title>Salary Slip</title>
<style>
body {{
    font-family: Arial, sans-serif;
    margin: 0;
    padding: 0;
}}
.container {{
    width: 80%;
    margin: 0 auto;
    padding: 20px;
    border: 1px solid #ccc;
}}
.header {{
    text-align: center;
    margin-bottom: 20px;
}}
table {{
    width: 100%;
    border-collapse: collapse;
    margin-bottom: 20px;
}}
th, td {{
    border: 1px solid #ccc;
    padding: 8px;
    text-align: left;
}}
th {{
    background-color: #f0f0f0;
}}
.total {{
    font-weight: bold;
}}
.footer {{
    font-style: italic;
    text-align: center;
}}
</style>
</head>
<body>
<div class=""container"">
    <div class=""header"">
        <h1>Baniya Ki Dukan Pvt. Ltd.</h1>
        <p>E-254-255, Main Kanjhawala Road, ,Krishan Vihar, budh Vihar,<br>
        New Delhi, Delhi 110086<br>
        New Delhi, New Delhi, India - 110086</p>
        <h2>Payslip for the month of {GetMonth(month)}, {year}</h2>
    </div>
    <table>
        <tr>
            <th>Name:</th>
            <td>{employees[0].EmployeeName}</td>
        </tr>
        <tr>
            <th>Designation:</th>
            <td>{employees[0].Designation}</td>
        </tr>
        <tr>
            <th>Department:</th>
            <td>{employees[0].Department}</td>
        </tr>
        <tr>
            <th>Location:</th>
            <td>{employees[0].PermanentAddress}</td>
        </tr>
        <tr>
            <th>LOP:</th>
            <td>{0}</td>
        </tr>
        <tr>
            <th>Employee ID:</th>
            <td>{employees[0].EmployeeCode}</td>
        </tr>
        <tr>
            <th>Bank Name:</th>
            <td>{employees[0].BankName}</td>
        </tr>
        <tr>
            <th>Bank Account Number:</th>
            <td>{employees[0].BankAccount}</td>
        </tr>
        <tr>
            <th>PAN:</th>
            <td>{employees[0].PANNo}</td>
        </tr>
    </table>
    <table>
        <tr>
            <th>Earnings</th>
            <th>Amount</th>
            <th>Deductions</th>
            <th>Amount</th>
        </tr>";
        var maxList = allowances.Count > deductions.Count ? allowances.Count : deductions.Count;
        if (maxList > 0)
        {
            for (int i = 0; i < maxList; i++)
            {
                htmlString += $@"<tr class=""total"">";
                htmlString += i < allowances.Count ? $@"<td>{allowances[i].Name}</td><td>{allowances[i].Amount}</td>" : $@"<td></td><td></td>";
                htmlString += i < deductions.Count ? $@"<td>{deductions[i].Name}</td><td>{deductions[i].Amount}</td>" : $@"<td></td><td></td>";
                htmlString += "</tr>";
            }
        }
        else
        {
            htmlString += $@"<tr class=""total"">";
            htmlString += $@"<td>NA</td><td>0</td>";
            htmlString += $@"<td>NA</td><td>0</td>";
            htmlString += "</tr>";
        }

        htmlString += $@"<tr>
                    <td></td>
                    <td><strong>NET PAY</strong></td>
                    <td></td>
                    <td>{salaries[0].currentsalary}</td>
                </tr>
            </table>
            <div class=""footer"">
                <p>This is a system-generated payslip and does not require a signature.</p>
            </div>
        </div>
        </body>
        </html>";

        Console.WriteLine(htmlString);


        HtmlToPdf converter = new HtmlToPdf();
        PdfDocument document = converter.ConvertHtmlString(htmlString);
        byte[] pdfBytes = document.Save();
        document.Close();
        return pdfBytes;
    }

    public  string GetMonth(int monthNumber)
    {
        string[] months = {
            "January", "February", "March", "April", "May", "June",
            "July", "August", "September", "October", "November", "December"
        };

        // Adjust monthNumber to be in the range of 1 to 12
        monthNumber = (monthNumber % 12 + 12) % 12;

        return months[monthNumber];
    }
}

