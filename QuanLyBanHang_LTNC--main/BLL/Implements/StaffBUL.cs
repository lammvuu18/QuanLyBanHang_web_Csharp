using System;
using System.Collections.Generic;
using System.Text;
using BLL.Interfaces;
using DAL.Entities;
using DAL.Interfaces;
using DAL.Implements;

namespace BLL.Implements
{
    public class StaffBUL : IStaffBUL
    {
        private readonly IStaff _staffDAL;
        public StaffBUL(IStaff staffDAL)
        {
            _staffDAL = staffDAL;
        }

        public List<Staff> GetAllStaffs()
        {
            return _staffDAL.GetAllStaffs();
        }

        public Staff GetStaffById(int staffId)
        {
            return _staffDAL.GetStaffById(staffId);
        }
        public void Insert(Staff staff)
        {
            if (string.IsNullOrWhiteSpace(staff.FullName))
                throw new Exception("Tên nhân viên không được để trống");
            _staffDAL.Insert(staff);
        }
        public void Update(Staff staff)
        {
            if (staff.StaffId <= 0)
                throw new Exception("Nhân viên không hợp lệ");

            if (string.IsNullOrWhiteSpace(staff.FullName))
                throw new Exception("Tên nhân viên không được để trống");

            if (_staffDAL.HasInvoice(staff.StaffId))
                throw new Exception("Nhân viên đã có hóa đơn, không thể sửa/cập nhật");

            _staffDAL.Update(staff);
        }
        public void Delete(int staffId)
        {
            if (staffId <= 0)
                throw new Exception("Mã nhân viên không hợp lệ");
            _staffDAL.Delete(staffId);
        }
        List<Staff> IStaffBUL.Search(string keyword)
        {
            return _staffDAL.Search(keyword);
        }


    }
}
