using IMS.Models;

namespace IMS.Interfaces
{
    public interface ICurrency
    {
        PaginatedList<Currency> GetItems(string SortProperty, SortOrder sortOrder, string SearchText = "", int pageIndex = 1, int pageSize = 5); //read all
        Currency GetItem(int id); // read particular item

        bool Create(Currency currency);
        bool Edit(Currency currency);
        bool Delete(Currency currency);
        string getErrors();
        public bool IsItemExists(string name);
        public bool IsItemExists(string name, int Id);
    }
}
