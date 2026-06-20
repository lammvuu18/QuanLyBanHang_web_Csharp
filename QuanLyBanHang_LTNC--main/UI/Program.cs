using UI;
using DAL.Interfaces;
using DAL.Implements;
using BLL.Interfaces;
using BLL.Implements;

namespace QLBanHang_BTL
{
    static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            ICategory categoryDAl = new CategoryDAL();
            IProduct productDAL = new ProductDAL();
            ICustomer customerDAL = new CustomerDAL();
            IInvoice invoiceDAL = new InvoiceDAL();
            IStaff staffDAL = new StaffDAL();

            ICategoryBUL categoryBUL = new CategoryBUL(categoryDAl); //tiêm DAL 
            IProductBUL productBUL = new ProductBUL(productDAL);
            ICustomerBUL customerBUL = new CustomerBUL(customerDAL);
            IStaffBUL staffBUL = new StaffBUL(staffDAL);
            IInvoiceBUL invoiceBUL = new InvoiceBUL(invoiceDAL, customerDAL, staffDAL);

            Application.Run(new frmMain(categoryBUL, productBUL, customerBUL, invoiceBUL, staffBUL));
        }
    }
}