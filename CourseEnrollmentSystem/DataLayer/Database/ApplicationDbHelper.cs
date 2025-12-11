using DataLayer.Models;
namespace DataLayer.Database
{
    public static class ApplicationDbHelper
    {
   public static void SeedData(ApplicationDbContext context)
    {
        SeedCourses(context);
        SeedStudents(context);
    }

    private static void SeedCourses(ApplicationDbContext context)
    {
        if (context.Courses.Any()) return;

        var courses = new List<Course>
        {
            new Course
            {
                Title = "Introduction to Computer Science",
                Description = "Learn the fundamentals of computer science and programming",
                MaximumCapacity = 50
            },
            new Course
            {
                Title = "Data Structures and Algorithms",
                Description = "Master essential data structures and algorithmic thinking",
                MaximumCapacity = 40
            },
            new Course
            {
                Title = "Web Development Fundamentals",
                Description = "Build modern web applications with HTML, CSS, and JavaScript",
                MaximumCapacity = 60
            },
            new Course
            {
                Title = "Database Management Systems",
                Description = "Learn SQL and database design principles",
                MaximumCapacity = 45
            },
            new Course
            {
                Title = "Object-Oriented Programming",
                Description = "Master OOP concepts with C# and Java",
                MaximumCapacity = 55
            },
            new Course
            {
                Title = "Software Engineering",
                Description = "Learn software development methodologies and best practices",
                MaximumCapacity = 35
            },
            new Course
            {
                Title = "Mobile App Development",
                Description = "Build iOS and Android applications",
                MaximumCapacity = 40
            },
            new Course
            {
                Title = "Machine Learning Fundamentals",
                Description = "Introduction to AI and machine learning concepts",
                MaximumCapacity = 30
            },
            new Course
            {
                Title = "Cybersecurity Essentials",
                Description = "Learn to secure systems and networks",
                MaximumCapacity = 50
            },
            new Course
            {
                Title = "Cloud Computing",
                Description = "Introduction to AWS, Azure, and cloud services",
                MaximumCapacity = 45
            },
            new Course
            {
                Title = "Operating Systems",
                Description = "Understand how operating systems work",
                MaximumCapacity = 40
            },
            new Course
            {
                Title = "Computer Networks",
                Description = "Learn about network protocols and architectures",
                MaximumCapacity = 50
            },
            new Course
            {
                Title = "Human-Computer Interaction",
                Description = "Design user-friendly interfaces and experiences",
                MaximumCapacity = 35
            },
            new Course
            {
                Title = "Artificial Intelligence",
                Description = "Advanced AI concepts and implementations",
                MaximumCapacity = 25
            },
            new Course
            {
                Title = "Game Development",
                Description = "Create games using Unity and C#",
                MaximumCapacity = 40
            },
            new Course
            {
                Title = "DevOps Practices",
                Description = "Learn CI/CD, Docker, and deployment strategies",
                MaximumCapacity = 30
            },
            new Course
            {
                Title = "Data Science with Python",
                Description = "Data analysis and visualization using Python",
                MaximumCapacity = 45
            },
            new Course
            {
                Title = "Blockchain Technology",
                Description = "Understanding cryptocurrency and blockchain systems",
                MaximumCapacity = 35
            },
            new Course
            {
                Title = "UI/UX Design Principles",
                Description = "Learn design thinking and user experience",
                MaximumCapacity = 40
            },
            new Course
            {
                Title = "Embedded Systems Programming",
                Description = "Programming for IoT and embedded devices",
                MaximumCapacity = 30
            }
        };

        context.Courses.AddRange(courses);
        context.SaveChanges();
    }

