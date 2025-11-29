using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using SimpleWebApi.Data;
using SimpleWebApi.Models;

namespace SimpleWebApi.Services
{
    public class StudentService : IStudentService
    {
        private readonly AppDbContext _context;

        public StudentService(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Student> GetAll()
        {
            return _context.Students.AsNoTracking().ToList();
        }

        public Student? GetById(int id)
        {
            return _context.Students.Find(id);
        }

        public Student Create(Student student)
        {
            _context.Students.Add(student);
            _context.SaveChanges();
            return student;
        }

        public bool Update(int id, Student updated)
        {
            var existing = _context.Students.Find(id);
            if (existing == null)
                return false;

            existing.Name = updated.Name;
            existing.Age = updated.Age;

            _context.SaveChanges();
            return true;
        }

        public bool PartialUpdate(int id, string? name, int? age)
        {
            var existing = _context.Students.Find(id);
            if (existing == null)
                return false;

            if (name != null)
                existing.Name = name;

            if (age.HasValue)
                existing.Age = age.Value;

            _context.SaveChanges();
            return true;
        }

        public bool Delete(int id)
        {
            var existing = _context.Students.Find(id);
            if (existing == null)
                return false;

            _context.Students.Remove(existing);
            _context.SaveChanges();
            return true;
        }
    }
}
