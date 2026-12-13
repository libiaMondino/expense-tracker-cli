using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;
using ExpenseTracker.Models;
namespace ExpenseTracker.Storage
{
    public interface IStorage<T> where T : class
    {
        void SaveJson(List<T> listItems);
        List<T> LoadJson();
    }
}
