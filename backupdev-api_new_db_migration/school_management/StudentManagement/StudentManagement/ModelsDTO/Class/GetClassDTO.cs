using StudentManagement.Models;
using System.ComponentModel.DataAnnotations;

namespace StudentManagement.ModelsDTO.Class
{
    public class GetClassDTO
    {
       
        public int Id { get; set; }
        [Required]
        public string Title { get; set; } = null!;

        public ICollection<Division> Divisions { get; set; } = new List<Division>();
    }
}
