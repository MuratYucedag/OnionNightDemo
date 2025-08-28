using OnionNightDemo.Application.Features.CQRS.Commands.CategoryCommands;
using OnionNightDemo.Application.Features.CQRS.Commands.ProductCommands;
using OnionNightDemo.Domain.Entities;
using OnionNightDemo.Persistence.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnionNightDemo.Application.Features.CQRS.Handlers.ProductHandlers
{
    public class CreateProductCommandHandler
    {
        private readonly DemoContext _context;
        public CreateProductCommandHandler(DemoContext context)
        {
            _context = context;
        }
        public async Task Handle (CreateProductCommand command)
        {
            await _context.Products.AddAsync(new Product
            {
                ProductName = command.ProductName,
                ProductPrice = command.ProductPrice,
                ProductStock = command.ProductStock
            });
            await _context.SaveChangesAsync();
        }
    }
}
