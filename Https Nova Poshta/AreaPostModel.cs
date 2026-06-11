using TestNovaPoshta;

public class AreaPostModel
{
    public string ApiKey { get; set; } = string.Empty;
    public string ModelName { get; set; } = string.Empty;
    public string CalledMethod { get; set; } = string.Empty;

    public MethodProperties? MethodProperties { get; set; }
}