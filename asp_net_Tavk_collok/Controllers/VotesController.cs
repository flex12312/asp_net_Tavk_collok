using Microsoft.AspNetCore.Mvc;
using System.Text.RegularExpressions;
using asp_net_Tavk_collok.Interfaces;
using asp_net_Tavk_collok.Models;
using asp_net_Tavk_collok.ViewModels;

namespace asp_net_Tavk_collok.Controllers
{
    public class VotesController : Controller
    {
        private readonly IProjectRepository _repository;

        public VotesController(IProjectRepository repository)
        {
            _repository = repository;
        }
        public IActionResult Index()
        {
            var projects = _repository.GetAll().Select(p => new ProjectListViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Author = p.Author,
                ClassLevel = p.ClassLevel,
                Description = p.Description,
                VotesComplex = p.VotesComplex,
                VotesFun = p.VotesFun,
                VotesBeautiful = p.VotesBeautiful
            }).ToList();

            return View(projects);
        }

        public IActionResult EditProject(int? id)
        {
            if (id == null || id == 0) return View(new ProjectEditViewModel());
            var project = _repository.GetById(id.Value);
            if (project == null) return NotFound();
           
            var viewModel = new ProjectEditViewModel
            {
                Id = project.Id,
                Name = project.Name,
                Author = project.Author,
                ClassLevel = project.ClassLevel,
                Description = project.Description
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditProject(ProjectEditViewModel viewModel)
        {
            if (!ModelState.IsValid) return View(viewModel);
            var project = new Project
            {
                Id = viewModel.Id,
                Name = viewModel.Name,
                Author = viewModel.Author,
                ClassLevel = viewModel.ClassLevel,
                Description = viewModel.Description
            };

            if (viewModel.Id > 0)
            {
                _repository.Update(project);
            }
            else
            {
                _repository.Add(project);
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Vote(ProjectVoteViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                _repository.Vote(viewModel.Id, viewModel.Type);
            }
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int? id)
        {
            if (id == null) return NotFound();
            _repository.Delete(id.Value);
            return RedirectToAction(nameof(Index));
        }
    }
}