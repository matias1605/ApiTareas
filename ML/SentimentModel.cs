using Microsoft.ML;
using Microsoft.ML.Data;

namespace ApiTareas.ML;

public class SentimentData
{
    [LoadColumn(0)] public string Texto { get; set; } = string.Empty;
    [LoadColumn(1), ColumnName("Label")] public bool Sentimiento { get; set; }
}

public class SentimentPrediction : SentimentData
{
    [ColumnName("PredictedLabel")] public bool Prediction { get; set; }
    public float Probability { get; set; }
}

public static class SentimentModel
{
    private static ITransformer? _model;
    private static readonly MLContext _mlContext = new();

    public static void Train()
    {
        var dataPath = Path.Combine(AppContext.BaseDirectory, "ML", "sentiment_data.csv");
        var data = _mlContext.Data.LoadFromTextFile<SentimentData>(dataPath, separatorChar: ',', hasHeader: true);

        var pipeline = _mlContext.Transforms.Text.FeaturizeText("Features", nameof(SentimentData.Texto))
            .Append(_mlContext.BinaryClassification.Trainers.SdcaLogisticRegression());

        _model = pipeline.Fit(data);
    }

    public static string Predict(string texto)
    {
        if (_model == null) Train();
        var engine = _mlContext.Model.CreatePredictionEngine<SentimentData, SentimentPrediction>(_model!);
        var result = engine.Predict(new SentimentData { Texto = texto });
        return result.Prediction ? "Positivo" : "Negativo";
    }
}