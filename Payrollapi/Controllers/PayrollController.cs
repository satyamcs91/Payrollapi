using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Payroll_Management_System.DBHelper;
using Payrollapi.Models;
using System.Data;
using System.Data.SqlClient;

namespace Payrollapi.Controllers
{
   
   
    [ApiController]
    public class PayrollController : ControllerBase
    {
        private readonly helper _dbHelper;

        public PayrollController(helper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        //[HttpGet]
        //[Route("get-salary")]
        //public IActionResult GetSalaryData(int year, int month)
        //{
        //    try
        //    {
        //        var Params = new List<SqlParameter>()
        //        {
        //            new SqlParameter("@Year", SqlDbType.Int) { Value = year },
        //            new SqlParameter("@Month", SqlDbType.Int) { Value = month },

        //        };
        //        DataTable dataTable = _dbHelper.FetchData("CalculateSalary", Params);
        //        var data = JsonConvert.SerializeObject(dataTable, Formatting.Indented);
        //        return Ok(data);
        //    }
        //    catch (Exception ex)
        //    {

        //        return StatusCode(500, ex.Message);
        //    }
        //}

        [HttpGet]
        [Route("get-deduction")]
        public IActionResult GetDeductions()
        {
            try
            {           
                DataTable dataTable = _dbHelper.FetchData("GetDeductionMaster", null);
                var data = JsonConvert.SerializeObject(dataTable, Formatting.Indented);
                return Ok(data);
            }
            catch (Exception ex)
            {

                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet]
        [Route("get-deductions")]
        public IActionResult GetDeductionss(string empcode)
        {
            try
            {
                var Params = new List<SqlParameter>()
                {
                    new SqlParameter("@empcode", SqlDbType.NVarChar, 255) { Value = empcode}
                   
                };
                DataTable dataTable = _dbHelper.FetchData("GetDeductions", Params);
                var data = JsonConvert.SerializeObject(dataTable, Formatting.Indented);
                return Ok(data);
            }
            catch (Exception ex)
            {

                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet]
        [Route("get-allowances")]
        public IActionResult GetAllowances(string empcode)
        {
            try
            {
                var Params = new List<SqlParameter>()
                {
                    new SqlParameter("@empcode", SqlDbType.NVarChar, 255) { Value = empcode}

                };
                DataTable dataTable = _dbHelper.FetchData("GetAllowances", Params);
                var data = JsonConvert.SerializeObject(dataTable, Formatting.Indented);
                return Ok(data);
            }
            catch (Exception ex)
            {

                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet]
        [Route("create-allowance")]
        public IActionResult CreateAllowances(string name)
        {
            try
            {
                var Params = new List<SqlParameter>()
                {
                    new SqlParameter("@name", SqlDbType.NVarChar, 255) { Value = name}

                };
                 _dbHelper.InsertRecord("createAllowances", Params);               
                return Ok("Created Succsesfully");
            }
            catch (Exception ex)
            {

                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet]
        [Route("create-deduction")]
        public IActionResult CreateDeduction(string name)
        {
            try
            {
                var Params = new List<SqlParameter>()
                {
                    new SqlParameter("@name", SqlDbType.NVarChar, 255) { Value = name}

                };
                _dbHelper.InsertRecord("createDeductions", Params);
                return Ok("Created Succsesfully");
            }
            catch (Exception ex)
            {

                return StatusCode(500, ex.Message);
            }
        }


        [HttpGet]
        [Route("get-allowance")]
        public IActionResult GetAllowances()
        {
            try
            {
                DataTable dataTable = _dbHelper.FetchData("GetAlowancesMaster", null);
                var data = JsonConvert.SerializeObject(dataTable, Formatting.Indented);
                return Ok(data);
            }
            catch (Exception ex)
            {

                return StatusCode(500, ex.Message);
            }
        }


       

        [HttpPost]
        [Route("create-employee")]
        public IActionResult CreateEmployee([FromBody] EmployeeDetails employeeDetails)
        {
            try
            {               
                var Params = new List<SqlParameter>()
                { 
                    new SqlParameter("@ThumbCode", SqlDbType.NVarChar, 255) { Value = employeeDetails.ThumbCode },
                    new SqlParameter("@EmployeeCode", SqlDbType.NVarChar, 255) { Value = employeeDetails.EmployeeCode },
                    new SqlParameter("@DeviceCode", SqlDbType.NVarChar, 255) { Value = employeeDetails.DeviceCode },
                    new SqlParameter("@EmployeeName", SqlDbType.NVarChar, 255) { Value = employeeDetails.EmployeeName },
                    new SqlParameter("@Company", SqlDbType.NVarChar, 255) { Value = employeeDetails.Company },
                    new SqlParameter("@Department", SqlDbType.NVarChar, 255) { Value = employeeDetails.Department },
                    new SqlParameter("@Designation", SqlDbType.NVarChar, 255) { Value = employeeDetails.Designation },
                    new SqlParameter("@Location", SqlDbType.NVarChar, 255) { Value = employeeDetails.Location },
                    new SqlParameter("@Category", SqlDbType.NVarChar, 255) { Value = employeeDetails.Category },
                    new SqlParameter("@Gender", SqlDbType.NVarChar, 255) { Value = employeeDetails.Gender },
                    new SqlParameter("@DateOfJoining", SqlDbType.NVarChar, 255) { Value = employeeDetails.DateOfJoining },
                    new SqlParameter("@DateOfConfirmation", SqlDbType.NVarChar, 255) { Value = employeeDetails.DateOfConfirmation },
                    new SqlParameter("@DateOfBirth", SqlDbType.NVarChar, 255) { Value = employeeDetails.DateOfBirth },
                    new SqlParameter("@RFCardNo", SqlDbType.NVarChar, 255) { Value = employeeDetails.RFCardNo },
                    new SqlParameter("@UIDorAadharNo", SqlDbType.NVarChar, 255) { Value = employeeDetails.UIDorAadharNo },
                    new SqlParameter("@PANNo", SqlDbType.NVarChar, 255) { Value = employeeDetails.PANNo },
                    new SqlParameter("@Status", SqlDbType.NVarChar, 255) { Value = employeeDetails.Status },
                    new SqlParameter("@DateOfResignation", SqlDbType.NVarChar, 255) { Value = employeeDetails.DateOfResignation },
                    new SqlParameter("@ShiftTiming", SqlDbType.NVarChar, 255) { Value = employeeDetails.ShiftTiming },
                    new SqlParameter("@CurrentSalary", SqlDbType.Decimal) { Value = employeeDetails.CurrentSalary },
                    new SqlParameter("@LeavePay", SqlDbType.Decimal) { Value = employeeDetails.LeavePay },
                    new SqlParameter("@Rejoin1", SqlDbType.NVarChar, 255) { Value = employeeDetails.Rejoin1 },
                    new SqlParameter("@Rejoin2", SqlDbType.NVarChar, 255) { Value = employeeDetails.Rejoin2 },
                    new SqlParameter("@BankName", SqlDbType.NVarChar, 255) { Value = employeeDetails.BankName },
                    new SqlParameter("@BankAccount", SqlDbType.NVarChar, 255) { Value = employeeDetails.BankAccount },
                    new SqlParameter("@BankIFSC", SqlDbType.NVarChar, 255) { Value = employeeDetails.BankIFSC },
                    new SqlParameter("@BankHolderName", SqlDbType.NVarChar, 255) { Value = employeeDetails.BankHolderName },
                    new SqlParameter("@MobileNo", SqlDbType.NVarChar, 255) { Value = employeeDetails.MobileNo },
                    new SqlParameter("@FatherOrHusbandName", SqlDbType.NVarChar, 255) { Value = employeeDetails.FatherOrHusbandName }, 
                    new SqlParameter("@MotherName", SqlDbType.NVarChar, 255) { Value = employeeDetails.MotherName },   
                    new SqlParameter("@SpouseName", SqlDbType.NVarChar, 255) { Value = employeeDetails.SpouseName },
                    new SqlParameter("@CurrentAddress", SqlDbType.NVarChar, 255) { Value = employeeDetails.CurrentAddress },   
                    new SqlParameter("@PermanentAddress", SqlDbType.NVarChar, 255) { Value = employeeDetails.PermanentAddress },   
                    new SqlParameter("@ModeOfPayment", SqlDbType.NVarChar, 255) { Value = employeeDetails.ModeOfPayment },   
                    new SqlParameter("@ESI_NO", SqlDbType.NVarChar, 255) { Value = employeeDetails.ESI_NO },   
                    new SqlParameter("@UANorPFNo", SqlDbType.NVarChar, 255) { Value = employeeDetails.UANorPFNo },
                    new SqlParameter("@EmailID", SqlDbType.NVarChar, 255) { Value = employeeDetails.EmailID },
                    new SqlParameter("@Remark", SqlDbType.NVarChar, 255) { Value = employeeDetails.Remark },    
                    new SqlParameter("@Photo", SqlDbType.NVarChar, -1) { Value = employeeDetails.Photo },    
                    new SqlParameter("@SalaryStructure", SqlDbType.NVarChar, 255) { Value = employeeDetails.SalaryStructure },
                    new SqlParameter("@PayBasis", SqlDbType.NVarChar, 10) { Value = employeeDetails.PayBasis }

                };
               string message = _dbHelper.InsertRecordWithMessage("InsertEmployeeDetails", Params);
                if (message != "")
                {
                    foreach (var item in employeeDetails.Components)
                    {
                        var Params2 = new List<SqlParameter>()                 
                        {                       
                            new SqlParameter("@empid", SqlDbType.Int) { Value = item.EmployeeId },                      
                            new SqlParameter("@componentid", SqlDbType.Int) { Value = item.ComponentId},                 
                        };
                        _dbHelper.InsertRecordWithMessage("CreateEmpSalaryComponent", Params2);
                    }
                    return Ok("Employee Created Succsefully");
                }
                return Ok("Employee Created Succsefully");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost]
        [Route("create-wage")]
        public IActionResult CreateWage([FromBody] Wages employeeDetails)
        {
            try
            {
                var Params = new List<SqlParameter>()
                {
                    new SqlParameter("@formulaname", SqlDbType.NVarChar, 255) { Value = employeeDetails.Formulaname },
                    new SqlParameter("@noofdays", SqlDbType.NVarChar, 255) { Value = employeeDetails.nonofdays },
                    new SqlParameter("@action", SqlDbType.NVarChar, 255) { Value = employeeDetails.Action },
                   
                };
                return Ok(_dbHelper.InsertRecordWithMessage("CreateWageMaster", Params));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }


        [HttpGet]
        [Route("get-employee")]
        public IActionResult GetEmployee()
        {
            try
            {
                DataTable dataTable = _dbHelper.FetchData("GetEmployeeData", null);
                var data = JsonConvert.SerializeObject(dataTable, Formatting.Indented);
                return Ok(data);
            }
            catch (Exception ex)
            {

                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet]
        [Route("get-wage")]
        public IActionResult GetWagee()
        {
            try
            {
                DataTable dataTable = _dbHelper.FetchData("Getwages", null);
                var data = JsonConvert.SerializeObject(dataTable, Formatting.Indented);
                return Ok(data);
            }
            catch (Exception ex)
            {

                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet]
        [Route("get-employee-detail")]
        public IActionResult GetEmployeeDetail(string empcode)
        {
            try
            {
                var Params = new List<SqlParameter>()
                {
                    new SqlParameter("@userid", SqlDbType.NVarChar, 255) { Value = empcode}

                };
                DataTable dataTable = _dbHelper.FetchData("GetemployeeDetailbyid", Params);
                var data = JsonConvert.SerializeObject(dataTable, Formatting.Indented);
                return Ok(data);
            }
            catch (Exception ex)
            {

                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet]
        [Route("create-shift")]
        public IActionResult CreateShifTiming(string shift)
        {
            try
            {
                var Params = new List<SqlParameter>()
                {
                    new SqlParameter("@Shift", SqlDbType.NVarChar, 255) { Value = shift}

                };
                _dbHelper.InsertRecord("InsertShiftTiming", Params);
               
                return Ok("succses");
            }
            catch (Exception ex)
            {

                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet]
        [Route("get-shift")]
        public IActionResult GetShift()
        {
            try
            {               
                DataTable dataTable = _dbHelper.FetchData("GetShiftTiming", null);
                var data = JsonConvert.SerializeObject(dataTable, Formatting.Indented);
                return Ok(data);
            }
            catch (Exception ex)
            {

                return StatusCode(500, ex.Message);
            }
        }


        [HttpGet]
        [Route("get-salary")]
        public IActionResult GetSalary(string month, int year)
        {
            try
            {
                List<EmployeeSalaryDetails> salaryDetails = new List<EmployeeSalaryDetails>();
                List<EmployeeSalaryComponent> employeeSalaries = new List<EmployeeSalaryComponent>();
                DataTable dataTable = _dbHelper.FetchData("GetEmployeesDataForSalary", null);
                foreach (DataRow row in dataTable.Rows) {
                    salaryDetails.Add(new EmployeeSalaryDetails
                    {
                        EmployeeCode = row["EmployeeCode"].ToString(),
                        EmployeeName = row["EmployeeName"].ToString(),
                        Workingsince = Convert.ToInt32(row["Workingsince"].ToString()),
                        DateOfJoining = Convert.ToDateTime(row["DateOfJoining"].ToString()),
                        CurrentSalary = Convert.ToDecimal(row["CurrentSalary"].ToString()),
                        Onedaysalary = Convert.ToDecimal(row["Onedaysalary"].ToString()),
                    });
                }
                if (salaryDetails.Count > 0)
                {
                    foreach (var item in salaryDetails)
                    {
                        var Params = new List<SqlParameter>()       
                        {                  
                            new SqlParameter("@EmployeeCode", SqlDbType.Int) { Value = item.EmployeeCode} ,
                            new SqlParameter("@MonthName", SqlDbType.VarChar,255) { Value = month},
                            new SqlParameter("@Year", SqlDbType.Int) { Value = year}
                        };
                        item.TotalWorkingDays = _dbHelper.FetchCounts("GetEmployeeWorkingDays", Params);

                        var Componentparams = new List<SqlParameter>()
                        {
                            new SqlParameter("@employeeid", SqlDbType.Int) { Value = item.EmployeeCode} ,                           
                        };
                        DataTable componentdataTable = _dbHelper.FetchData("GetEmployeeSalaryComponent", Componentparams);

                        foreach (DataRow components in componentdataTable.Rows)
                        {
                            employeeSalaries.Add(new EmployeeSalaryComponent
                            {
                                ComponentId = Convert.ToInt32(components["ComponentId"].ToString()),
                                ComponentName = components["ComponentName"].ToString(),
                                ConditionType = components["ConditionType"].ToString(),
                                ConditionValue = Convert.ToInt32(components["ConditionValue"].ToString()),
                                AddedDays = Convert.ToInt32(components["AddedDays"].ToString()),
                            });
                        }

                        item.salaryComponents = employeeSalaries;
                    }
                }                    
                return Ok(salaryDetails);
            }
            catch (Exception ex)
            {

                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet]
        [Route("get-salary-components")]
        public IActionResult GetSalaryComponents()
        {
            try
            {           
                DataTable dataTable = _dbHelper.FetchData("Getcomponents", null);         
                return Ok(JsonConvert.SerializeObject(dataTable, Formatting.Indented));
            }
            catch (Exception ex)
            {

                return StatusCode(500, ex.Message);
            }
        }

    }
}
