using System;
using System.Collections.Generic;
using System.Text;
using DAL.Entities;

namespace DAL.Interfaces
{
    public interface IStaff
    {
        List<Staff> GetAllStaffs();
        Staff GetStaffById(int staffId);
        void Insert(Staff staff);
        void Update(Staff staff);
        bool HasInvoice(int staffId);
        void Delete(int staffId);
        List<Staff> Search(string keyword);

    }
}
