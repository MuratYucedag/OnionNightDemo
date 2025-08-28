using OnionNightDemo.Application.Features.CQRS.Commands.CategoryCommands;
using OnionNightDemo.Domain.Entities;
using OnionNightDemo.Persistence.Context;

namespace OnionNightDemo.Application.Features.CQRS.Handlers.CategoryHandlers
{
    public class CreateCategoryCommandHandler
    {
        private readonly DemoContext _context;
        public CreateCategoryCommandHandler(DemoContext context)
        {
            _context = context;
        }
        public async Task Handle(CreateCategoryCommand command)
        {
            await _context.Categories.AddAsync(new Category
            {
                CategoryName = command.CategoryName
            });
            await _context.SaveChangesAsync();
        }
    }
}
