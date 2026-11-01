using G_NET_84_EF03.Data;
using G_NET_84_EF03.Entities;
using G_NET_84_EF03.Enums;
using Microsoft.EntityFrameworkCore;

namespace G_NET_84_EF03;

internal class Program
{
    static void Main(string[] args)
    {
        using var context = new LearningPlatformContext();

        // Apply pending migrations (creates/updates the database)
        context.Database.Migrate();

        #region Part 02: Seeding from code (Students & Enrollments)
        SeedStudentsAndEnrollments(context);
        #endregion
        Console.WriteLine("\n===== CREATE =====");
        AddInstructor(context);
        AddCourse(context, instructorId: 1, categoryId: 3);  
        AddCourse(context, instructorId: 99, categoryId: 3);  
        AddCourse(context, instructorId: 1, categoryId: 99);
        AddStudents(context);
        EnrollStudent(context, studentId: 1, courseId: 5);    
        EnrollStudent(context, studentId: 1, courseId: 5);    
        EnrollStudent(context, studentId: 1, courseId: 4);   
        EnrollStudent(context, studentId: 999, courseId: 1);  
        EnrollStudent(context, studentId: 1, courseId: 999);
        Console.WriteLine("\n===== READ =====");
        FindCourse(context, id: 1, title: "Advanced EF Core");      
        FindCourse(context, id: 999, title: "Not A Real Course");
        FilterCourses(context, minPrice: 30m, maxPrice: 70m);      
        FilterCourses(context, minPrice: 1000m, maxPrice: 2000m);
        ShowSubCategories(context, categoryId: 1);    
        ShowSubCategories(context, categoryId: 99);
        CourseRoster(context, courseId: 1);     
        CourseRoster(context, courseId: 4);     
        CourseRoster(context, courseId: 999);
        Console.WriteLine("\n===== UPDATE =====");
        ChangePrice(context, courseId: 1, newPrice: 54.99m);    
        ChangePrice(context, courseId: 999, newPrice: 54.99m);  
        ChangePrice(context, courseId: 1, newPrice: -5m);
        UpdateProgress(context, studentId: 1, courseId: 2, newProgress: 70);   
        UpdateProgress(context, studentId: 1, courseId: 2, newProgress: 100);   
        UpdateProgress(context, studentId: 1, courseId: 2, newProgress: 150);   
        UpdateProgress(context, studentId: 999, courseId: 1, newProgress: 50);
        PublishCourse(context, courseId: 6);     
        PublishCourse(context, courseId: 6);    
        PublishCourse(context, courseId: 999);
        Console.WriteLine("\n===== DELETE =====");
        Unenroll(context, studentId: 3, courseId: 5);    
        Unenroll(context, studentId: 999, courseId: 1);
        DeleteCategoryUnsafe(context, categoryId: 1);      
        int tempCategoryId = CreateTempCategory(context);  
        DeleteCategorySafe(context, categoryId: 1);        
        DeleteCategorySafe(context, categoryId: tempCategoryId); 
        DeleteCategorySafe(context, categoryId: 999);
        int tempCourseId = CreateTempCourseWithEnrollments(context);  
        DeleteCourse(context, tempCourseId);                         
        DeleteCourse(context, courseId: 999);
        Console.WriteLine("\n===== BULK =====");
        BulkRaisePrice(context, CourseLevel.Beginner);
        BulkDeleteDropped(context);
    }

