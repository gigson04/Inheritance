public class CollegeStudent : Student

{

    public string UniversityName { get; set; }
    public void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"University Name: {UniversityName}");
    }
}  