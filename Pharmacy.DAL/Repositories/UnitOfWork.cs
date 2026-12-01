using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Pharmacy.BLL.Interfaces;
using Pharmacy.DAL.Context;

namespace Pharmacy.DAL.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly PharmacyDbContext _context;

        public UnitOfWork(PharmacyDbContext context)
        {
            _context = context;
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
