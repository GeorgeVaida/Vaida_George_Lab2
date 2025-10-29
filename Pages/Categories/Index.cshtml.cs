using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Vaida_George_Lab2.Data;
using Vaida_George_Lab2.Models;
using Vaida_George_Lab2.Models.ViewModels;

namespace Vaida_George_Lab2.Pages.Categories
{
    public class IndexModel : PageModel
    {
        private readonly Vaida_George_Lab2.Data.Vaida_George_Lab2Context _context;

        public IndexModel(Vaida_George_Lab2.Data.Vaida_George_Lab2Context context)
        {
            _context = context;
        }

        public IList<Category> Category { get;set; } = default!;
        public CategoryIndexData CategoryData { get; set; }
        public int CategoryID { get; set; }
        public int BookID { get; set; }

        public async Task OnGetAsync(int? id, int? bookID)
        {
            CategoryData = new CategoryIndexData();
            CategoryData.Categories = await _context.Category
                .Include(i => i.BookCategories)
                    .ThenInclude(b => b.Book)
                        .ThenInclude(a => a.Author)
                .OrderBy(i => i.CategoryName)
                .ToListAsync();

            if (id != null)
            {
                CategoryID = id.Value;
                Category category = CategoryData.Categories.Where(i => i.ID == CategoryID).Single();
                CategoryData.Books = category.BookCategories.Select(bc => bc.Book);
            }
        }
    }
}
