using Microsoft.EntityFrameworkCore;
using UnitOfWorkAndGenericRepository.Models;

public class UnitOfWork : IDisposable
{
    private readonly DbContext _context;

    public GenericRepository<Teacher> Teachers { get; }
    public GenericRepository<Group> Groups { get; }
    public GenericRepository<Student> Students { get; }

    public UnitOfWork(DbContext context)
    {
        _context = context;
        Teachers = new GenericRepository<Teacher>(_context);
        Groups = new GenericRepository<Group>(_context);
        Students = new GenericRepository<Student>(_context);
    }

    public void Save()
    {
        _context.SaveChanges();
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}