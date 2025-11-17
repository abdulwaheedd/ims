using IMS.Models;

namespace IMS.Interfaces
{
    public interface IProduct
    {
        List<Product> GetItems(); //read all
        Product GetItem(int id); // read particular item
        bool Create(Product product);
        bool Edit(Product product);
        bool Delete(Product product);
        string getErrors();
    }
}
