namespace FactoryDashboard.Services
{
    public class IAiServiceClient
    {
        Task<QualityPredictionResponse?> PredictQualityAsync(QualityPredictionRequest request);
        Task<AnomalyPredictionResponse?> PredictAnomalyAsync(AnomalyPredictionRequest request);
    }
}
