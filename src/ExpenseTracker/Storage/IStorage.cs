using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;
using ExpenseTracker.Models;
namespace ExpenseTracker.Storage
{
    public interface IStorage<T> where T : class
    {
        public void SaveJson(List<T> listItems);
        public List<T> LoadJson();
    }
}
