namespace Payrollapi.Models
{
    public class AllowancesByUser
    {
        public int userid { get; set; }
        public string type { get; set; }
        public decimal amount { get; set; }

    }

    public class DeductionsByUser
    {
        public int userid { get; set; }
        public string type { get; set; }
        public decimal amount { get; set; }

    }

    public class LOP
    {
        public int id { get; set; }
        public string name { get; set; }

        public List<LOPFormula> formulas { get; set; }
      
    }

    public class LOPFormula
    {
      
        public int Reqday { get; set; }
        public int AddedDay { get; set; }

    }
}
