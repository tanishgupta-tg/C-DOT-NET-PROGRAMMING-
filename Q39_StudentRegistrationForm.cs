using System;
using System.Windows.Forms;

namespace LabPractical.OtherUnit;

public class StudentRegistrationForm : Form
{
    private readonly TextBox _nameBox = new() { Left = 150, Top = 20, Width = 200 };
    private readonly TextBox _rollNoBox = new() { Left = 150, Top = 60, Width = 200 };
    private readonly ComboBox _courseBox = new() { Left = 150, Top = 100, Width = 200 };
    private readonly DateTimePicker _dobPicker = new() { Left = 150, Top = 140, Width = 200 };
    private readonly Button _submitButton = new() { Text = "Register", Left = 150, Top = 180, Width = 200 };

    public StudentRegistrationForm()
    {
        Text = "Student Registration";
        Width = 400;
        Height = 280;

        _courseBox.Items.AddRange(new object[] { "C#", "Python", "Databases" });

        _submitButton.Click += (_, _) =>
        {
            MessageBox.Show(
                $"Student: {_nameBox.Text}\nRoll No: {_rollNoBox.Text}\nCourse: {_courseBox.Text}\nDOB: {_dobPicker.Value:d}",
                "Registration Saved",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        };

        Controls.AddRange(new Control[]
        {
            new Label { Text = "Name:", Left = 20, Top = 20, Width = 120 },
            _nameBox,
            new Label { Text = "Roll No:", Left = 20, Top = 60, Width = 120 },
            _rollNoBox,
            new Label { Text = "Course:", Left = 20, Top = 100, Width = 120 },
            _courseBox,
            new Label { Text = "Date of Birth:", Left = 20, Top = 140, Width = 120 },
            _dobPicker,
            _submitButton
        });
    }

    [STAThread]
    public static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new StudentRegistrationForm());
    }
}

