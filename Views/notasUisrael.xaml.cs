using lgavidiaT2.Models;
using System.Collections.Generic;

namespace lgavidiaT2.Views
{
    public partial class notasUisrael : ContentPage
    {
        private List<Student> students = new List<Student>();

        public notasUisrael()
        {
            InitializeComponent();
            InitializeStudents();
            InitializeDatePicker();
        }

        private void InitializeStudents()
        {
            // Crear 5 estudiantes de ejemplo
            students = new List<Student>
            {
                new Student { Name = "Juan Pérez" },
                new Student { Name = "María García" },
                new Student { Name = "Carlos López" },
                new Student { Name = "Ana Martínez" },
                new Student { Name = "Pedro Rodríguez" }
            };

            studentPicker.ItemsSource = students;
        }

        private void InitializeDatePicker()
        {
            fechaDatePicker.Date = DateTime.Now;
            fechaDatePicker.MaximumDate = DateTime.Now;
        }

        private void OnTextChanged(object sender, TextChangedEventArgs e)
        {
            CalculatePartialGrades();
        }

        private void OnDateSelected(object sender, DateChangedEventArgs e)
        {
            CalculateFinalGrade();
        }

        private void CalculatePartialGrades()
        {
            // Calcular nota parcial 1 - CORREGIDO
            if (double.TryParse(seguimiento1Entry.Text, out double seg1) &&
                double.TryParse(examen1Entry.Text, out double exam1))
            {
                if (IsValidGrade(seg1) && IsValidGrade(exam1))
                {
                    var student = new Student
                    {
                        Seguimiento1 = seg1,  // CORREGIDO: "Seguimientol" → "Seguimiento1"
                        Examen1 = exam1       // CORREGIDO: "Examenl" → "Examen1"
                    };
                    notaParcial1Label.Text = $"Nota Parcial 1: {student.NotaParcial1:F2}";
                }
            }

            // Calcular nota parcial 2 - CORREGIDO
            if (double.TryParse(seguimiento2Entry.Text, out double seg2) &&
                double.TryParse(examen2Entry.Text, out double exam2))
            {
                if (IsValidGrade(seg2) && IsValidGrade(exam2))
                {
                    var student = new Student
                    {
                        Seguimiento2 = seg2,
                        Examen2 = exam2
                    };
                    notaParcial2Label.Text = $"Nota Parcial 2: {student.NotaParcial2:F2}";
                }
            }

            CalculateFinalGrade();
        }

        private void CalculateFinalGrade()
        {
            if (double.TryParse(seguimiento1Entry.Text, out double seg1) &&
                double.TryParse(examen1Entry.Text, out double exam1) &&
                double.TryParse(seguimiento2Entry.Text, out double seg2) &&
                double.TryParse(examen2Entry.Text, out double exam2))
            {
                if (IsValidGrade(seg1) && IsValidGrade(exam1) &&
                    IsValidGrade(seg2) && IsValidGrade(exam2))
                {
                    var student = new Student
                    {
                        Seguimiento1 = seg1,
                        Examen1 = exam1,
                        Seguimiento2 = seg2,
                        Examen2 = exam2,
                        Fecha = fechaDatePicker.Date
                    };

                    notaFinalLabel.Text = $"Nota Final: {student.NotaFinal:F2}";

                    // Asignar color según el estado
                    estadoLabel.Text = $"Estado: {student.Estado}";
                    estadoLabel.TextColor = student.Estado switch
                    {
                        "APROBADO" => Colors.Green,
                        "COMPLEMENTARIO" => Colors.Orange,
                        "REPROBADO" => Colors.Red,
                        _ => Colors.Gray
                    };
                }
            }
        }

        private bool IsValidGrade(double grade)
        {
            return grade >= 0.1 && grade <= 10;
        }

        private async void OnCalculateClicked(object sender, EventArgs e)
        {
            // Validar que se haya seleccionado un estudiante
            if (studentPicker.SelectedItem == null)
            {
                await DisplayAlert("Error", "Por favor seleccione un estudiante", "OK");
                return;
            }

            // Validar que todas las notas estén ingresadas y sean válidas
            if (!double.TryParse(seguimiento1Entry.Text, out double seg1) ||
                !double.TryParse(examen1Entry.Text, out double exam1) ||
                !double.TryParse(seguimiento2Entry.Text, out double seg2) ||
                !double.TryParse(examen2Entry.Text, out double exam2))
            {
                await DisplayAlert("Error", "Por favor ingrese todas las notas válidas", "OK");
                return;
            }

            // Validar rangos de las notas
            if (!IsValidGrade(seg1) || !IsValidGrade(exam1) ||
                !IsValidGrade(seg2) || !IsValidGrade(exam2))
            {
                await DisplayAlert("Error", "Las notas deben estar entre 0.1 y 10", "OK");
                return;
            }

            var selectedStudent = (Student)studentPicker.SelectedItem;
            var student = new Student
            {
                Name = selectedStudent.Name,
                Seguimiento1 = seg1,
                Examen1 = exam1,
                Seguimiento2 = seg2,
                Examen2 = exam2,
                Fecha = fechaDatePicker.Date
            };

            // Mostrar resultados en DisplayAlert
            string resultado = $"SISTEMA DE CALIFICACIONES UISRAEL\n\n" +
                              $"Nombre: {student.Name}\n" +
                              $"Fecha: {student.Fecha:dd/MM/yyyy}\n" +
                              $"Nota Parcial 1: {student.NotaParcial1:F2}\n" +
                              $"Nota Parcial 2: {student.NotaParcial2:F2}\n" +
                              $"Nota Final: {student.NotaFinal:F2}\n" +
                              $"Estado: {student.Estado}";

            await DisplayAlert("RESULTADOS ACADÉMICOS", resultado, "ACEPTAR");
        }
    }

    internal class Student
    {
        internal string Name;
        internal double Seguimiento1;
        internal double Examen1;
        internal double Seguimiento2;
        internal double Examen2;
        internal DateTime Fecha;
        internal object NotaFinal;
        internal object NotaParcial1;
        internal object NotaParcial2;
        internal object Estado;
    }
}