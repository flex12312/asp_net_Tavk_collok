using System.ComponentModel.DataAnnotations;

namespace asp_net_Tavk_collok.ViewModels
{
    public class ProjectListViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Название проекта")]
        public string Name { get; set; }

        [Display(Name = "Автор")]
        public string Author { get; set; }

        [Display(Name = "Класс")]
        public int ClassLevel { get; set; }

        [Display(Name = "Описание")]
        public string Description { get; set; }

        public int VotesComplex { get; set; }
        public int VotesFun { get; set; }
        public int VotesBeautiful { get; set; }
    }
}