    #region Part 02: Seeding from code (Students & Enrollments)
    // At least 5 students and 8 enrollments covering all three statuses.
    // Seed only when the table is empty, so running the app twice
    // does not duplicate data.
    static void SeedStudentsAndEnrollments(LearningPlatformContext context)
    {
        if (!context.Students.Any())
        {
            var students = new List<Student>
            {
                new Student { FullName = "Sara Mohamed",  Email = "sara@mail.com",  DateOfBirth = new DateTime(2000, 5, 12) },
                new Student { FullName = "Ali Mahmoud",   Email = "ali@mail.com",   DateOfBirth = new DateTime(1999, 8, 3)  },
                new Student { FullName = "Nour Hassan",   Email = "nour@mail.com",  DateOfBirth = new DateTime(2001, 1, 25) },
                new Student { FullName = "Youssef Adel",  Email = "youssef@mail.com", DateOfBirth = new DateTime(1998, 11, 9) },
                new Student { FullName = "Laila Samir",   Email = "laila@mail.com", DateOfBirth = new DateTime(2002, 3, 30) }
            };

            context.Students.AddRange(students);
            context.SaveChanges();
            Console.WriteLine($"Seeded {students.Count} students.");
        }
        else
        {
            Console.WriteLine("Students already exist, skipping seed.");
        }

        if (!context.Enrollments.Any())
        {
            // Read the generated student Ids (works even if Ids don't start at 1)
            var ids = context.Students
                             .OrderBy(s => s.Id)
                             .Select(s => s.Id)
                             .Take(5)
                             .ToList();

            // Only published courses (Ids 1, 2, 3, 5) accept enrollments
            var enrollments = new List<Enrollment>
            {
                new Enrollment { StudentId = ids[0], CourseId = 1, EnrollmentDate = new DateTime(2026, 2, 1),  Progress = 100, Status = EnrollmentStatus.Completed, FinalGrade = 92.50m },
                new Enrollment { StudentId = ids[0], CourseId = 2, EnrollmentDate = new DateTime(2026, 3, 5),  Progress = 40,  Status = EnrollmentStatus.Active },
                new Enrollment { StudentId = ids[1], CourseId = 1, EnrollmentDate = new DateTime(2026, 2, 10), Progress = 60,  Status = EnrollmentStatus.Active },
                new Enrollment { StudentId = ids[1], CourseId = 3, EnrollmentDate = new DateTime(2026, 3, 15), Progress = 20,  Status = EnrollmentStatus.Dropped },
                new Enrollment { StudentId = ids[2], CourseId = 2, EnrollmentDate = new DateTime(2026, 3, 20), Progress = 100, Status = EnrollmentStatus.Completed, FinalGrade = 85.00m },
                new Enrollment { StudentId = ids[2], CourseId = 5, EnrollmentDate = new DateTime(2026, 4, 25), Progress = 30,  Status = EnrollmentStatus.Active },
                new Enrollment { StudentId = ids[3], CourseId = 3, EnrollmentDate = new DateTime(2026, 4, 1),  Progress = 10,  Status = EnrollmentStatus.Dropped },
                new Enrollment { StudentId = ids[4], CourseId = 1, EnrollmentDate = new DateTime(2026, 4, 10), Progress = 75,  Status = EnrollmentStatus.Active }
            };

            context.Enrollments.AddRange(enrollments);
            context.SaveChanges();
            Console.WriteLine($"Seeded {enrollments.Count} enrollments.");
        }
        else
        {
            Console.WriteLine("Enrollments already exist, skipping seed.");
        }
    }
    #endregion

    #region Create: Add an instructor
    // Insert a new instructor and print the generated Id.
    static void AddInstructor(LearningPlatformContext context)
    {
        string email = "khaled.mostafa@learn.com";

        // Email is unique, so check first to avoid a crash on the second run
        if (context.Instructors.Any(i => i.Email == email))
        {
            Console.WriteLine($"[AddInstructor] An instructor with email '{email}' already exists.");
            return;
        }

        var instructor = new Instructor
        {
            FullName = "Khaled Mostafa",
            Email = email,
            Bio = "Cloud and DevOps engineer.",
            JoinedDate = DateTime.Now
        };

        context.Instructors.Add(instructor);
        context.SaveChanges();

        Console.WriteLine($"[AddInstructor] Instructor added. Generated Id = {instructor.Id}");
    }
    #endregion

