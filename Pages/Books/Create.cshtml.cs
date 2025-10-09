using Ene_Andreea_Lab2.Data;
using Ene_Andreea_Lab2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.DotNet.Scaffolding.Shared.CodeModifier.CodeChange;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Ene_Andreea_Lab2.Pages.Books
{
    public class CreateModel : PageModel
    {
        private readonly Ene_Andreea_Lab2.Data.Ene_Andreea_Lab2Context _context;

        public CreateModel(Ene_Andreea_Lab2.Data.Ene_Andreea_Lab2Context context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            //adaugă în metoda OnGet() linia care umple dropdownul cu first name si last name
            ViewData["AuthorID"] = new SelectList(
              _context.Author
                .Select(a => new
                {
                    a.ID,
                    FullName = a.FirstName + " " + a.LastName
                }),
                "ID",
                "FullName"
            );

            ViewData["PublisherID"] = new SelectList(_context.Set<Publisher>(), "ID", "PublisherName");
            return Page();
        }

        [BindProperty]
        public Book Book { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Book.Add(Book);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
