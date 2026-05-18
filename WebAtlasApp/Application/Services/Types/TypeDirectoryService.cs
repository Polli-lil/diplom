using Domain.Interfaces;
using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.Types
{
    public class TypeDirectoryService : ITypeDirectoryService
    {
        private readonly ITypeRepository _repository;

        public TypeDirectoryService(ITypeRepository repository)
        {
            _repository = repository;
        }

        public Task<List<TypeDirectory>> GetAllAsync(CancellationToken cancellationToken)
        {
            return _repository.GetAllAsync(cancellationToken);
        }
    }
}
