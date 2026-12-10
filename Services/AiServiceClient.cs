namespace FactoryDashboard.Services
{
    public class AiServiceClient : IAiServiceClient
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<AiServiceClient> _logger;
        private readonly string _apiKey;

        public AiServiceClient(HttpClient httpClient, IConfiguration config, ILogger<AiServiceClient> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
            _apiKey = config["AiService:ApiKey"] ?? "";

            if (!string.IsNullOrEmpty(_apiKey)) 
            {
                _httpClient.DefaultRequestHeaders.Add("X-API-Key", _apiKey);
            }
        }

        public async Task<QualityPredictionResponse?> PredictQualityAsync(QualityPredictionRequest request)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("/api/predict/quality", request);
                if(response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<QualityPredictionResponse?>();
                }
                _logger.LogWarning("AI Service (Quality) returned status: {StatusCode}", response.StatusCode);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling AI Service (Quality). API might be down.");
            }
            return null;
        }

        public async Task<AnomalyPredictionResponse?> PredictAnomalyAsync(AnomalyPredictionRequest request)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("/api/predict/anomaly", request);
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<AnomalyPredictionResponse>();
                }
                _logger.LogWarning("AI Service (Anomaly) returned status: {StatusCode}", response.StatusCode);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling AI Service (Anomaly). API might be down.");
            }
            return null;
        }
    }
}
