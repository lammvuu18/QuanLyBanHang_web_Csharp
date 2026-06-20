using System;
using System.Collections.Generic;
using System.Text;
using DAL.Contexts;
using DAL.Entities;
using DAL.Interfaces;
using System.Linq;

namespace DAL.Implements
{
    public class StaffDAL : IStaff
    {
        private readonly AppDBContext _context;
        public StaffDAL()
        {
            _context = new AppDBContext();
        }

        public List<Staff> GetAllStaffs()
        {
            return _context.Staffs.ToList();
        }

        public Staff? GetStaffById(int staffId)
        {
            return _context.Staffs.Find(staffId);
        }
        public void Insert(Staff staff)
        {
            _context.Staffs.Add(staff);
            _context.SaveChanges();
        }
        public void Update(Staff staff)
        {
            var existingStaff = _context.Staffs.Find(staff.StaffId);
            if (existingStaff != null)
            {
                existingStaff.FullName = staff.FullName;
                existingStaff.Phone = staff.Phone;
                existingStaff.Email = staff.Email;
                _context.SaveChanges();
            }
        }
        public void Delete(int staffId)
        {
            var staff = _context.Staffs.Find(staffId);
            if (staff != null)
            {
                _context.Staffs.Remove(staff);
                _context.SaveChanges();
            }
        }

        public List<Staff> Search(string keyword)
        {
            if (string.IsNullOrEmpty(keyword))
            {
                return GetAllStaffs();
            }

            keyword = keyword.Trim();

            return _context.Staffs
                .Where(s => 
                s.FullName.Contains(keyword) || 
                s.Email != null && s.Email.Contains(keyword) ||
                s.Phone != null && s.Phone.Contains(keyword))
                .ToList();
        }

        public bool HasInvoice(int staffId) //check xem nhân viên có hóa đơn liên quan ko
        {
            return _context.Invoices.Any(i => i.StaffId == staffId);
        }


    }
}
