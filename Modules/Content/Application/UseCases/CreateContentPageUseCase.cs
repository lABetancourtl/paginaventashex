using PaginaVentasNet.Api.Common.Exceptions;
using PaginaVentasNet.Api.Modules.Content.Application.Dtos;
using PaginaVentasNet.Api.Modules.Content.Application.Ports;
using PaginaVentasNet.Api.Modules.Content.Domain;

namespace PaginaVentasNet.Api.Modules.Content.Application.UseCases;

/// <summary>Crea una página del footer al final de su grupo.</summary>
public class CreateContentPageUseCase
{
    private readonly IContentPageRepository _repository;

    public CreateContentPageUseCase(IContentPageRepository repository)
    {
        _repository = repository;
    }

    public async Task<int> ExecuteAsync(CreateContentPageDto dto)
    {
        ContentPage page;
        try
        {
            var order = await _repository.GetMaxSortOrderAsync(dto.Group) + 1;
            page = ContentPage.Create(dto.Slug, dto.Title, dto.Body, dto.Group, order, dto.IsPublished);
        }
        catch (ArgumentException ex)
        {
            throw new AppException("CONTENT_PAGE_VALIDATION", ex.Message, 400);
        }

        if (await _repository.SlugExistsAsync(page.Slug))
            throw new AppException("CONTENT_PAGE_SLUG_TAKEN",
                $"Ya existe una página con la dirección '{page.Slug}'.", 409);

        await _repository.AddAsync(page);
        await _repository.SaveChangesAsync();
        return page.Id;
    }
}
