using System;
using System.Collections.Generic;
using System.Text;
using DAL.Interfaces;
using DAL.Entities;
using DAL.Contexts;
using System.Linq;

namespace DAL.Implements
{
    public class CustomerDAL : ICustomer
    {
        private readonly AppDBContext _context;

        public CustomerDAL()
        {
            _context = new AppDBContext();
        }

        public List<Customer> GetAllCustomers()
        {
            return _context.Customers.ToList();
        }

        public Customer? GetCustomerById(int customerId) 
        {
            return _context.Customers.Find(customerId);
        }

        public void Insert(Customer customer)
        {
            _context.Customers.Add(customer);
            _context.SaveChanges();
        }

        public void Update(Customer customer)
        {
            var existing = _context.Customers.Find(customer.CustomerId);
            if (existing == null) return;

            existing.FullName = customer.FullName;
            existing.Phone = customer.Phone;
            existing.Address = customer.Address;
            existing.Email = customer.Email;

            _context.SaveChanges();
        }

        public void Delete(int customerId)
        {
            var customer = _context.Customers.Find(customerId);
            if (customer == null) return;

            _context.Customers.Remove(customer);
            _context.SaveChanges();
        }

        public List<Customer> Search(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return GetAllCustomers();

            keyword = keyword.Trim();

            return _context.Customers
                .Where(c =>
                    c.FullName.Contains(keyword) ||
                    (c.Phone != null && c.Phone.Contains(keyword)) || 
                    (c.Email != null && c.Email.Contains(keyword))
                )
                .ToList();
        }


    }
}
