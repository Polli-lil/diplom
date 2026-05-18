namespace WebAtlasApp.Controllers.CreatureDirectories.Models
{
    public class CreatureDirectoryDTO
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
