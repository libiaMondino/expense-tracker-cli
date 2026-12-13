using System;
using System.Collections.Generic;
using System.Text;

namespace ExpenseTracker.Services.Interfaces
{
    public interface ICategoryService
    {
        void AddCategory(string categoryName);
    }
}
