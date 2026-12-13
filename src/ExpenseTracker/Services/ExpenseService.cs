using ExpenseTracker.Models;
using ExpenseTracker.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExpenseTracker.Services
{
    public class ExpenseService : IExpenseServices
    {
        public void AddExpense(Expense expense)
        {
            throw new NotImplementedException();
        }
        public void UpdateExpense(Expense updatedExpense)
        {
            throw new NotImplementedException();
        }
        public void RemoveExpense(int id)
        {
            throw new NotImplementedException();
        }
        public List<Expense> ListExpenses()
        {
            throw new NotImplementedException();
        }
        //public List<Expense> ListExpensesByCategory(string category);
        public decimal SummarizeExpenses(int? month)
        {
            throw new NotImplementedException();
        }
    }
}