    #region Create: Add a course
    static void AddCourse(LearningPlatformContext context, int instructorId, int categoryId)
    {
        if (!context.Instructors.Any(i => i.Id == instructorId))
        {
            Console.WriteLine($"[AddCourse] Instructor with Id {instructorId} was not found.");
            return;
        }

        if (!context.Categories.Any(c => c.Id == categoryId))
        {
            Console.WriteLine($"[AddCourse] Category with Id {categoryId} was not found.");
            return;
        }

        string title = "Clean Architecture in .NET";

        // Avoid adding the same course on every run
        if (context.Courses.Any(c => c.Title == title))
        {
            Console.WriteLine($"[AddCourse] A course titled '{title}' already exists.");
            return;
        }

        var course = new Course
        {
            Title = title,
            Description = "Design maintainable .NET applications.",
            Price = 89.99m,
            Level = CourseLevel.Advanced,
            IsPublished = false,
            PublishedDate = null,
            InstructorId = instructorId,
            CategoryId = categoryId
        };

        context.Courses.Add(course);
        context.SaveChanges();

        Console.WriteLine($"[AddCourse] Course added. Generated Id = {course.Id}");
    }
    #endregion

    #region Create: Add several students
    static void AddStudents(LearningPlatformContext context)
    {
        var newStudents = new List<Student>
        {
            new Student { FullName = "Mariam Fathy", Email = "mariam@mail.com", DateOfBirth = new DateTime(2000, 7, 14) },
            new Student { FullName = "Hany Zaki",    Email = "hany@mail.com",   DateOfBirth = new DateTime(1997, 2, 20) },
            new Student { FullName = "Dina Ashraf",  Email = "dina@mail.com",   DateOfBirth = new DateTime(2003, 9, 5)  }
        };

        // Email is unique: stop if any of them already exists
        var emails = newStudents.Select(s => s.Email).ToList();
        if (context.Students.Any(s => emails.Contains(s.Email)))
        {
            Console.WriteLine("[AddStudents] These students were already added before.");
            return;
        }

        context.Students.AddRange(newStudents);
        context.SaveChanges();   // one SaveChanges for all three

        Console.WriteLine("[AddStudents] Students added:");
        foreach (var s in newStudents)
            Console.WriteLine($"   Id = {s.Id}, Name = {s.FullName}");
    }
    #endregion

    #region Create: Enroll a student
    static void EnrollStudent(LearningPlatformContext context, int studentId, int courseId)
    {
        var student = context.Students.Find(studentId);
        if (student == null)
        {
            Console.WriteLine($"[Enroll] Refused: student {studentId} was not found.");
            return;
        }

        var course = context.Courses.Find(courseId);
        if (course == null)
        {
            Console.WriteLine($"[Enroll] Refused: course {courseId} was not found.");
            return;
        }

        if (!course.IsPublished)
        {
            Console.WriteLine($"[Enroll] Refused: course '{course.Title}' is not published yet.");
            return;
        }

        if (context.Enrollments.Any(e => e.StudentId == studentId && e.CourseId == courseId))
        {
            Console.WriteLine($"[Enroll] Refused: {student.FullName} is already enrolled in '{course.Title}'.");
            return;
        }

        var enrollment = new Enrollment
        {
            StudentId = studentId,
            CourseId = courseId,
            EnrollmentDate = DateTime.Now,
            Progress = 0,
            Status = EnrollmentStatus.Active
        };

        context.Enrollments.Add(enrollment);
        context.SaveChanges();

        Console.WriteLine($"[Enroll] {student.FullName} was enrolled in '{course.Title}'.");
    }
    #endregion

    #region Read: Find a course
    static void FindCourse(LearningPlatformContext context, int id, string title)
    {
        var byId = context.Courses.Find(id);
        if (byId == null)
            Console.WriteLine($"[FindCourse] Find({id}): not found.");
        else
            Console.WriteLine($"[FindCourse] Find({id}): {byId.Title} - Price = {byId.Price}");

        var byTitle = context.Courses.FirstOrDefault(c => c.Title == title);
        if (byTitle == null)
            Console.WriteLine($"[FindCourse] FirstOrDefault('{title}'): not found.");
        else
            Console.WriteLine($"[FindCourse] FirstOrDefault('{title}'): Id = {byTitle.Id}, Price = {byTitle.Price}");
    }
    #endregion

