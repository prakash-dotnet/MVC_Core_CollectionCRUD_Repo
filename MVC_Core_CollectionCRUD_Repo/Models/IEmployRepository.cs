namespace MVC_Core_CollectionCRUD_Repo.Models
{
    public interface IEmployRepository
    {
        IEnumerable<Employ> GetAll();
        Employ GetById(int id);
        void Add(Employ employ);
        void Update(Employ employ);
        void Delete(int id);
    }
}
