using System;
using System.Collections.Generic;
using System.Text;
using BLL.Interfaces;
using DAL.Entities;
using DAL.Interfaces;
using DAL.Implements;

namespace BLL.Implements
{
    public class CustomerBUL : ICustomerBUL
    {
        private readonly ICustomer _customerDAL;

        public CustomerBUL(ICustomer customerDAL)
        {
            _customerDAL = customerDAL;
        }

        public List<Customer> GetAllCustomers()
        {
            return _customerDAL.GetAllCustomers();
        }

        public Customer GetCustomerById(int customerId)
        {
            return _customerDAL.GetCustomerById(customerId);
        }

        public void Insert(Customer customer)
        {
            if (string.IsNullOrWhiteSpace(customer.FullName))
                throw new Exception("Tên khách hàng không được để trống");

            if (string.IsNullOrWhiteSpace(customer.Phone))
                throw new Exception("Số điện thoại không được để trống");

            _customerDAL.Insert(customer);
        }

        public void Update(Customer customer)
        {
            if (customer.CustomerId <= 0)
                throw new Exception("Khách hàng không hợp lệ");

            if (string.IsNullOrWhiteSpace(customer.FullName))
                throw new Exception("Tên khách hàng không được để trống");

            _customerDAL.Update(customer);
        }

        public void Delete(int customerId)
        {
            if (customerId <= 0)
                throw new Exception("Mã khách hàng không hợp lệ");

            _customerDAL.Delete(customerId);
        }

        public List<Customer> Search(string keyword)
        {
            return _customerDAL.Search(keyword);
        }


    }
}
