using Microsoft.EntityFrameworkCore;
using IMS.Data;
using IMS.Interfaces;
using IMS.Models;

namespace IMS.Repositories
{
    public class CurrencyRepo : ICurrency
    {
        private readonly ApplicationDbContext _context;
        private string _errors = "";

        public CurrencyRepo(ApplicationDbContext context) // will be passed by dependency injection.
        {
            _context = context;
        }
        public bool Create(Currency currency)
        {
            bool retVal = false;
            _errors = "";
            try
            {
                if (IsItemExists(currency.Name))
                    retVal = false;

                _context.Currencies.Add(currency);
                _context.SaveChanges();
                retVal = true;
            }
            catch (Exception ex)
            {
                _errors = "Create Faild - Sql Exception Occured , Error Info : " + ex.Message;

            }
            return retVal;
        }

        public bool Delete(Currency currency)
        {
            bool retVal = false;
            _errors = "";
            try
            {
                _context.Currencies.Attach(currency);
                _context.Entry(currency).State = EntityState.Deleted;
                _context.SaveChanges();
                retVal = true;
            }
            catch (Exception ex)
            {
                if(ex.InnerException !=null)
                _errors = "Delete Faild - Sql Exception Occured , Error Info : " + ex.InnerException.Message;
                else
                _errors = "Delete Faild - Sql Exception Occured , Error Info : " + ex.Message;

            }
            return retVal;
        }

        public bool Edit(Currency currency)
        {
            bool retVal = false;
            _errors = "";
            try
            {
                if (IsItemExists(currency.Name,currency.Id))
                    retVal = false;
                _context.Currencies.Attach(currency);
                _context.Entry(currency).State = EntityState.Modified;
                _context.SaveChanges();
                retVal = true;
            }
            catch (Exception ex)
            {
                _errors = "Update Faild - Sql Exception Occured , Error Info : " + ex.Message;

            }
            return retVal;
        }

        public string getErrors()
        {
            return _errors;
        }
        private List<Currency> DoSort(List<Currency> items, string SortProperty, SortOrder sortOrder)
        {
            if (SortProperty.ToLower() == "name")
            {
                if (sortOrder == SortOrder.Ascending)
                    items = items.OrderBy(n => n.Name).ToList();
                else
                    items = items.OrderByDescending(n => n.Name).ToList();
            }

            return items;
        }

        public Currency GetItem(int id)
        {
            Currency item = _context.Currencies.Where(c => c.Id == id).FirstOrDefault();
            return item;
        }

        public PaginatedList<Currency> GetItems(string SortProperty, SortOrder sortOrder, string SearchText = "", int pageIndex = 1, int pageSize = 5)
        {
            List<Currency> items;

            if (SearchText != "" && SearchText != null)
            {
                items = _context.Currencies.Where(n => n.Name.Contains(SearchText))
                    .ToList();
            }
            else
                items = _context.Currencies.ToList();

            items = DoSort(items, SortProperty, sortOrder);

            PaginatedList<Currency> retItems = new PaginatedList<Currency>(items, pageIndex, pageSize);

            return retItems;
        }

        public bool IsItemExists(string name)
        {
            int ct = _context.Currencies.Where(n => n.Name.ToLower() == name.ToLower()).Count();
            if (ct > 0)
            {
                _errors = "Name " + name + " Exist Already";
                return true;
            }
            else
                return false;
        }

        public bool IsItemExists(string name, int Id)
        {
            int ct = _context.Currencies.Where(n => n.Name.ToLower() == name.ToLower() && n.Id != Id).Count();
            if (ct > 0)
                return true;
            else
                return false;
        }
    }
}
