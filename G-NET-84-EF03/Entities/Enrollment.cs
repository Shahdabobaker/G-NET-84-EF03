using G_NET_84_EF03.Enums;

namespace G_NET_84_EF03.Entities;
public class Enrollment
{
    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;

    public int CourseId { get; set; }
    public Course Course { get; set; } = null!;

    public DateTime EnrollmentDate { get; set; }
    public int Progress { get; set; }
    public EnrollmentStatus Status { get; set; }

    public decimal? FinalGrade { get; set; }
}