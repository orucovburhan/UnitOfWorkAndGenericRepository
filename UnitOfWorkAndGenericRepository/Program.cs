using UnitOfWorkAndGenericRepository.Context;
using UnitOfWorkAndGenericRepository.Models;

class Program
{
    static void Main(string[] args)
    {
        using (var uow = new UnitOfWork(new SchoolDbContext()))
        {
            uow.Teachers.Insert(new Teacher { Name = "John" });
            uow.Groups.Insert(new Group { Name = "Backend Developers" });
            uow.Students.Insert(new Student { Name = "Alice" });

            // hamisi birden save olunur
            uow.Save();
        }

    }
}