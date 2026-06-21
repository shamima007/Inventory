using Inventory.Data;
using Inventory.DTOs;
using Inventory.Entities;
using Inventory.Repositories.Interfaces;
using Inventory.Services.Interfaces;

namespace Inventory.Services;

public class InventoryService : IInventoryService
{
    private readonly IIngredientRepository _ingredientRepo;
    private readonly IProductRepository _productRepo;
    private readonly IRecipeRepository _recipeRepo;
    private readonly ISaleRepository _saleRepo;
    private readonly InventoryDbContext _context;

    public InventoryService(
        IIngredientRepository ingredientRepo,
        IProductRepository productRepo,
        IRecipeRepository recipeRepo,
        ISaleRepository saleRepo,
        InventoryDbContext context)
    {
        _ingredientRepo = ingredientRepo;
        _productRepo = productRepo;
        _recipeRepo = recipeRepo;
        _saleRepo = saleRepo;
        _context = context;
    }

    public async Task<IngredientResponseDto> AddIngredientAsync(AddIngredientDto dto)
    {
        var ingredient = new Ingredient
        {
            Name = dto.Name,
            Quantity = dto.Quantity,
            Unit = dto.Unit,
            BuyingPrice = dto.BuyingPrice
        };

        await _ingredientRepo.AddAsync(ingredient);

        return new IngredientResponseDto(
            ingredient.Id,
            ingredient.Name,
            ingredient.Quantity,
            ingredient.Unit,
            ingredient.BuyingPrice
        );
    }

    public async Task<IEnumerable<IngredientResponseDto>> GetAllIngredientsAsync()
    {
        var ingredients = await _ingredientRepo.GetAllAsync();
        return ingredients.Select(i => new IngredientResponseDto(
            i.Id, i.Name, i.Quantity, i.Unit, i.BuyingPrice
        ));
    }

    public async Task<ProductResponseDto> AddProductAsync(AddProductDto dto)
    {
        var ingredientIds = dto.RecipeItems.Select(r => r.IngredientId).ToList();
        var ingredients = (await _ingredientRepo.GetByIdsAsync(ingredientIds)).ToList();

        var missingIds = ingredientIds.Except(ingredients.Select(i => i.Id)).ToList();
        if (missingIds.Any())
            throw new KeyNotFoundException(
                $"Ingredients not found: {string.Join(", ", missingIds)}");

        await using var transaction = await _context.Database.BeginTransactionAsync();

        var product = new Product
        {
            Name = dto.Name,
            SellPrice = dto.SellPrice,
            MarketingCost = dto.MarketingCost
        };

        await _productRepo.AddAsync(product);

        var recipes = dto.RecipeItems.Select(r => new Recipe
        {
            ProductId = product.Id,
            IngredientId = r.IngredientId,
            Amount = r.Amount
        });

        await _recipeRepo.AddRangeAsync(recipes);
        await transaction.CommitAsync();

        var ingredientLookup = ingredients.ToDictionary(i => i.Id);
        var recipeItems = dto.RecipeItems.Select(r =>
        {
            var ing = ingredientLookup[r.IngredientId];
            return new RecipeItemResponseDto(r.IngredientId, ing.Name, r.Amount, ing.Unit);
        }).ToList();

        return new ProductResponseDto(
            product.Id, product.Name, product.SellPrice,
            product.MarketingCost, recipeItems
        );
    }

    public async Task<IEnumerable<ProductResponseDto>> GetAllProductsAsync()
    {
        var products = await _productRepo.GetAllAsync();
        return products.Select(p => new ProductResponseDto(
            p.Id, p.Name, p.SellPrice, p.MarketingCost,
            p.Recipes.Select(r => new RecipeItemResponseDto(
                r.IngredientId, r.Ingredient.Name, r.Amount, r.Ingredient.Unit
            )).ToList()
        ));
    }

    public async Task<SaleResponseDto> RecordSaleAsync(RecordSaleDto dto)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync();

        var product = await _productRepo.GetByIdWithRecipesAsync(dto.ProductId)
            ?? throw new KeyNotFoundException($"Product with ID {dto.ProductId} not found.");

        if (!product.Recipes.Any())
            throw new InvalidOperationException(
                $"Product '{product.Name}' has no recipe defined.");

        decimal ingredientCost = 0;

        foreach (var recipe in product.Recipes)
        {
            var requiredAmount = recipe.Amount * dto.Quantity;
            var ingredient = recipe.Ingredient;

            if (ingredient.Quantity < requiredAmount)
                throw new InvalidOperationException(
                    $"Insufficient stock for '{ingredient.Name}': " +
                    $"need {requiredAmount} {ingredient.Unit}, have {ingredient.Quantity}.");

            ingredient.Quantity -= requiredAmount;
            ingredientCost += recipe.Amount * ingredient.BuyingPrice * dto.Quantity;
        }

        decimal totalRevenue = product.SellPrice * dto.Quantity;
        decimal totalCost = ingredientCost + product.MarketingCost;
        decimal profit = totalRevenue - totalCost;

        var sale = new Sale
        {
            ProductId = dto.ProductId,
            Quantity = dto.Quantity,
            TotalRevenue = totalRevenue,
            TotalCost = totalCost,
            Profit = profit
        };

        foreach (var recipe in product.Recipes)
            await _ingredientRepo.UpdateAsync(recipe.Ingredient);

        await _saleRepo.AddAsync(sale);
        await transaction.CommitAsync();

        return new SaleResponseDto(
            sale.Id, sale.ProductId, product.Name,
            sale.Quantity, sale.TotalRevenue, sale.TotalCost,
            sale.Profit, sale.CreatedAt
        );
    }

    public async Task<ProfitReportDto> GetProfitReportAsync()
    {
        var sales = (await _saleRepo.GetAllAsync()).ToList();

        var saleDtos = sales.Select(s => new SaleResponseDto(
            s.Id, s.ProductId, s.Product.Name,
            s.Quantity, s.TotalRevenue, s.TotalCost,
            s.Profit, s.CreatedAt
        )).ToList();

        return new ProfitReportDto(
            TotalRevenue: sales.Sum(s => s.TotalRevenue),
            TotalCost: sales.Sum(s => s.TotalCost),
            TotalProfit: sales.Sum(s => s.Profit),
            TotalSalesCount: sales.Count,
            Sales: saleDtos
        );
    }
}
