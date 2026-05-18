using Domain.Interfaces;
using Domain.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class TypeRepository : ITypeRepository
    {
        private readonly DatabaseContext _context;

        public TypeRepository(DatabaseContext context)
        {
            _context = context;
        }

        public Task<List<TypeDirectory>> GetAllAsync(CancellationToken cancellationToken)
        {
            return _context.TypeDirectories.ToListAsync(cancellationToken);
        }
    }
}
