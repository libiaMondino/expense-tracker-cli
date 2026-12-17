using System;
using System.Collections.Generic;
using System.Text;

namespace ExpenseTracker.Models
{
    public class UpdatedExpenseDto
    {
        public int Id { get; set; }
        public string? Description { get; private set; } = string.Empty;
        public decimal? Amount { get; private set; }
        public DateTime Date { get; set; } = DateTime.Now;
        //public int CategoryId { get; set; } 
    }
}
