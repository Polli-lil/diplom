using Domain.Interfaces;
using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.Directories
{
    public class CreatureDirectoryService : ICreatureDirectoryService
    {
        private readonly ICreatureDirectoryRepository _repository;
        public CreatureDirectoryService(ICreatureDirectoryRepository repository)
        { 
            _repository = repository;
        }

        public Task<List<CreatureDirectory>> GetAllAsync(int typeId, CancellationToken cancellationToken)
        {
            return _repository.ReadAllByTypeIdAsync(typeId, cancellationToken);
        }
    }
}
