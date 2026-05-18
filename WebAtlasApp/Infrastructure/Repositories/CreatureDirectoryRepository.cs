using Domain.Interfaces;
using Domain.Models;
using Npgsql.Internal.Postgres;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class CreatureDirectoryRepository : ICreatureDirectoryRepository
    {
        private readonly DatabaseContext _context;

        public CreatureDirectoryRepository(DatabaseContext context)
        {
            _context = context;
        }

        public async Task AddAsync(CreatureDirectory directory, CancellationToken cancellationToken)
        {
            await _context.AddAsync(directory, cancellationToken);
            await _context.SaveChangesAsync();
        }

        public Task EditAsync(CreatureDirectory directory, CancellationToken cancellationToken)
        {
            _context.Update(directory);
            return Task.CompletedTask;
        }

        public Task<List<CreatureDirectory>> ReadAllByTypeIdAsync(int typeId, CancellationToken cancellationToken)
        {
            return _context.CreatureDirectories
                .Where(cd => cd.DirectoryCreatureTypeId == typeId)
                .ToListAsync(cancellationToken);
        }

        public Task<CreatureDirectory> ReadByIdAsync(int id, CancellationToken cancellationToken)
        {
            return _context.CreatureDirectories
                 .Where(cd => cd.Id == id)
                 .FirstOrDefaultAsync(cancellationToken);
        }

        public Task DeleteAsync(int id)
        {
            _context.Remove(id);
            return Task.CompletedTask;
        }
    }
}
