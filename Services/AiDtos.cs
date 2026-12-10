using System.Text.Json.Serialization;

namespace FactoryDashboard.Services
{
    public class QualityPredictionRequest
    {
        [JsonPropertyName("temperature")] public double Temperature { get; set; }
        [JsonPropertyName("pressure")] public double Pressure { get; set; }
        [JsonPropertyName("mixing_time")] public double MixingTime { get; set; }
        [JsonPropertyName("batch_size")] public double BatchSize { get; set; }
        [JsonPropertyName("raw_material_quality_index")] public double RawMaterialQualityIndex { get; set; }
    }

    public class QualityPredictionResponse
    {
        [JsonPropertyName("predicted_defect_rate")] public double PredictedDefectRate { get; set; }
        [JsonPropertyName("status")] public string Status { get; set; } = string.Empty;
        [JsonPropertyName("model_version")] public string ModelVersion { get; set; } = string.Empty;
    }

    public class AnomalyPredictionRequest
    {
        [JsonPropertyName("temperature")] public double Temperature { get; set; }
        [JsonPropertyName("pressure")] public double Pressure { get; set; }
        [JsonPropertyName("mixing_time")] public double MixingTime { get; set; }
        [JsonPropertyName("batch_size")] public double BatchSize { get; set; }
        [JsonPropertyName("defect_rate")] public double DefectRate { get; set; }
    }

    public class AnomalyPredictionResponse
    {
        [JsonPropertyName("is_anomaly")] public bool IsAnomaly { get; set; }
        [JsonPropertyName("anomaly_score")] public double AnomalyScore { get; set; }
        [JsonPropertyName("severity")] public string Severity { get; set; } = string.Empty;
        [JsonPropertyName("model_version")] public string ModelVersion { get; set; } = string.Empty;
    }
}
