namespace College_Management.Models
{
    public class Teacher
    {
        public int Id { get; set; }
        public string? First_Name { get; set; }
        public string? Last_Name { get; set; }
        public string? Subject { get; set; }
        public DateOnly Joining_Data { get; set; }
        public string? Remarks {  get; set; }

    }
}
