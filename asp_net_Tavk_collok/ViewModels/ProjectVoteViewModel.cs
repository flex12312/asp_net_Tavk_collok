using System.ComponentModel.DataAnnotations;

namespace asp_net_Tavk_collok.ViewModels
{
    public class ProjectVoteViewModel
    {
        [Required]
        public int Id { get; set; }

        [Required]
        public string Type { get; set; } 
    }
}