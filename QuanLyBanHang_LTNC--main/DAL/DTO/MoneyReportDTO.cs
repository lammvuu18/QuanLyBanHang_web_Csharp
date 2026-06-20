using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.DTO
{
    public class MoneyReportDTO 
    {
        public DateTime Date { get; set; }
        public decimal TotalIncome { get; set; } //tổng tiền bán đc 
    }
}
