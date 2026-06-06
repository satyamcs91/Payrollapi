using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Payrollapi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PdfController : ControllerBase
    {
        private readonly IPdfService _pdfService;

        public PdfController(IPdfService pdfService)
        {
            _pdfService = pdfService;
        }


        [Route("genratepdf")]
        [HttpGet]
        public IActionResult GetPdf(string empcode, int year, int month)
        {
            var pdfBytes = _pdfService.GeneratePdf(empcode,year,month);

            return File(pdfBytes, "application/pdf", "example.pdf");
        }
    }

}