    #region Read: Filter courses
    static void FilterCourses(LearningPlatformContext context, decimal minPrice, decimal maxPrice)
    {
        if (minPrice > maxPrice)
        {
            Console.WriteLine("[FilterCourses] The minimum price cannot be greater than the maximum price.");
            return;
        }

        var courses = context.Courses
                             .Where(c => c.Price >= minPrice && c.Price <= maxPrice)
                             .OrderByDescending(c => c.Price)
                             .Select(c => new { c.Title, c.Level, c.Price })
                             .ToList();

        Console.WriteLine($"[FilterCourses] Courses priced between {minPrice} and {maxPrice}:");

        if (courses.Count == 0)
        {
            Console.WriteLine("   No courses found in this price range.");
            return;
        }

        foreach (var c in courses)
            Console.WriteLine($"   {c.Title} | {c.Level} | {c.Price}");
    }
    #endregion

    #region Read: Sub-categories
    static void ShowSubCategories(LearningPlatformContext context, int categoryId)
    {
        var category = context.Categories.Find(categoryId);
        if (category == null)
        {
            Console.WriteLine($"[SubCategories] Category with Id {categoryId} was not found.");
            return;
        }

        // Direct children: categories whose parent is this category
        var subCategories = context.Categories
                                   .Where(c => c.ParentCategoryId == categoryId)
                                   .OrderBy(c => c.Name)
                                   .Select(c => c.Name)
                                   .ToList();

        Console.WriteLine($"[SubCategories] Direct sub-categories of '{category.Name}':");
        if (subCategories.Count == 0)
            Console.WriteLine("   (none)");
        else
            foreach (var name in subCategories)
                Console.WriteLine($"   {name}");

        // Top-level categories: categories without a parent
        var topLevel = context.Categories
                              .Where(c => c.ParentCategoryId == null)
                              .OrderBy(c => c.Name)
                              .Select(c => c.Name)
                              .ToList();

        Console.WriteLine("[SubCategories] Top-level categories:");
        foreach (var name in topLevel)
            Console.WriteLine($"   {name}");
    }
    #endregion

    #region Read: Course roster
    static void CourseRoster(LearningPlatformContext context, int courseId)
    {
        var course = context.Courses.Find(courseId);
        if (course == null)
        {
            Console.WriteLine($"[Roster] Course with Id {courseId} was not found.");
            return;
        }
        var studentIds = context.Enrollments
                                .Where(e => e.CourseId == courseId)
                                .Select(e => e.StudentId)
                                .ToList();

        Console.WriteLine($"[Roster] '{course.Title}' has {studentIds.Count} enrolled student(s).");

        if (studentIds.Count == 0)
            return;
        var names = context.Students
                           .Where(s => studentIds.Contains(s.Id))
                           .OrderBy(s => s.FullName)
                           .Select(s => s.FullName)
                           .ToList();

        foreach (var name in names)
            Console.WriteLine($"   {name}");
    }
    #endregion

    #region Update: Change a price
    static void ChangePrice(LearningPlatformContext context, int courseId, decimal newPrice)
    {
        if (newPrice <= 0)
        {
            Console.WriteLine($"[ChangePrice] Invalid price {newPrice}: it must be greater than 0.");
            return;
        }

        var course = context.Courses.Find(courseId);
        if (course == null)
        {
            Console.WriteLine($"[ChangePrice] Course with Id {courseId} was not found.");
            return;
        }

        if (course.Price == newPrice)
        {
            Console.WriteLine($"[ChangePrice] '{course.Title}' already costs {newPrice}. Nothing to change.");
            return;
        }

        decimal oldPrice = course.Price;

        course.Price = newPrice;   
        context.SaveChanges();     

        Console.WriteLine($"[ChangePrice] '{course.Title}': {oldPrice} -> {newPrice}");
    }
    #endregion

