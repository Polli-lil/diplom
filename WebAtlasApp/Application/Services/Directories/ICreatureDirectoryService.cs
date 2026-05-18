using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.Directories
{
    public interface ICreatureDirectoryService
    {
        public Task<List<CreatureDirectory>> GetAllAsync(int typeId, CancellationToken cancellationToken);
    }
}
