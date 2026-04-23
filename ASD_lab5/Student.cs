using System;

public class Student
{
    private readonly string lastName;
    private readonly int course;
    private readonly string faculty;
    private readonly int missedHours;

    public string LastName { get { return lastName; } }
    public int Course { get { return course; } }
    public string Faculty { get { return faculty; } }
    public int MissedHours { get { return missedHours; } }

    public Student(string lastName, int course, string faculty, int missedHours)
    {
        if (string.IsNullOrWhiteSpace(lastName)) throw new ArgumentException("lastName is required");
        if (course <= 0) throw new ArgumentException("course must be positive");
        if (string.IsNullOrWhiteSpace(faculty)) throw new ArgumentException("faculty is required");
        if (missedHours < 0) throw new ArgumentException("missedHours must be >= 0");

        this.lastName = lastName;
        this.course = course;
        this.faculty = faculty;
        this.missedHours = missedHours;
    }
    public string ToLine()
    {
        return missedHours.ToString().PadLeft(4) + " | " + lastName.PadRight(12) +
               " | course=" + course.ToString().PadLeft(2) +
               " | faculty=" + faculty;
    }
}