    #region Update: Update progress
    static void UpdateProgress(LearningPlatformContext context, int studentId, int courseId, int newProgress)
    {
        if (newProgress < 0 || newProgress > 100)
        {
            Console.WriteLine($"[UpdateProgress] Invalid progress {newProgress}: it must be between 0 and 100.");
            return;
        }
        var enrollment = context.Enrollments.Find(studentId, courseId);
        if (enrollment == null)
        {
            Console.WriteLine($"[UpdateProgress] No enrollment found for student {studentId} in course {courseId}.");
            return;
        }

        if (enrollment.Status == EnrollmentStatus.Completed)
        {
            Console.WriteLine($"[UpdateProgress] Enrollment ({studentId}, {courseId}) is already Completed. Nothing to update.");
            return;
        }

        if (enrollment.Status == EnrollmentStatus.Dropped)
        {
            Console.WriteLine($"[UpdateProgress] Enrollment ({studentId}, {courseId}) was Dropped. Progress cannot be updated.");
            return;
        }

        int oldProgress = enrollment.Progress;
        enrollment.Progress = newProgress;

        if (newProgress == 100)
            enrollment.Status = EnrollmentStatus.Completed;

        context.SaveChanges();

        if (newProgress == 100)
            Console.WriteLine($"[UpdateProgress] Progress {oldProgress} -> 100. Status set to Completed.");
        else
            Console.WriteLine($"[UpdateProgress] Progress {oldProgress} -> {newProgress} (status: {enrollment.Status}).");
    }
    #endregion

    #region Update: Publish a course
    static void PublishCourse(LearningPlatformContext context, int courseId)
    {
        var course = context.Courses.Find(courseId);
        if (course == null)
        {
            Console.WriteLine($"[PublishCourse] Course with Id {courseId} was not found.");
            return;
        }

        if (course.IsPublished)
        {
            Console.WriteLine($"[PublishCourse] '{course.Title}' is already published (since {course.PublishedDate:yyyy-MM-dd}).");
            return;
        }

        course.IsPublished = true;
        course.PublishedDate = DateTime.Now;  

        context.SaveChanges();

        Console.WriteLine($"[PublishCourse] '{course.Title}' is now published on {course.PublishedDate:yyyy-MM-dd}.");
    }
    #endregion

    #region Delete: Unenroll
    static void Unenroll(LearningPlatformContext context, int studentId, int courseId)
    {
        var enrollment = context.Enrollments.Find(studentId, courseId);
        if (enrollment == null)
        {
            Console.WriteLine($"[Unenroll] No enrollment found for student {studentId} in course {courseId}.");
            return;
        }

        context.Enrollments.Remove(enrollment); 
        context.SaveChanges();                    

        Console.WriteLine($"[Unenroll] Enrollment of student {studentId} in course {courseId} was deleted.");
    }
    #endregion

    #region Delete: Delete a category
    static void DeleteCategoryUnsafe(LearningPlatformContext context, int categoryId)
    {
        context.ChangeTracker.Clear();
        var category = context.Categories.Find(categoryId);
        if (category == null)
        {
            Console.WriteLine($"[DeleteCategory-Unsafe] Category with Id {categoryId} was not found.");
            return;
        }

        try
        {
            Console.WriteLine($"[DeleteCategory-Unsafe] Trying to delete '{category.Name}' without checking...");
            context.Categories.Remove(category);
            context.SaveChanges();   
            Console.WriteLine("[DeleteCategory-Unsafe] Deleted.");
        }
        catch (DbUpdateException ex)
        {
            Console.WriteLine($"[DeleteCategory-Unsafe] DbUpdateException: {ex.Message}");
            Console.WriteLine($"[DeleteCategory-Unsafe] Reason: {ex.InnerException?.Message}");
            context.ChangeTracker.Clear();
        }
    }
    static int CreateTempCategory(LearningPlatformContext context)
    {
        var existing = context.Categories.FirstOrDefault(c => c.Name == "Temporary Category");
        if (existing != null)
            return existing.Id;
        var temp = new Category
        {
            Name = "Temporary Category",
            Description = "Created only to test deletion",
            ParentCategoryId = null
        };
        context.Categories.Add(temp);
        context.SaveChanges();
        Console.WriteLine($"[Setup] Temporary category created (Id = {temp.Id}).");
        return temp.Id;
    }
    static void DeleteCategorySafe(LearningPlatformContext context, int categoryId)
    {
        var category = context.Categories.Find(categoryId);
        if (category == null)
        {
            Console.WriteLine($"[DeleteCategory-Safe] Category with Id {categoryId} was not found.");
            return;
        }

        if (context.Categories.Any(c => c.ParentCategoryId == categoryId))
        {
            Console.WriteLine($"[DeleteCategory-Safe] Refused: '{category.Name}' still has sub-categories.");
            return;
        }

        if (context.Courses.Any(c => c.CategoryId == categoryId))
        {
            Console.WriteLine($"[DeleteCategory-Safe] Refused: '{category.Name}' still has courses.");
            return;
        }

        context.Categories.Remove(category);
        context.SaveChanges();
        Console.WriteLine($"[DeleteCategory-Safe] '{category.Name}' was deleted.");
    }
    #endregion

