using IMS.Data;
using IMS.Interfaces;
using IMS.Models;
using Microsoft.EntityFrameworkCore;

namespace IMS.Repositories
{
    public class ProductRepo:IProduct
    {
        private readonly ApplicationDbContext _context;
        private string _errors = "";
        public string getErrors()
        {
            return _errors;
        }

        public ProductRepo(ApplicationDbContext context) // will be passed by dependency injection.
        {
            _context = context;
        }

        public bool Create(Product item)
        {
            bool retVal = false;
            _errors = "";
            try
            {
                _context.Products.Add(item);
                _context.SaveChanges();
                retVal = true;
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null)
                    _errors = "Create Faild - Sql Exception Occured , Error Info : " + ex.InnerException.Message;
                else
                    _errors = "Create Faild - Sql Exception Occured , Error Info : " + ex.Message;

            }
            return retVal;
        }

        public bool Delete(Product item)
        {
            bool retVal = false;
            _errors = "";
            try
            {
                _context.Products.Attach(item);
                _context.Entry(item).State = EntityState.Deleted;
                _context.SaveChanges();
                retVal = true;
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null)
                    _errors = "Delete Faild - Sql Exception Occured , Error Info : " + ex.InnerException.Message;
                else
                    _errors = "Delete Faild - Sql Exception Occured , Error Info : " + ex.Message;

            }
            return retVal;
        }

        public bool Edit(Product item)
        {
            bool retVal = false;
            _errors = "";
            try
            {
                _context.Products.Attach(item);
                _context.Entry(item).State = EntityState.Modified;
                _context.SaveChanges();
                retVal = true;
            }
            catch (Exception ex)
            {
                _errors = "Update Faild - Sql Exception Occured , Error Info : " + ex.Message;

            }
            return retVal;
        }

        public Product GetItem(int id)
        {
            Product item = _context.Products.Where(i => i.Id == id).FirstOrDefault();
            return item;
        }

        public List<Product> GetItems()
        {
            List<Product> items = _context.Products.ToList();
            return items;
        }
    }
}
