using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Praktychna1
{
    public enum StudentStatus { Active, AcademicLeave, Expelled, Graduated }

    public class Student : ICloneable
    {
        private string _fullName;
        private string _recordBookNumber;

        public byte[] LabGrades { get; private set; } = new byte[10];

        public string FullName
        {
            get => _fullName;
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Length < 5)
                    throw new ArgumentException("ПІБ має містити мінімум 5 символів");
                _fullName = value;
            }
        }

        // Прізвище для оператора +
        public string LastName => FullName.Split(' ').Last();

        public DateTime DateOfBirth { get; init; }
        public int Age => DateTime.Now.Year - DateOfBirth.Year;

        public required string RecordBookNumber
        {
            get => _recordBookNumber;
            set
            {
                if (value?.Length != 8 || !long.TryParse(value, out _))
                    throw new ArgumentException("Номер заліковки має містити рівно 8 цифр");
                _recordBookNumber = value;
            }
        }

        public GradeJournal Journal { get; } = new GradeJournal();

        // ПР №4: Об'єднана властивість AverageGrade (використовує Grades)
        public double AverageGrade => Grades.Count > 0 ? Grades.Average(g => (double)g) : 0;

        public StudentStatus Status { get; set; }
        public DateTime EnrollmentDate { get; init; } = DateTime.Now;
        public string PersonalEmail { get; set; }
        public string Notes { get; set; }

        // ПР №4: Нові властивості
        public int CourseProgress { get; set; }
        public List<GradePoint> Grades { get; set; } = new List<GradePoint>();

        public void AddLabGrade(int labNumber, byte grade)
        {
            if (labNumber < 0 || labNumber >= LabGrades.Length)
                throw new IndexOutOfRangeException("Номер лабораторної має бути від 0 до 9");
            LabGrades[labNumber] = grade;
        }

        public double GetAverageLabGrade()
        {
            // Беремо лише ті лаби, де оцінка більше 0
            var completedLabs = LabGrades.Where(grade => grade > 0).ToList();
            return completedLabs.Any() ? completedLabs.Average(grade => (double)grade) : 0;
        }

        public bool IsExcellent() => AverageGrade >= 90;
        public bool IsFailing() => AverageGrade < 60;
        public int GetYearsToGraduation() => 4 - (DateTime.Now.Year - EnrollmentDate.Year);

        // Виправлено назву методу на GetFormattedInfo (видаляє помилку в Program/Group)
        public string GetFormattedInfo()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat("[Студент] {0} | Квиток: {1} | Сер. бал: {2:F2} | Прогрес: {3}%",
                FullName, RecordBookNumber, AverageGrade, CourseProgress);
            return sb.ToString();
        }

        // Додано метод ContainsKeyword (видаляє помилку пошуку)
        public bool ContainsKeyword(string keyword)
        {
            return FullName.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                   RecordBookNumber.Contains(keyword);
        }

        public void ShowDetailedInfo()
        {
            Console.WriteLine(GetFormattedInfo());
            Console.WriteLine($"   Оцінки: {string.Join(", ", Grades)}");
        }

        public object Clone()
        {
            var clone = (Student)this.MemberwiseClone();
            clone.LabGrades = (byte[])this.LabGrades.Clone();
            clone.Grades = new List<GradePoint>(this.Grades);
            return clone;
        }

        // ПР №4: Оператори порівняння 
        public static bool operator >(Student s1, Student s2)
        {
            if (s1.AverageGrade > s2.AverageGrade) return true;
            if (s1.AverageGrade == s2.AverageGrade && s1.CourseProgress > s2.CourseProgress) return true;
            return false;
        }

        public static bool operator <(Student s1, Student s2) => !(s1 > s2) && s1 != s2;
        public static bool operator >=(Student s1, Student s2) => s1 > s2 || s1 == s2;
        public static bool operator <=(Student s1, Student s2) => s1 < s2 || s1 == s2;
        public static bool operator ==(Student s1, Student s2)
        {
            if (ReferenceEquals(s1, s2)) return true;
            if (s1 is null || s2 is null) return false;
            return s1.AverageGrade == s2.AverageGrade && s1.CourseProgress == s2.CourseProgress;
        }
        public static bool operator !=(Student s1, Student s2) => !(s1 == s2);

        // ПР №4: Оператор + 
        public static string operator +(Student s1, Student s2)
        {
            return $"Команда: {s1.LastName} та {s2.LastName} (Спільний прогрес: {(s1.CourseProgress + s2.CourseProgress) / 2}%)";
        }

        public override bool Equals(object obj) => obj is Student s && this == s;
        public override int GetHashCode() => (AverageGrade, CourseProgress).GetHashCode();
    }
}