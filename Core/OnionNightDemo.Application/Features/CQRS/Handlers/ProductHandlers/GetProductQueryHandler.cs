using Microsoft.EntityFrameworkCore;
using OnionNightDemo.Application.Features.CQRS.Results.ProductResults;
using OnionNightDemo.Persistence.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnionNightDemo.Application.Features.CQRS.Handlers.ProductHandlers
{
    public class GetProductQueryHandler
    {
        private readonly DemoContext _context;
        public GetProductQueryHandler(DemoContext context)
        {
            _context = context;
        }
        public async Task<List<GetProductQueryResult>> Handle()
        {
            var values = await _context.Products.ToListAsync();
            return values.Select(x => new GetProductQueryResult
            {
                ProductId = x.ProductId,
                ProductName = x.ProductName,
                ProductPrice = x.ProductPrice,
                ProductStock = x.ProductStock
            }).ToList();
        }
    }
}
