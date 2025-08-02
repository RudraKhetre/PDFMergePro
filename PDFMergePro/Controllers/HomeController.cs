using Microsoft.AspNetCore.Mvc;
using PDFMergePro.Models;
using PDFMergePro.Services;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PDFMergePro.Controllers
{
    public class HomeController : Controller
    {
        private readonly PdfMergeService _mergeService = new();

        public IActionResult Index()
        {
            return View(new MergeViewModel());
        }
        public IActionResult About()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Merge(List<IFormFile> Files)
        {
            if (Files == null || Files.Count < 2 || Files.Any(f => f.ContentType != "application/pdf"))
            {
                return BadRequest("Please upload at least two valid PDF files.");
            }

            var mergedBytes = await _mergeService.MergeAsync(Files);
            return File(mergedBytes, "application/pdf", "MergedDocument.pdf");
        }
    }
}