    private static void SeedStudents(ApplicationDbContext context)
    {
        if (context.Students.Any()) return;

        var students = new List<Student>
        {
            new Student
            {
                FullName = "John Smith",
                Email = "john.smith@university.edu",
                PhoneNumber = "555-0101",
                Birthdate = new DateTime(2000, 3, 15),
                NationalIdNo = GenerateNationalId()
            },
            new Student
            {
                FullName = "Emma Johnson",
                Email = "emma.johnson@university.edu",
                PhoneNumber = "555-0102",
                Birthdate = new DateTime(1999, 7, 22),
                NationalIdNo = GenerateNationalId()
            },
            new Student
            {
                FullName = "Michael Brown",
                Email = "michael.brown@university.edu",
                PhoneNumber = "555-0103",
                Birthdate = new DateTime(2001, 1, 30),
                NationalIdNo = GenerateNationalId()
            },
            new Student
            {
                FullName = "Sarah Davis",
                Email = "sarah.davis@university.edu",
                PhoneNumber = "555-0104",
                Birthdate = new DateTime(2000, 11, 8),
                NationalIdNo = GenerateNationalId()
            },
            new Student
            {
                FullName = "Robert Wilson",
                Email = "robert.wilson@university.edu",
                PhoneNumber = "555-0105",
                Birthdate = new DateTime(1999, 5, 19),
                NationalIdNo = GenerateNationalId()
            },
            new Student
            {
                FullName = "Jennifer Lee",
                Email = "jennifer.lee@university.edu",
                PhoneNumber = "555-0106",
                Birthdate = new DateTime(2001, 8, 14),
                NationalIdNo = GenerateNationalId()
            },
            new Student
            {
                FullName = "David Miller",
                Email = "david.miller@university.edu",
                PhoneNumber = "555-0107",
                Birthdate = new DateTime(2000, 2, 28),
                NationalIdNo = GenerateNationalId()
            },
            new Student
            {
                FullName = "Lisa Taylor",
                Email = "lisa.taylor@university.edu",
                PhoneNumber = "555-0108",
                Birthdate = new DateTime(1999, 12, 3),
                NationalIdNo = GenerateNationalId()
            },
            new Student
            {
                FullName = "Thomas Anderson",
                Email = "thomas.anderson@university.edu",
                PhoneNumber = "555-0109",
                Birthdate = new DateTime(2001, 4, 17),
                NationalIdNo = GenerateNationalId()
            },
            new Student
            {
                FullName = "Amanda White",
                Email = "amanda.white@university.edu",
                PhoneNumber = "555-0110",
                Birthdate = new DateTime(2000, 9, 25),
                NationalIdNo = GenerateNationalId()
            },
            new Student
            {
                FullName = "Christopher Martin",
                Email = "christopher.martin@university.edu",
                PhoneNumber = null,
                Birthdate = new DateTime(1999, 6, 11),
                NationalIdNo = GenerateNationalId()
            },
            new Student
            {
                FullName = "Jessica Thompson",
                Email = "jessica.thompson@university.edu",
                PhoneNumber = "555-0112",
                Birthdate = new DateTime(2001, 3, 7),
                NationalIdNo = GenerateNationalId()
            },
            new Student
            {
                FullName = "Daniel Garcia",
                Email = "daniel.garcia@university.edu",
                PhoneNumber = "555-0113",
                Birthdate = new DateTime(2000, 10, 31),
                NationalIdNo = GenerateNationalId()
            },
            new Student
            {
                FullName = "Michelle Rodriguez",
                Email = "michelle.rodriguez@university.edu",
                PhoneNumber = null,
                Birthdate = new DateTime(1999, 2, 14),
                NationalIdNo = GenerateNationalId()
            },
            new Student
            {
                FullName = "James Martinez",
                Email = "james.martinez@university.edu",
                PhoneNumber = "555-0115",
                Birthdate = new DateTime(2001, 7, 9),
                NationalIdNo = GenerateNationalId()
            },
            new Student
            {
                FullName = "Patricia Hernandez",
                Email = "patricia.hernandez@university.edu",
                PhoneNumber = "555-0116",
                Birthdate = new DateTime(2000, 4, 22),
                NationalIdNo = GenerateNationalId()
            },
            new Student
            {
                FullName = "Matthew Lopez",
                Email = "matthew.lopez@university.edu",
                PhoneNumber = "555-0117",
                Birthdate = new DateTime(1999, 8, 5),
                NationalIdNo = GenerateNationalId()
            },
            new Student
            {
                FullName = "Ashley Gonzalez",
                Email = "ashley.gonzalez@university.edu",
                PhoneNumber = null,
                Birthdate = new DateTime(2001, 12, 18),
                NationalIdNo = GenerateNationalId()
            },
            new Student
            {
                FullName = "Andrew Perez",
                Email = "andrew.perez@university.edu",
                PhoneNumber = "555-0119",
                Birthdate = new DateTime(2000, 6, 29),
                NationalIdNo = GenerateNationalId()
            },
            new Student
            {
                FullName = "Elizabeth Scott",
                Email = "elizabeth.scott@university.edu",
                PhoneNumber = "555-0120",
                Birthdate = new DateTime(1999, 10, 12),
                NationalIdNo = GenerateNationalId()
            }
        };

        context.Students.AddRange(students);
        context.SaveChanges();
    }

    private static string GenerateNationalId()
    {
        var random = new Random();
        return $"ID{random.Next(10000000, 99999999)}";
    }
    }
}


 

