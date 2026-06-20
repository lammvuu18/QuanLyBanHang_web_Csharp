using System;
using System.Collections.Generic;
using System.Text;
using DAL.Entities;

namespace BLL.Interfaces
{
    public interface ICustomerBUL
    {
        List<Customer> GetAllCustomers();
        Customer GetCustomerById(int customerId);
        void Insert(Customer customer);
        void Update(Customer customer);
        void Delete(int customerId);
        List<Customer> Search(string keyword);

    }
}
