using Vaida_George_Lab2.Models;
namespace Vaida_George_Lab2.Models.ViewModels
{
    public class CategoryIndexData
    {
        public IEnumerable<Book> Books { get; set; }
        public IEnumerable<Category> Categories { get; set; }  
        
    }
}