    #region Delete: Delete a course
    static int CreateTempCourseWithEnrollments(LearningPlatformContext context)
    {
        var temp = new Course
        {
            Title = "Temporary Course",
            Description = "Created only to test deletion",
            Price = 10m,
            Level = CourseLevel.Beginner,
            IsPublished = true,
            PublishedDate = DateTime.Now,
            InstructorId = 1,
            CategoryId = 3
        };

        context.Courses.Add(temp);
        context.SaveChanges();
        context.Enrollments.AddRange(
            new Enrollment { StudentId = 1, CourseId = temp.Id, EnrollmentDate = DateTime.Now, Progress = 0, Status = EnrollmentStatus.Active },
            new Enrollment { StudentId = 2, CourseId = temp.Id, EnrollmentDate = DateTime.Now, Progress = 0, Status = EnrollmentStatus.Active });
        context.SaveChanges();
        Console.WriteLine($"[Setup] Temporary course created (Id = {temp.Id}) with 2 enrollments.");
        return temp.Id;
    }
    static void DeleteCourse(LearningPlatformContext context, int courseId)
    {
        var course = context.Courses.Find(courseId);
        if (course == null)
        {
            Console.WriteLine($"[DeleteCourse] Course with Id {courseId} was not found.");
            return;
        }
        int before = context.Enrollments.Count(e => e.CourseId == courseId);
        Console.WriteLine($"[DeleteCourse] '{course.Title}' has {before} enrollment(s) before deleting.");
        context.Courses.Remove(course);
        context.SaveChanges();
        int after = context.Enrollments.Count(e => e.CourseId == courseId);
        Console.WriteLine($"[DeleteCourse] '{course.Title}' deleted. Enrollments after deleting: {after}.");

    }
    #endregion

    #region Bulk: Bulk price raise
    static void BulkRaisePrice(LearningPlatformContext context, CourseLevel level)
    {
        int affected = context.Courses
                              .Where(c => c.IsPublished && c.Level == level)
                              .ExecuteUpdate(s => s.SetProperty(c => c.Price, c => c.Price * 1.10m));
        if (affected == 0)
            Console.WriteLine($"[BulkRaisePrice] No published {level} courses were found. Nothing changed.");
        else
            Console.WriteLine($"[BulkRaisePrice] Price raised by 10% for published {level} courses. Rows affected: {affected}");
    }
    #endregion

    #region Bulk: Bulk delete
    static void BulkDeleteDropped(LearningPlatformContext context)
    {
        int deleted = context.Enrollments
                             .Where(e => e.Status == EnrollmentStatus.Dropped)
                             .ExecuteDelete();
        if (deleted == 0)
            Console.WriteLine("[BulkDeleteDropped] No Dropped enrollments were found. Nothing deleted.");
        else
            Console.WriteLine($"[BulkDeleteDropped] Dropped enrollments deleted. Rows affected: {deleted}");
    }
    #endregion





















}
