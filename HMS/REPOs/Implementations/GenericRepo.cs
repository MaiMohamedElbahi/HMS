using HMS.Models;
using HMS.REPOs.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HMS.REPOs.Implementations
{
    public class GenericRepo<T> : IGenericRepo<T> where T : class
    {
        private readonly AppDbContext _context;

        public GenericRepo(AppDbContext context)
        {
            _context = context;
        }

        public async Task Add(T entity)
        {
           await  _context.Set<T>().AddAsync(entity);
           await _context.SaveChangesAsync();
        }

        public async  Task Delete(T entity)
        {
             _context.Set<T>().Remove(entity);
           await _context.SaveChangesAsync();
        }

        public async Task<List<T>> GetAll()
        {
            return await _context.Set<T>().ToListAsync();
        }

        public async Task<T> GetById(int id)
        {
            return await _context.Set<T>().FindAsync(id);
        }

        public async Task Update(T entity)
        {
            _context.Set<T>().Update(entity);
           await _context.SaveChangesAsync();
        }

    }
}
