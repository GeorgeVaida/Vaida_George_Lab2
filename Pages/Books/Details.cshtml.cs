using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Vaida_George_Lab2.Data;
using Vaida_George_Lab2.Models;

namespace Vaida_George_Lab2.Pages.Books
{
    public class DetailsModel : PageModel
    {
        private readonly Vaida_George_Lab2.Data.Vaida_George_Lab2Context _context;

        public DetailsModel(Vaida_George_Lab2.Data.Vaida_George_Lab2Context context)
        {
            _context = context;
        }

        public Book Book { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var book = await _context.Book.FirstOrDefaultAsync(m => m.ID == id);
            if (book == null)
            {
                return NotFound();
            }
            else
            {
                Book = book;
            }
            return Page();
        }
    }
}
