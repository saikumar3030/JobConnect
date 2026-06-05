using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using JobConnect.API.CustomActionFilters;
using JobConnect.API.Data;
using JobConnect.API.Models.Domain;
using JobConnect.API.Models.DTO;
using JobConnect.API.Repositories;
using System.Runtime.InteropServices.Marshalling;

namespace JobConnect.API.Controllers
{
    // https://localhost:portnumber/api/Companys
    [Route("api/[controller]")]
    [ApiController]
    public class CompanysController : ControllerBase
    {
        private readonly JobConnectDbContext dbContext;
        private readonly ICompanyRepository CompanyRepository;
        private readonly IMapper mapper;
        private readonly ILogger<CompanysController> logger;

        public CompanysController(JobConnectDbContext dbContext,
            ICompanyRepository CompanyRepository,
            IMapper mapper,
            ILogger<CompanysController> logger)
        {
            this.dbContext = dbContext;
            this.CompanyRepository = CompanyRepository;
            this.mapper = mapper;
            this.logger = logger;
        }

        // GET ALL CompanyS
        // GET: https://localhost:portnumber/api/Companys
        [Authorize(Roles = "Reader,Writer")]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var CompanysDomain = await CompanyRepository.GetAllAsync();
            return Ok(mapper.Map<List<CompanyDto>>(CompanysDomain));
        }


        // GET SINGLE Company (Get Company By ID)
        // GET: https://localhost:portnumber/api/Companys/{id}
        [Authorize(Roles = "Reader,Writer")]
        [HttpGet]
        [Route("{id:Guid}")]
        public async Task<IActionResult> GetById([FromRoute] Guid id)
        {
            var CompanyDomain = await CompanyRepository.GetByIdAsync(id);

            if (CompanyDomain == null)
            {
                return NotFound();
            }

            return Ok(mapper.Map<CompanyDto>(CompanyDomain));
        }


        // POST To Create New Company
        // POST: https://localhost:portnumber/api/Companys
        [Authorize(Roles = "Reader,Writer")]
        [HttpPost]
        [ValidateModel]
        public async Task<IActionResult> Create([FromBody] AddCompanyRequestDto addCompanyRequestDto)
        {
            var CompanyModel = mapper.Map<Company>(addCompanyRequestDto);
            CompanyModel = await CompanyRepository.CreateAsync(CompanyModel);
            var CompanyDto = mapper.Map<CompanyDto>(CompanyModel);

            return CreatedAtAction(nameof(GetById), new { id = CompanyDto.Id }, CompanyDto);
        }


        // Update Company
        // PUT: https://localhost:portnumber/api/Companys/{id}
        [Authorize(Roles = "Reader,Writer")]
        [HttpPut]
        [Route("{id:Guid}")]
        [ValidateModel]
        public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdateCompanyRequestDto updateCompanyRequestDto)
        {
            var CompanyModel = mapper.Map<Company>(updateCompanyRequestDto);
            CompanyModel = await CompanyRepository.UpdateAsync(id, CompanyModel);

            if (CompanyModel == null)
            {
                return NotFound();
            }

            return Ok(mapper.Map<CompanyDto>(CompanyModel));
        }


        // Delete Company
        // DELETE: https://localhost:portnumber/api/Companys/{id}
        [Authorize(Roles = "Reader,Writer")]
        [HttpDelete]
        [Route("{id:Guid}")]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {
            var CompanyModel = await CompanyRepository.DeleteAsync(id);

            if (CompanyModel == null)
            {
                return NotFound();
            }

            return Ok(mapper.Map<CompanyDto>(CompanyModel));
        }

    }
}
