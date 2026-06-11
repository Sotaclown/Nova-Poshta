
namespace Https_Nova_Poshta;


public class NovaPoshtaResponseData<T>
{
    public bool Success { get; set; }
    public List<T>? Data { get; set; }
}