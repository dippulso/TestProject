using ClosedXML.Excel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net;
using TestProject.Interfaces;

namespace TestProject.Controllers
{
    [Route("api/")]
    [ApiController]
    public class HomeController : ControllerBase
    {
        private readonly FileService _fileService;
        private readonly IAppRepository _appRepository;
        public HomeController(FileService fileService, IAppRepository appRepository)
        {
            _fileService = fileService;
            _appRepository = appRepository;
        }
        [HttpPost("upload")]
        public async Task<HttpStatusCode> ReadFile([FromForm] FileUploadRequest request, CancellationToken cancellationToken)
        {
            if (request.File == null || request.File.Length == 0)
            {
                throw new Exception("Загрузите файл");
            }
            if (!request.File.FileName.EndsWith("xlsx"))
            {
                throw new Exception("Поддерживается только формат .xslx");
            }
            try
            {
                await _fileService.ProcessFileAsync(request.File, cancellationToken);
            } 
            catch(Exception ex)
            {
                Console.WriteLine(ex);
                throw;
            }
            return HttpStatusCode.OK;
        }

        [HttpGet("groups")]
        public async Task<IActionResult> GetGroups(CancellationToken cancellationToken)
        {
            var allGroups = await _appRepository.GetGroupsAsync(cancellationToken);
            var groups = allGroups 
                .Select(g => new
                {
                    g.Name,
                    g.TotalAmount
                })
                .ToList();

            return Ok(groups);
        }

        [HttpGet("groups/{groupId}")]
        public async Task<IActionResult> GetProductsByGroup(int groupId, CancellationToken cancellationToken)
        {
            var detailedGroups = await _appRepository.GetProductsByGroupAsync(groupId, cancellationToken);
            var products = detailedGroups.Select(d => new
                {
                    GroupName = "Группа " + groupId,
                    d.Name,
                    d.MeasurementUnit,
                    d.PricePerUnit,
                    d.Amount
                })
                .ToList();

            if (!products.Any())
                return NotFound($"Группа {groupId} пустая");

            return Ok(products);
        }
    }

    public class FileUploadRequest
    {
        public IFormFile File { get; set; }
    }
}
