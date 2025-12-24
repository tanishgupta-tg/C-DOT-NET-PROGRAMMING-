using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace LabPractical.OtherUnit;

public class StudentDatabaseForm : Form
{
    private readonly List<Course> _courses = new();
    private readonly List<Student> _students = new();

    private readonly TextBox _courseIdBox = new() { Left = 20, Top = 20, Width = 100 };
    private readonly TextBox _courseNameBox = new() { Left = 140, Top = 20, Width = 150 };
    private readonly Button _addCourseButton = new() { Text = "Add Course", Left = 310, Top = 18, Width = 120 };

    private readonly TextBox _rollNoBox = new() { Left = 20, Top = 70, Width = 80 };
    private readonly TextBox _studentNameBox = new() { Left = 110, Top = 70, Width = 150 };
    private readonly TextBox _addressBox = new() { Left = 270, Top = 70, Width = 160 };
    private readonly TextBox _studentCourseIdBox = new() { Left = 440, Top = 70, Width = 60 };
    private readonly TextBox _admissionYearBox = new() { Left = 510, Top = 70, Width = 60 };
    private readonly Button _addStudentButton = new() { Text = "Add Student", Left = 580, Top = 68, Width = 110 };

    private readonly TextBox _filterCourseIdBox = new() { Left = 20, Top = 120, Width = 100 };
    private readonly Button _filterCourseButton = new() { Text = "By Course", Left = 130, Top = 118, Width = 100 };

    private readonly TextBox _filterYearBox = new() { Left = 240, Top = 120, Width = 100 };
    private readonly Button _filterYearButton = new() { Text = "By Year", Left = 350, Top = 118, Width = 100 };

    private readonly DataGridView _grid = new()
    {
        Left = 20,
        Top = 160,
        Width = 670,
        Height = 220,
        AutoGenerateColumns = true,
        ReadOnly = true
    };

    public StudentDatabaseForm()
    {
        Text = "Student Database";
        Width = 720;
        Height = 440;

        _addCourseButton.Click += (_, _) => AddCourse();
        _addStudentButton.Click += (_, _) => AddStudent();
        _filterCourseButton.Click += (_, _) => ShowStudents(FilterByCourse);
        _filterYearButton.Click += (_, _) => ShowStudents(FilterByYear);

        Controls.AddRange(new Control[]
        {
            new Label { Text = "Course ID", Left = 20, Top = 0 },
            _courseIdBox,
            new Label { Text = "Course Name", Left = 140, Top = 0 },
            _courseNameBox,
            _addCourseButton,
            new Label { Text = "Roll No", Left = 20, Top = 50 },
            _rollNoBox,
            new Label { Text = "Student Name", Left = 110, Top = 50 },
            _studentNameBox,
            new Label { Text = "Address", Left = 270, Top = 50 },
            _addressBox,
            new Label { Text = "Course ID", Left = 440, Top = 50 },
            _studentCourseIdBox,
            new Label { Text = "Year", Left = 510, Top = 50 },
            _admissionYearBox,
            _addStudentButton,
            new Label { Text = "Filter Course ID", Left = 20, Top = 100 },
            _filterCourseIdBox,
            _filterCourseButton,
            new Label { Text = "Filter Year", Left = 240, Top = 100 },
            _filterYearBox,
            _filterYearButton,
            _grid
        });

        ShowStudents(_ => _students);
    }

    private void AddCourse()
    {
        if (!int.TryParse(_courseIdBox.Text, out var id) || string.IsNullOrWhiteSpace(_courseNameBox.Text))
        {
            MessageBox.Show("Invalid course details.");
            return;
        }

        _courses.Add(new Course(id, _courseNameBox.Text));
        MessageBox.Show("Course added.");
    }

    private void AddStudent()
    {
        if (!int.TryParse(_rollNoBox.Text, out var roll)
            || string.IsNullOrWhiteSpace(_studentNameBox.Text)
            || string.IsNullOrWhiteSpace(_addressBox.Text)
            || !int.TryParse(_studentCourseIdBox.Text, out var courseId)
            || !int.TryParse(_admissionYearBox.Text, out var year))
        {
            MessageBox.Show("Invalid student details.");
            return;
        }

        _students.Add(new Student(roll, _studentNameBox.Text, _addressBox.Text, courseId, year));
        MessageBox.Show("Student added.");
        ShowStudents(_ => _students);
    }

    private IEnumerable<Student> FilterByCourse()
    {
        return int.TryParse(_filterCourseIdBox.Text, out var courseId)
            ? _students.Where(s => s.CourseId == courseId)
            : Array.Empty<Student>();
    }

    private IEnumerable<Student> FilterByYear()
    {
        return int.TryParse(_filterYearBox.Text, out var year)
            ? _students.Where(s => s.AdmissionYear == year)
            : Array.Empty<Student>();
    }

    private void ShowStudents(Func<IEnumerable<Student>> selector)
    {
        _grid.DataSource = new BindingSource { DataSource = selector().ToList() };
    }

    [STAThread]
    public static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new StudentDatabaseForm());
    }

    private record Course(int Id, string Name);
    private record Student(int RollNo, string Name, string Address, int CourseId, int AdmissionYear);
}

