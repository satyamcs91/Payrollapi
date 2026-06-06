using System.Data;
using System.Data.SqlClient;

namespace Payroll_Management_System.DBHelper
{
    public class helper
    {
        public string Connectionstring = "Server=164.52.223.163;Database=EventManagement;User Id=sa;Password=Poxo@1234;";
        public void InsertRecord(string procedureName, List<SqlParameter> parameters)
        {
            using (SqlConnection connection = new SqlConnection(Connectionstring))
            {
                using (SqlCommand command = new SqlCommand(procedureName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddRange(parameters.ToArray());
                    try
                    {
                        connection.Open();
                        command.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error: {ex.Message}");
                    }
                }
            }
        }

        public int GenerateRandomNumber()
        {
            Random random = new Random();
            return random.Next(1000, 10000);
        }
        public string InsertRecordWithMessage(string procedureName, List<SqlParameter> parameters)
        {
            string message = string.Empty;

            using (SqlConnection connection = new SqlConnection(Connectionstring))
            {
                using (SqlCommand command = new SqlCommand(procedureName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddRange(parameters.ToArray());

                    // Add output parameter for message
                    SqlParameter messageParameter = new SqlParameter("@Message", SqlDbType.NVarChar, 255);
                    messageParameter.Direction = ParameterDirection.Output;
                    command.Parameters.Add(messageParameter);

                    try
                    {
                        connection.Open();
                      int isdone =  command.ExecuteNonQuery();

                        // Retrieve the message after executing the procedure
                        message = messageParameter.Value.ToString();
                        
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error: {ex.Message}");
                    }
                }
            }

            return message;
        }


        public DataTable FetchData(string procedureName, List<SqlParameter> parameters)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection connection = new SqlConnection(Connectionstring))
            {
                using (SqlCommand command = new SqlCommand(procedureName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    if (parameters != null)
                    {
                        command.Parameters.AddRange(parameters.ToArray());
                    }

                    try
                    {
                        connection.Open();

                        using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                        {
                            adapter.Fill(dataTable);
                        }
                    }
                    catch (Exception ex)
                    {
                        // Log the exception to a logging system or log file
                        Console.WriteLine($"Error: {ex.Message}");
                    }
                }
            }

            return dataTable;
        }


        public int FetchCounts(string procedureName, List<SqlParameter> parameters)
        {
            int employeeCount = 0;

            using (SqlConnection connection = new SqlConnection(Connectionstring))
            {
                using (SqlCommand command = new SqlCommand(procedureName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    if (parameters != null)
                    {
                        command.Parameters.AddRange(parameters.ToArray());
                    }
                    SqlParameter messageParameter = new SqlParameter("@count", SqlDbType.NVarChar, 255);
                    messageParameter.Direction = ParameterDirection.Output;
                    command.Parameters.Add(messageParameter);
                    try
                    {
                        connection.Open();
                        command.ExecuteNonQuery();
                        employeeCount = Convert.ToInt32(messageParameter.Value);
                    }
                    catch (Exception ex)
                    {
                        // Log the exception to a logging system or log file
                        Console.WriteLine($"Error: {ex.Message}");
                    }
                }
            }

            return employeeCount;
        }


    }
}
