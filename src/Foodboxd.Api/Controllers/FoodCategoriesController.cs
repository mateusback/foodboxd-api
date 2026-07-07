using Foodboxd.Application.Catalog.Dtos;
using Foodboxd.Application.Catalog.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Foodboxd.Api.Controllers;

[AllowAnonymous]
[Route("api/v1/food-categories")]
public class FoodCategoriesController : ApiControllerBase
{
    [HttpGet]
    public Task<IReadOnlyList<FoodCategoryDto>> GetAll() =>
        Mediator.Send(new GetFoodCategoriesQuery());
}
