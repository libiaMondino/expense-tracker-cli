using ExpenseTracker.Models;
using ExpenseTracker.Services.Interfaces;
using ExpenseTracker.Storage;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExpenseTracker.Services
{
    public class ExpenseService : IExpenseService
    {
        private readonly IStorage<Expense> _storage;
        public ExpenseService(IStorage<Expense> storage)
        {
            _storage = storage;
        }

        public void AddExpense(Expense exp)
        {
            if (exp == null) throw new ArgumentNullException(nameof(exp), "Expense details are required");
            if (string.IsNullOrWhiteSpace(exp.Description)) throw new ArgumentException("Description is required");
            if (exp.Amount <= 0) throw new ArgumentException("Amount must be larger than zero");

            var expenses = _storage.LoadJson();
            var newId = GenerateNextId(expenses);
            exp.Id = newId;
            expenses.Add(exp);
            _storage.SaveJson(expenses);

        }

        public void UpdateExpense(UpdatedExpenseDto updatedExpense)
        {
            if (updatedExpense == null) throw new ArgumentNullException(nameof(updatedExpense), "Expense details are required");
            
            var expenses = _storage.LoadJson();

            var oldExpense = expenses.FirstOrDefault(e => e.Id == updatedExpense.Id);
            if(oldExpense == null) throw new KeyNotFoundException($"Expense with Id {updatedExpense.Id} doesn't exist");

            string? description = updatedExpense.Description;
            decimal? amount = updatedExpense.Amount;

            if(description != null) oldExpense.ModifyDescription(description);
            if(amount.HasValue) oldExpense.ModifyAmount(amount.Value);
            oldExpense.Date = DateTime.Now;

            _storage.SaveJson(expenses);
           
        }

        public void RemoveExpense(int id)
        {
            if (id <= 0) throw new ArgumentException("Id must be larger than zero");
            var expenses = _storage.LoadJson();
            int removedExp = expenses.RemoveAll( e => e.Id == id);
            if (removedExp == 0) throw new KeyNotFoundException($"Expense with Id {id} doesn't exist");
            _storage.SaveJson(expenses);
            
        }

        public List<Expense> ListExpenses()
        {
            var expenses = _storage.LoadJson();
            return expenses;
        }

        //public List<Expense> ListExpensesByCategory(string category);

        public decimal SummarizeExpenses(int? month)
        {
            List<Expense> expenses = [];
            decimal totalAmount = 0;

            if (month.HasValue)
            {
                if (month.Value > 12 || month.Value < 1) throw new ArgumentOutOfRangeException(nameof(month),"Month must be between 1 and 12");
                expenses = _storage.LoadJson();

                totalAmount = expenses
                    .Where(e => e.Date.Year == DateTime.Now.Year && 
                                e.Date.Month == month )
                    .Sum(e => e.Amount);
                
            }
            else
            {
                expenses = _storage.LoadJson();
                totalAmount = expenses.Sum(e => e.Amount);
            }
            
            return totalAmount;
        }

        private int GenerateNextId(List<Expense> expenses)
        {
            var id = 1;
            if (expenses.Count == 0) return id;
            id = expenses.Max(c => c.Id) + 1;
            return id;
            // Another option: return categories.Select(c => c.Id).DefaultIfEmpty(0).Max() + 1;
        }
        
        
    }
}
