using Lab5.Models;
using Lab5.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lab5.Controllers
{
    public class ChoreController : Controller
    {
        // Move private field and constructor to the top (before methods)
        private readonly ApplicationDbContext dbContext;

        public ChoreController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        // List action
        [HttpGet]
        public async Task<IActionResult> List()
        {
            var chores = await dbContext.Chores.ToListAsync();
            return View(chores);
        }

        // Add GET action
        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }

        // Add POST action
        [HttpPost]
        public async Task<IActionResult> Add(ChoreViewModel viewModel)
        {
            var chore = new Chore
            {
                Title = viewModel.Title,
                Description = viewModel.Description,
                DueDate = viewModel.DueDate,
                Status = viewModel.Status ?? "ongoing"
            };

            await dbContext.Chores.AddAsync(chore);
            await dbContext.SaveChangesAsync();

            return RedirectToAction("List");
        }

        // Edit GET action
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var chore = await dbContext.Chores.FindAsync(id);

            if (chore == null)
            {
                return NotFound();
            }

            return View(new ChoreViewModel
            {
                Id = chore.Id,
                Title = chore.Title,
                Description = chore.Description,
                DueDate = chore.DueDate,
                Status = chore.Status
            });
        }

        // Edit POST action
        [HttpPost]
        public async Task<IActionResult> Edit(ChoreViewModel viewModel)
        {
            var chore = await dbContext.Chores.FindAsync(viewModel.Id);

            if (chore == null)
            {
                return NotFound();
            }

            chore.Title = viewModel.Title;
            chore.Description = viewModel.Description;
            chore.DueDate = viewModel.DueDate;
            chore.Status = viewModel.Status;

            await dbContext.SaveChangesAsync();

            return RedirectToAction("List");
        }

        // Delete POST action
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var chore = await dbContext.Chores.FindAsync(id);

            if (chore != null)
            {
                dbContext.Chores.Remove(chore);
                await dbContext.SaveChangesAsync();
            }

            return RedirectToAction("List");
        }
    }
}