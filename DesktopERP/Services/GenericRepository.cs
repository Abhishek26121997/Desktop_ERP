using DesktopERP.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesktopERP.Services
{
    public  class GenericRepository<T> where T : class
    {
        private readonly DesktopErpContext _context;
        private DbSet<T> _table;

        public GenericRepository(DesktopErpContext context)
        {
            _context = context;
            _table = _context.Set<T>();
        }

        public List<T> GetAll()
        {
            return _table.ToList();
        }

        public T GetById(object id)
        {
            return _table.Find(id);
        }

        public void Insert(T obj)
        {
            _table.Add(obj);
            _context.SaveChanges();
        }

        public void Update(T obj)
        {
            _table.Update(obj);
            _context.SaveChanges();
        }

        // NO HARD DELETE (ERP RULE)
        public void SoftDelete(T obj)
        {
            _table.Update(obj);
            _context.SaveChanges();
        }

    }
}
