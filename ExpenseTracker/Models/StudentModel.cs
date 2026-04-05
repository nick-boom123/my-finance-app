namespace ExpenseTracker.Models
{
    public class StudentModel
    {
        public int StudentId { get; set; }
        public bool is_super_admin { get; set; }
        public string? StudentName { get; set; }
        public int StudentRollno { get; set; }
    
      

        public string GetStudentDetails(string name)
        {
            return name; 
        }

    }

    
}
