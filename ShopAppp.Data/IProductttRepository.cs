using System.Collections.Generic;

namespace ShopApppp.Data
{
    public interface IProductttRepository
    {
        List<Producttt> GetAll();
        void Add(Producttt p);
        void Update(Producttt p);
        void Delete(int id);
        List<Categoryyy> GetCategories();
    }
}