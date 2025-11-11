namespace College_Management.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string? First_Name { get; set; }
        public string? Last_Name { get; set; }
        public DateOnly DOB { get; set; }
        public double CGPA { get; set; }
        public string? Remarks { get; set; }



    }
}
