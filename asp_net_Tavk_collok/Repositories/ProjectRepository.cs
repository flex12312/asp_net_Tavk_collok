using asp_net_Tavk_collok.Interfaces;
using asp_net_Tavk_collok.Models;

namespace asp_net_Tavk_collok.Repositories

{
    public class ProjectRepository : IProjectRepository
    {
        private readonly List<Project> _projects = new List<Project>();
        private int _nextId = 1;

        public ProjectRepository()
        {
            _projects.Add(new Project
            {
                Id = _nextId++,
                Name = "Школьный сайт",
                Author = "Иван Петров",
                ClassLevel = 10,
                Description = "Сайт для нашей школы"
            });
            _projects.Add(new Project
            {
                Id = _nextId++,
                Name = "Калькулятор",
                Author = "Анна Сидорова",
                ClassLevel = 9,
                Description = "Простой калькулятор на C#"
            });
        }

        public List<Project> GetAll()
        {
            return _projects.ToList();
        }

        public Project GetById(int id)
        {
            return _projects.FirstOrDefault(p => p.Id == id);
        }

        public void Add(Project project)
        {
            project.Id = _nextId++;
            _projects.Add(project);
        }

        public void Update(Project project)
        {
            var existing = _projects.FirstOrDefault(p => p.Id == project.Id);
            if (existing != null)
            {
                existing.Name = project.Name;
                existing.Author = project.Author;
                existing.Description = project.Description;
                existing.ClassLevel = project.ClassLevel;
            }
        }

        public void Delete(int id)
        {
            var project = _projects.FirstOrDefault(p => p.Id == id);
            if (project != null)
            {
                _projects.Remove(project);
            }
        }

        public void Vote(int id, string type)
        {
            var project = _projects.FirstOrDefault(p => p.Id == id);
            if (project != null)
            {
                switch (type)
                {
                    case "complex": project.VotesComplex++; break;
                    case "fun": project.VotesFun++; break;
                    case "beautiful": project.VotesBeautiful++; break;
                }
            }
        }
    }
}