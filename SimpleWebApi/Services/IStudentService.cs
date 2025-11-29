using System.Collections.Generic;
using SimpleWebApi.Models;

namespace SimpleWebApi.Services
{
    public interface IStudentService
    {
        IEnumerable<Student> GetAll();
        Student? GetById(int id);
        Student Create(Student student);
        bool Update(int id, Student student);
        bool PartialUpdate(int id, string? name, int? age);
        bool Delete(int id);
    }
}
