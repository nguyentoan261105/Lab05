using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUS
{
    public class MajorService
    {
        public static object GetAllByFaculty(int facultyID)
        {
            throw new NotImplementedException();
        }

        public List<Major> GetAllBYFaculty(int facultyID)
        {
            StudentcontextDB context = new StudentcontextDB();
            return context.Major.ToList();
        }

        public object GetByFacultyId(int facultyId)
        {
            throw new NotImplementedException();
        }
    }
}
