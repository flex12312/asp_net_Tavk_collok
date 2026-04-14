using asp_net_Tavk_collok.Models;

namespace asp_net_Tavk_collok.Interfaces
{
    public interface IProjectRepository
    {
        void Add(Project project);
        void Delete(int id);
        List<Project> GetAll();
        Project GetById(int id);
        void Update(Project project);
        void Vote(int id, string type);
    }
}