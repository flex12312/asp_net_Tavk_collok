using System.ComponentModel.DataAnnotations;


namespace asp_net_Tavk_collok.Models
{
    public class Project
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Название обязательно")]
        [StringLength(15, MinimumLength = 1, ErrorMessage = "Название не длиннее 15 символов")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Автор обязателен")]
        public string Author { get; set; }

        public string Description { get; set; }

        [Range(1, 11, ErrorMessage = "Класс должен быть от 1 до 11")]
        public int ClassLevel { get; set; }

        public int VotesComplex { get; set; }
        public int VotesFun { get; set; }
        public int VotesBeautiful { get; set; }
    }
}