using NutriTrack.Shared.Dtos;
using NutriTrack.Worker.Abstractions;
using NutriTrack.Worker.Domain;
using NutriTrack.Worker.Repositories;
using NutriTrack.Worker.Utils;

namespace NutriTrack.Worker.Services;

public sealed class ProfileService : IProfileService
{
    private readonly UserRepository _users;

    public ProfileService(UserRepository users) => _users = users;

    public async Task<ProfileOutput?> GetProfileAsync(Guid userId, CancellationToken ct = default)
    {
        User? user = await _users.GetByIdAsync(userId, ct);
        if (user is null)
            throw new KeyNotFoundException("User not found.");

        Goal? goal = await _users.GetActiveGoalAsync(userId, ct);
        if (goal is null)
            return null;

        return await BuildAsync(user, goal, ct);
    }

    public async Task<ProfileOutput> UpdateProfileAsync(Guid userId, UpdateProfileInput input, CancellationToken ct = default)
    {
        User? user = await _users.GetByIdAsync(userId, ct);
        if (user is null)
            throw new KeyNotFoundException();

        user.DisplayName = input.DisplayName.Trim();
        user.Sex = input.Sex;
        user.BirthDate = input.BirthDate;
        user.HeightCm = input.HeightCm;
        user.UpdatedAtUtc = DateTime.UtcNow;

        int age = user.GetAgeOn(Clock.Today(user.TimeZoneId));
        MetabolicResult calculated = MetabolicCalculator.Calculate(
            input.Sex,
            age,
            input.WeightKg,
            input.HeightCm,
            input.ActivityLevel,
            input.GoalType);

        _users.AddMeasurement(new BodyMeasurement
        {
            UserId = user.Id,
            MeasuredAtUtc = DateTime.UtcNow,
            WeightKg = input.WeightKg
        });

        List<Goal> activeGoals = await _users.GetActiveGoalsListAsync(user.Id, ct);
        foreach (Goal previous in activeGoals)
            previous.IsActive = false;

        var goal = new Goal
        {
            UserId = user.Id,
            SexSnapshot = input.Sex,
            AgeSnapshot = age,
            WeightKgSnapshot = input.WeightKg,
            HeightCmSnapshot = input.HeightCm,
            ActivityLevel = input.ActivityLevel,
            GoalType = input.GoalType,
            TargetWeightKg = input.TargetWeightKg,
            Bmr = calculated.Bmr,
            Tdee = calculated.Tdee,
            ActivityFactor = calculated.ActivityFactor,
            CalorieDelta = calculated.CalorieDelta,
            TargetKcal = calculated.TargetKcal,
            TargetProteinGrams = calculated.TargetProteinGrams,
            TargetCarbsGrams = calculated.TargetCarbsGrams,
            TargetFatsGrams = calculated.TargetFatsGrams,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow
        };
        _users.AddGoal(goal);

        await _users.SaveChangesAsync(ct);
        return await BuildAsync(user, goal, ct);
    }

    private async Task<ProfileOutput> BuildAsync(User user, Goal goal, CancellationToken ct)
    {
        BodyMeasurement? latest = await _users.GetLatestMeasurementAsync(user.Id, ct);
        List<BodyMeasurement> history = await _users.GetMeasurementsAsync(user.Id, ct);
        int age = user.GetAgeOn(Clock.Today(user.TimeZoneId));

        var profileUser = new UserProfileOutput(
            user.Id,
            user.DisplayName,
            user.Sex,
            user.BirthDate,
            age,
            latest?.WeightKg ?? goal.WeightKgSnapshot,
            user.HeightCm,
            goal.ActivityLevel,
            goal.GoalType);

        var snapshot = new GoalSnapshotOutput(
            goal.Id,
            goal.SexSnapshot,
            goal.AgeSnapshot,
            goal.WeightKgSnapshot,
            goal.HeightCmSnapshot,
            goal.ActivityLevel,
            goal.GoalType,
            goal.TargetWeightKg,
            goal.Bmr,
            goal.Tdee,
            goal.ActivityFactor,
            goal.CalorieDelta,
            goal.TargetKcal,
            goal.TargetProteinGrams,
            goal.TargetCarbsGrams,
            goal.TargetFatsGrams,
            goal.IsActive,
            goal.CreatedAtUtc);

        List<WeightPointOutput> weights = history
            .Select(point => new WeightPointOutput(point.MeasuredAtUtc, point.WeightKg))
            .ToList();

        return new ProfileOutput(profileUser, snapshot, weights);
    }
}
