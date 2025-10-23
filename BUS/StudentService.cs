using DAL.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity.Migrations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUS
{
    public class StudentService
    {
        private readonly StudentcontextDB context = new StudentcontextDB();
        public List<Student> GetAll()
        {
            StudentcontextDB context = new StudentcontextDB();
            return context.Student.ToList();
        }

        public List<Student> GetAllHasNoMajor()
        {
            StudentcontextDB context = new StudentcontextDB();
            return context.Student.Where(p => p.MajorID == null).ToList();
        }

        public List<Student> GetAllHasNoMajor(int facultyID)
        {
            StudentcontextDB context = new StudentcontextDB();
            return context.Student.Where(p => p.MajorID == null && p.FacultyID == facultyID).ToList();
        }

        public Student FindById(string studentId)
        {
            StudentcontextDB context = new StudentcontextDB();
            return context.Student.FirstOrDefault(p => p.StudentID == studentId);
        }

        public void RegisterMajor(string studentId, int majorId)
        {
            StudentcontextDB context = new StudentcontextDB();
            var s = context.Student.FirstOrDefault(st => st.StudentID == studentId);
            if (s != null)
            {
                s.MajorID = majorId;
                context.SaveChanges();
            }
        }

        public void InsertUpdate(Student s)
        {
            StudentcontextDB context = new StudentcontextDB();
            context.Student.AddOrUpdate(s);
            context.SaveChanges();
        }

        public void Delete(string studentId)
        {
            StudentcontextDB context = new StudentcontextDB();
            var student = context.Student.FirstOrDefault(s => s.StudentID == studentId);
            if (student != null)
            {
                context.Student.Remove(student);
                context.SaveChanges();
            }
        }

        public object GetById(string studentID)
        {
            throw new NotImplementedException();
        }

        public List<Student> GetEligibleForMajorRegistration(double minScore)
        {
            return context.Student
                          //.Include(s => s.Faculty)
                          .Where(s => s.AverageScore >= minScore && s.MajorID == null)
                          .ToList();
        }

        // 7. Cập nhật MajorID cho sinh viên đã chọn (Xử lý nút Register)
        public bool UpdateMajor(string studentId, int majorId)
        {
            var student = context.Student.FirstOrDefault(s => s.StudentID == studentId);
            if (student != null)
            {
                student.MajorID = majorId;
                context.SaveChanges();
                return true;
            }
            return false;
        }
    }
}
