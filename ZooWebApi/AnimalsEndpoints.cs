using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.OpenApi;
using ZooWebApi.Data;
using ZooWebApi.Models;
namespace ZooWebApi;

public static class AnimalsEndpoints
{
    public static void MapAnimalsModelEndpoints (this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/AnimalsModel").WithTags(nameof(AnimalsModel));

        group.MapGet("/", async (AppDbContext db) =>
        {
            return await db.AnimalsModel.ToListAsync();
        })
        .WithName("GetAllAnimalsModels")
        .WithOpenApi();

        group.MapGet("/{id}", async Task<Results<Ok<AnimalsModel>, NotFound>> (int id, AppDbContext db) =>
        {
            return await db.AnimalsModel.AsNoTracking()
                .FirstOrDefaultAsync(model => model.Id == id)
                is AnimalsModel model
                    ? TypedResults.Ok(model)
                    : TypedResults.NotFound();
        })
        .WithName("GetAnimalsModelById")
        .WithOpenApi();

        group.MapPut("/{id}", async Task<Results<Ok, NotFound>> (int id, AnimalsModel animalsModel, AppDbContext db) =>
        {
            var affected = await db.AnimalsModel
                .Where(model => model.Id == id)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(m => m.Animal, animalsModel.Animal)
                    .SetProperty(m => m.Name, animalsModel.Name)
                    .SetProperty(m => m.Age, animalsModel.Age)
                    .SetProperty(m => m.Weight, animalsModel.Weight)
                    );
            return affected == 1 ? TypedResults.Ok() : TypedResults.NotFound();
        })
        .WithName("UpdateAnimalsModel")
        .WithOpenApi();

        group.MapPost("/", async (AnimalsModel animalsModel, AppDbContext db) =>
        {
            db.AnimalsModel.Add(animalsModel);
            await db.SaveChangesAsync();
            return TypedResults.Created($"/api/AnimalsModel/{animalsModel.Id}",animalsModel);
        })
        .WithName("CreateAnimalsModel")
        .WithOpenApi();

        group.MapDelete("/{id}", async Task<Results<Ok, NotFound>> (int id, AppDbContext db) =>
        {
            var affected = await db.AnimalsModel
                .Where(model => model.Id == id)
                .ExecuteDeleteAsync();
            return affected == 1 ? TypedResults.Ok() : TypedResults.NotFound();
        })
        .WithName("DeleteAnimalsModel")
        .WithOpenApi();
    }
}
