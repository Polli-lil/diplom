using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class CreatureDirectory
    {
        public int? Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public int? DirectoryCreatureTypeId { get; set; }
        public string? Text { get; set; }
        public string? Img { get; set; }
        public string? Object3D { get; set; }
    }
}
