using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;

namespace Praktychna1
{
    public class StudentGroup
    {
        public string GroupName { get; set; }
        public string Specialization { get; set; }
        public int Course { get; set; }

        private List<Student> _students = new List<Student>();
        private PortMatrix _portMatrix = new PortMatrix();
        private StringBuilder _internalLogger = new StringBuilder();

        public int GroupSize => _students.Count;
        public double AverageGroupGrade => _students.Any() ? _students.Average(s => s.AverageGrade) : 0;

        // ПР №4: Індексатор
        public Student this[string recordBookNumber]
        {
            get => _students.FirstOrDefault(s => s.RecordBookNumber == recordBookNumber);
        }

        // ПР №4: Оператор +
        public static StudentGroup operator +(StudentGroup g1, StudentGroup g2)
        {
            var mergedGroup = new StudentGroup
            {
                GroupName = $"{g1.GroupName}+{g2.GroupName}",
                Specialization = g1.Specialization,
                Course = g1.Course
            };
            mergedGroup._students.AddRange(g1._students);
            mergedGroup._students.AddRange(g2._students);
            mergedGroup.LogAction($"Об'єднано групи {g1.GroupName} та {g2.GroupName}");
            return mergedGroup;
        }

        // У класі StudentGroup
        public double AverageGroupLabGrade =>
            _students.Any() ? _students.Average(s => s.GetAverageLabGrade()) : 0;

        public void AddStudent(Student s) => _students.Add(s);
        public void RemoveStudent(string recordBookNumber) => _students.RemoveAll(s => s.RecordBookNumber == recordBookNumber);
        public List<Student> GetAllStudents() => _students;

        // Відновлений метод пошуку (тепер повертає рядок для пункту 10 меню)
        public string SearchByNameFragment(string fragment)
        {
            var results = _students.Where(s => s.FullName.Contains(fragment, StringComparison.OrdinalIgnoreCase)).ToList();
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"Результати пошуку ({fragment}): {results.Count}");
            foreach (var s in results) sb.AppendLine(s.GetFormattedInfo());
            return sb.ToString();
        }

        // ПР №3: Експорт тепер повертає рядок (щоб працював File.WriteAllText у Program.cs)
        public string ExportToCsv(string path = null)
        {
            StringBuilder csv = new StringBuilder();
            csv.AppendLine("FullName,RecordBookNumber,AverageGrade");
            foreach (var s in _students)
            {
                csv.AppendLine($"{s.FullName},{s.RecordBookNumber},{s.AverageGrade:F2}");
            }

            string content = csv.ToString();

            // Якщо шлях передано, записуємо у файл
            if (!string.IsNullOrEmpty(path))
            {
                File.WriteAllText(path, content);
                LogAction($"Експорт у CSV: {path}");
            }

            return content;
        }

        public void AssignStudentToPort(string recordBook, int row, int col)
        {
            var student = this[recordBook];
            if (student == null) throw new Exception("Студента не знайдено");
            _portMatrix.OpenPort(row, col);
            LogAction($"Студент {student.FullName} зайняв місце [{row},{col}]");
        }

        private void LogAction(string message) => _internalLogger.AppendLine($"[{DateTime.Now:HH:mm:ss}] {message}");
        public string GetSystemLogs() => _internalLogger.ToString();
        public string GetPortMap() => _portMatrix.GetStatusReport();

        // Повна статистика (ПР №2 + ПР №4)
        public string GetGroupStatistics()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("=== ЦЕНТРАЛІЗОВАНА СТАТИСТИКА ГРУПИ ===");
            sb.AppendFormat("Група: {0}\n", GroupName);
            sb.AppendFormat("Кількість студентів: {0}\n", GroupSize);

            // Середнє від середніх балів за лаби кожного студента
            sb.AppendFormat("Середній успіх групи (лаби): {0:F2} / 100\n", AverageGroupLabGrade);

            // Твій загальний бал (той, що 8.75 був)
            sb.AppendFormat("Загальний рейтинг (GradePoint): {0:F2}\n", AverageGroupGrade);

            return sb.ToString();
        }

        public void SaveToFile(string filename)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText(filename, JsonSerializer.Serialize(_students, options));
        }

        public void LoadFromFile(string filename)
        {
            if (!File.Exists(filename)) return;
            _students = JsonSerializer.Deserialize<List<Student>>(File.ReadAllText(filename)) ?? new List<Student>();
        }

        // ПР №4: Пошук найкращого
        public Student BestStudent()
        {
            if (!_students.Any()) return null;
            Student best = _students[0];
            foreach (var student in _students)
                if (student > best) best = student; // Використовує оператор > 
            return best;
        }

        public StudentGroup MergeGroups(StudentGroup other) => this + other;

    public void ImportStudentsFromText(string data)
        {
            if (string.IsNullOrWhiteSpace(data)) return;

            // Розбиваємо вхідний текст на рядки
            string[] lines = data.Split(new[] { Environment.NewLine, "\n" }, StringSplitOptions.RemoveEmptyEntries);

            foreach (string line in lines)
            {
                try
                {
                    // Передбачаємо формат: ПІБ;НомерЗаліковки
                    string[] parts = line.Split(';');
                    if (parts.Length >= 2)
                    {
                        var newStudent = new Student
                        {
                            FullName = parts[0].Trim(),
                            RecordBookNumber = parts[1].Trim(),
                            DateOfBirth = DateTime.Now.AddYears(-18) // Значення за замовчуванням
                        };
                        AddStudent(newStudent);
                    }
                }
                catch (Exception ex)
                {
                    LogAction($"Помилка імпорту рядка '{line}': {ex.Message}");
                }
            }
            LogAction($"Завершено імпорт студентів з тексту. Додано рядків: {lines.Length}");
        }
    }
}