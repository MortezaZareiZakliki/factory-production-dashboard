namespace FactoryDashboard.Services
{
    public interface IAiServiceClient
    {
        Task<QualityPredictionResponse?> PredictQualityAsync(QualityPredictionRequest request);
        Task<AnomalyPredictionResponse?> PredictAnomalyAsync(AnomalyPredictionRequest request);
    }
}
