namespace MVC_Core_CollectionCRUD_Repo.Models
{
    public class EmployRepository :IEmployRepository
    {
        private static List<Employ> _employs = new List<Employ>()
        {
            new Employ { Id = 1, Name = "Ram", Salary = 50000 },
            new Employ { Id = 2, Name = "Krish", Salary = 60000 }
        };

        public IEnumerable<Employ> GetAll() => _employs;

        public Employ GetById(int id) => _employs.FirstOrDefault(e => e.Id == id);

        public void Add(Employ employ)
        {
            employ.Id = _employs.Max(e => e.Id) + 1;
            _employs.Add(employ);
        }

        public void Update(Employ employ)
        {
            var existing = GetById(employ.Id);
            if (existing != null)
            {
                existing.Name = employ.Name;
                existing.Salary = employ.Salary;
            }
        }

        public void Delete(int id)
        {
            var employ = GetById(id);
            if (employ != null)
                _employs.Remove(employ);
        }
    }
}
