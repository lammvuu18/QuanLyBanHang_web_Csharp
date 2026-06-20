using System;
using System.Collections.Generic;
using System.Text;
using DAL.Entities;

namespace BLL.Interfaces
{
    public interface IStaffBUL
    {
        List<Staff> GetAllStaffs();
        Staff GetStaffById(int staffId);
        void Insert(Staff staff);
        void Update(Staff staff);
        void Delete(int staffId);
        List<Staff> Search(string keyword);

    }
}
