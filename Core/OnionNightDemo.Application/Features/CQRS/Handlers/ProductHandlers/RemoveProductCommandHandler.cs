using OnionNightDemo.Application.Features.CQRS.Commands.ProductCommands;
using OnionNightDemo.Persistence.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnionNightDemo.Application.Features.CQRS.Handlers.ProductHandlers
{
    public class RemoveProductCommandHandler
    {
        private readonly DemoContext _context;
        public RemoveProductCommandHandler(DemoContext context)
        {
            _context = context;
        }

        public async Task Handle(RemoveProductCommand command)
        {
            var value = await _context.Products.FindAsync(command.ProductId);
            _context.Products.Remove(value);
            await _context.SaveChangesAsync();
        }
    }
}
