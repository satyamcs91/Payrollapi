using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Payroll_Management_System.DBHelper;
using Payrollapi.Models;
using System.Data.SqlClient;
using System.Data;
using Newtonsoft.Json;
using System.Xml.Linq;

namespace Payrollapi.Controllers
{
    [ApiController]
    public class MasterController : ControllerBase
    {
        private readonly helper _dbHelper;

        public MasterController(helper dbHelper)
        {
            _dbHelper = dbHelper;
        }


        [HttpPost]
        [Route("create-components")]
        public IActionResult CreateWage([FromBody] Components components)
        {
            try
            {
                var Params = new List<SqlParameter>()
                {
                    new SqlParameter("@ComponentId", SqlDbType.Int) { Value =  _dbHelper.GenerateRandomNumber()},
                    new SqlParameter("@ComponentName", SqlDbType.NVarChar, 255) { Value = components.ComponentName },
                    new SqlParameter("@Formula", SqlDbType.NVarChar, 255) { Value = components.Formula },                                      
                    new SqlParameter("@ConditionId", SqlDbType.Int) { Value = _dbHelper.GenerateRandomNumber() },
                    new SqlParameter("@ConditionType", SqlDbType.NVarChar, 255) { Value = components.ConditionType },
                    new SqlParameter("@ConditionValue", SqlDbType.Int) { Value = components.ConditionValue },
                };
                return Ok(_dbHelper.InsertRecordWithMessage("InsertSampleData", Params));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost]
        [Route("create-lop")]
        public IActionResult CreateLop([FromBody] LOP lop)
        {
            try
            {
                var Params = new List<SqlParameter>()
                {
                   
                    new SqlParameter("@Name", SqlDbType.NVarChar, 255) { Value = lop.name},
                  
                };

                string Message = _dbHelper.InsertRecordWithMessage("InsertLOP", Params);

                foreach (var item in lop.formulas)
                {
                    var formulaParams = new List<SqlParameter>()
                    {

                   
                        new SqlParameter("@LopId", SqlDbType.Int) { Value = Convert.ToInt32(Message)},
                        new SqlParameter("@ReqDay", SqlDbType.Int) { Value = item.Reqday},
                        new SqlParameter("@AddedDay", SqlDbType.Int) { Value = item.AddedDay},

                    };
                    _dbHelper.InsertRecordWithMessage("InsertLOP", formulaParams);
                }

                return Ok("Created Sucsessfully..");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }


        [HttpGet]
        [Route("get-lop")]
        public IActionResult Getlop()
        {
            try
            {
                DataTable dataTable = _dbHelper.FetchData("GetLOP", null);
                var data = JsonConvert.SerializeObject(dataTable, Formatting.Indented);
                return Ok(data);
            }
            catch (Exception ex)
            {

                return StatusCode(500, ex.Message);
            }
        }

    }
}
