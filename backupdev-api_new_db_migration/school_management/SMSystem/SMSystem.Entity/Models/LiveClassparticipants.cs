using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    public class LiveClassparticipants
    {
        [Key]
        public int liveclassparticipantsId { get; set; }
        public int liveclassteacherId { get; set; }
        public int studentid { get; set; }
        public LiveClassTeacher LiveClassTeacher { get; set; }
        public Student Student { get; set; }
    }
}
