using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using TPS.Domain.Entities;
using TPS.Domain.Interfaces;
using TPS.API.DTOs;

namespace TPS.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransactionsController : ControllerBase
    {
        private readonly IRepository<Transaction> _repository;
        private readonly ITransactionAnalyticsService _analyticsService;
        private readonly IMapper _mapper;

        public TransactionsController(
            IRepository<Transaction> repository, 
            ITransactionAnalyticsService analyticsService, 
            IMapper mapper)
        {
            _repository = repository;
            _analyticsService = analyticsService;
            _mapper = mapper;
        }

        [HttpPost]
        public async Task<IActionResult> Add(CreateTransactionDto dto)
        {
            var transaction = _mapper.Map<Transaction>(dto);

            await _repository.AddAsync(transaction);
            await _repository.SaveChangesAsync();


            return Ok(_mapper.Map<TransactionDto>(transaction));
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            
         return Ok(_mapper.Map<IEnumerable<TransactionDto>>(await _repository.GetAllAsync()));

        }
        [HttpGet("analytics/per-user")]
        public async Task<IActionResult> GetTotalPerUser()
        {
            var data = await _repository.GetAllAsync();
            return Ok(_analyticsService.GetTotalAmountPerUser(data));
        }

        [HttpGet("analytics/per-type")]
        public async Task<IActionResult> GetTotalPerType()
        {
            var data = await _repository.GetAllAsync();
            return Ok(_analyticsService.GetTotalAmountPerType(data));
        }

        [HttpGet("analytics/high-volume")]
        public async Task<IActionResult> GetHighVolume([FromQuery] decimal threshold)
        {
            var data = await _repository.GetAllAsync();
            var filtered = _analyticsService.GetHighVolumeTransactions(data, threshold);
            return Ok(_mapper.Map<IEnumerable<TransactionDto>>(filtered));
        }
    }
}