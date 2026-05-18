using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface ICreatureDirectoryRepository
    {
        Task AddAsync(CreatureDirectory directory, CancellationToken cancellationToken);
        Task<CreatureDirectory> ReadByIdAsync(int id, CancellationToken cancellationToken);
        Task<List<CreatureDirectory>> ReadAllByTypeIdAsync(int typeId, CancellationToken cancellationToken);
        Task EditAsync(CreatureDirectory directory, CancellationToken cancellationToken);
        Task DeleteAsync(int id);
    }
}
