using System;
using System.Collections.Generic;
using System.Text;
using ExpenseTracker.Models;
namespace ExpenseTracker.Services.Interfaces
{
    public interface IExpenseServices
    {
        void AddExpense(Expense expense);
        void UpdateExpense(Expense updatedExpense); 
        void RemoveExpense(int id);
        List<Expense> ListExpenses();
        // List<Expense> ListExpensesByCategory(string category);
        decimal SummarizeExpenses(int? month);

    }
}
