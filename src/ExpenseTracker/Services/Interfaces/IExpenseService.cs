using System;
using System.Collections.Generic;
using System.Text;
using ExpenseTracker.Models;
namespace ExpenseTracker.Services.Interfaces
{
    public interface IExpenseService
    {
        void AddExpense(Expense expense);
        void UpdateExpense(UpdatedExpenseDto updatedExpense); 
        void RemoveExpense(int id);
        List<Expense> ListExpenses();
        // List<Expense> ListExpensesByCategory(string category);
        decimal SummarizeExpenses(int? month);

    }
}
