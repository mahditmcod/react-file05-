using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

using StudentManagement.Models;
using StudentManagement.Services;
using System.Collections.ObjectModel;
using System.Windows;
using students;

namespace StudentManagement
{
    public partial class MainWindow : Window
    {
        private ObservableCollection<Student> Students { get; set; }
          
        private readonly ApiService apiService;

        public MainWindow()
        {
            InitializeComponent();
            Students = new ObservableCollection<Student>();
            Students.Add(new Student { Name = "psr", Age = 15,Id = 1});
            
            StudentsGrid.ItemsSource = Students;
            // btnAdd_Click.Click += btnAdd_Click_Click;
            apiService = new ApiService();
        }

        private async void btnLoad_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                btnLoad.IsEnabled = false;
                btnLoad.Content = "Loading...";
        
                var data = await apiService.GetStudentsAsync();
        
                Students.Clear();
        
                foreach (var student in data)
                {
                    Students.Add(student);
                }
            }
            catch
            {
                MessageBox.Show("Error Loading Data");
            }
            finally
            {
                btnLoad.IsEnabled = true;
                btnLoad.Content = "Load From API";
            }
        }

        private async void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (txtName.Text !=string.Empty)
            {
                if (txtAge.Text != string.Empty)
                {
                    int age = int.Parse(txtAge.Text);
                    string name = txtName.Text;
                    Students.Add(new Student { Name = name, Age = age, Id = Students.Count + 1});
                }
            }
            Student student = new Student
            {
               
                Name = txtName.Text,
                Age = int.Parse(txtAge.Text),
            };

            Students.Add(student);

            await apiService.AddStudentAsync(student);

            txtName.Clear();
            txtAge.Clear();
        
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (StudentsGrid.SelectedItem is Student selected)
            {
                Students.Remove(selected);
            }
            else
            {
                MessageBox.Show("Select a Student");
            }
        }
    }
}

