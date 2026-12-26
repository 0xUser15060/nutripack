using Microsoft.EntityFrameworkCore;
using NutriTrack.Worker.Data;
using NutriTrack.Worker.Domain;
using NutriTrack.Worker.Repositories.IRepository;

namespace NutriTrack.Worker.Repositories;

public sealed class MealItemRepository : IMealItemRepository
{
    private readonly AppDbContext _db;

    public MealItemRepository(AppDbContext db) => _db = db;


    // Retrieves all food items for a meal.
    //
    //   SELECT * FROM MealItems
    //   WHERE meal_id = @mealId
    //   ORDER BY id;
    public Task<List<MealItem>> GetByMealIdAsync(Guid mealId, CancellationToken ct = default)
        => _db.MealItems
            .AsNoTracking()
            .Where(i => i.MealId == mealId)
            .OrderBy(i => i.Id)
            .ToListAsync(ct);


    // Retrieves a food item by its ID, only if its meal belongs to this user.
    //
    //   SELECT * FROM MealItems
    //   WHERE id = @itemId
    //     AND EXISTS (
    //         SELECT 1 FROM Meals
    //         WHERE Meals.id = MealItems.meal_id
    //           AND Meals.user_id = @userId
    //     )
    //   LIMIT 1;
    public Task<MealItem?> GetByIdAsync(Guid userId, Guid itemId, CancellationToken ct = default)
        => OwnedItem(userId, itemId).AsNoTracking().FirstOrDefaultAsync(ct);


    // Adds a food item to a meal.
    //
    //   INSERT INTO MealItems (id, meal_id, food_reference_id, display_name, grams,
    //                          kcal, protein_g, carbs_g, fats_g, source)
    //   VALUES (@id, @mealId, @foodReferenceId, @displayName, @grams,
    //           @kcal, @protein, @carbs, @fats, @source);
    public Task AddAsync(MealItem item, CancellationToken ct = default)
        => _db.InsertAsync([item], ct);


    // Adds multiple food items.
    //
    //   INSERT INTO MealItems (id, meal_id, food_reference_id, display_name, grams,
    //                          kcal, protein_g, carbs_g, fats_g, source)
    //   VALUES (@id, @mealId, @foodReferenceId, @displayName, @grams,
    //           @kcal, @protein, @carbs, @fats, @source);
    public Task AddRangeAsync(IReadOnlyCollection<MealItem> items, CancellationToken ct = default)
        => _db.InsertAsync(items, ct);


    // Updates a food item, only if its meal belongs to this user.
    //
    //   UPDATE MealItems
    //   SET food_reference_id = @foodReferenceId,
    //       display_name = @displayName,
    //       grams = @grams,
    //       kcal = @kcal,
    //       protein_g = @protein,
    //       carbs_g = @carbs,
    //       fats_g = @fats,
    //       source = @source
    //   WHERE id = @itemId
    //     AND EXISTS (
    //         SELECT 1 FROM Meals
    //         WHERE Meals.id = MealItems.meal_id
    //           AND Meals.user_id = @userId
    //     );
    public async Task<bool> UpdateAsync(Guid userId, MealItem item, CancellationToken ct = default)
        => await OwnedItem(userId, item.Id)
            .ExecuteUpdateAsync(set => set
                .SetProperty(i => i.FoodReferenceId, item.FoodReferenceId)
                .SetProperty(i => i.DisplayName, item.DisplayName)
                .SetProperty(i => i.Grams, item.Grams)
                .SetProperty(i => i.Kcal, item.Kcal)
                .SetProperty(i => i.ProteinGrams, item.ProteinGrams)
                .SetProperty(i => i.CarbsGrams, item.CarbsGrams)
                .SetProperty(i => i.FatsGrams, item.FatsGrams)
                .SetProperty(i => i.Source, item.Source), ct) == 1;


    // Deletes a food item by its ID, only if its meal belongs to this user.
    //
    //   DELETE FROM MealItems
    //   WHERE id = @itemId
    //     AND EXISTS (
    //         SELECT 1 FROM Meals
    //         WHERE Meals.id = MealItems.meal_id
    //           AND Meals.user_id = @userId
    //     );
    public async Task<bool> DeleteAsync(Guid userId, Guid itemId, CancellationToken ct = default)
        => await OwnedItem(userId, itemId).ExecuteDeleteAsync(ct) == 1;


    private IQueryable<MealItem> OwnedItem(Guid userId, Guid itemId)
        => _db.MealItems.Where(i => i.Id == itemId && _db.Meals.Any(m => m.Id == i.MealId && m.UserId == userId));
}