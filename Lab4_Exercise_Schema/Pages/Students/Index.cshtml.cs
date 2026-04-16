using Lab4_Exercise_Schema.Data;
using Lab4_Exercise_Schema.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Lab4_Exercise_Schema.Pages.Students
{
    public class IndexModel : PageModel
    {
        private readonly SchoolContext _context;

        public IList<Student> Student { get; set; } = new List<Student>();

        public IndexModel(SchoolContext context)
        {
            _context = context;
        }

        public async Task OnGetAsync()
        {
            Student = await _context.Students.ToListAsync();
        }
    }
}