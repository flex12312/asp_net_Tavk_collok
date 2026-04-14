using System.ComponentModel.DataAnnotations;

namespace asp_net_Tavk_collok.ViewModels
{
    public class ProjectEditViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Название обязательно")]
        [StringLength(15, MinimumLength = 1, ErrorMessage = "Название не длиннее 15 символов")]
        [Display(Name = "Название проекта")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Автор обязателен")]
        [Display(Name = "Автор")]
        public string Author { get; set; }

        [Range(1, 11, ErrorMessage = "Класс должен быть от 1 до 11")]
        [Display(Name = "Класс автора")]
        public int ClassLevel { get; set; }

        [Display(Name = "Описание")]
        public string Description { get; set; }
    }
}