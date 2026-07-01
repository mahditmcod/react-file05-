using StudentManagement.Models;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using StudentManagement.Models;
using students;

namespace StudentManagement.Services
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;

        public ApiService()
        {
            _httpClient = new HttpClient();
        }

        public async Task<List<Student>> GetStudentsAsync()
        {
            var response = await _httpClient.GetAsync(
                "https://jsonplaceholder.typicode.com/users");

            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();

            var users = JsonSerializer.Deserialize<List<JsonUser>>(json);

            var students = new List<Student>();

            foreach (var user in users)
            {
                students.Add(new Student
                {
                    Id = user.id,
                    Name = user.name,
                    Age = 15,
                   
                });
            }

            return students;
        }

        public async Task AddStudentAsync(Student student)
        {
            var json = JsonSerializer.Serialize(student);

            var content = new StringContent(
                json,
                Encoding.UTF8,
                "application/json");

            await _httpClient.PostAsync(
                "https://jsonplaceholder.typicode.com/posts",
                content);
        }

        private class JsonUser
        {
            public int id { get; set; }
            public string name { get; set; }
        }
    }
}