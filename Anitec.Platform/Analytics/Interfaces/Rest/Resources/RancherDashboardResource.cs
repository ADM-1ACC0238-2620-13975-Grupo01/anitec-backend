namespace Anitec.Platform.Analytics.Interfaces.Rest.Resources;

/// <summary>
/// Totals shown on a rancher's dashboard, computed from the herds the rancher owns.
/// </summary>
/// <param name="Herds">Number of herds owned by the rancher.</param>
/// <param name="Animals">Number of animals in those herds.</param>
/// <param name="HealthyAnimals">Animals whose status is healthy (Healthy, Sano or Saludable).</param>
/// <param name="HealthEvents">Health events recorded for those animals.</param>
/// <param name="UpcomingActivities">Activities of the rancher dated today or later (UTC).</param>
/// <param name="Devices">Devices attached to one of the herds or animals.</param>
/// <param name="Income">Sum of the income records (Income or Ingreso).</param>
/// <param name="Expenses">Sum of the expense records (Expense or Egreso).</param>
/// <param name="Balance">Income minus expenses.</param>
public record RancherDashboardResource(
    int Herds,
    int Animals,
    int HealthyAnimals,
    int HealthEvents,
    int UpcomingActivities,
    int Devices,
    decimal Income,
    decimal Expenses,
    decimal Balance);
