
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System.Diagnostics;
using System.Text;
using TestNovaPoshta;
using Https_Nova_Poshta;
using Https_Nova_Poshta.Data;
using Https_Nova_Poshta.Data.Entities;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;

Console.WriteLine("Будемо відправляти запити на Нову Пошту");

Stopwatch stopWatch = new Stopwatch();
stopWatch.Start();


string? apiKey = Environment.GetEnvironmentVariable("NOVA_POSHTA_API_KEY");
if (string.IsNullOrWhiteSpace(apiKey))
{
    Console.Error.WriteLine("Set the NOVA_POSHTA_API_KEY environment variable before running the app.");
    return;
}

string url = "https://api.novaposhta.ua/v2.0/json/";


HttpClient client = new HttpClient();
//
// //Запит для отримання областей, які є у Новій Пошті
//
// var modelRequest = new AreaPostModel
// {
//     ApiKey = apiKey,
//     ModelName = "Address",
//     CalledMethod = "getSettlementAreas",
//     MethodProperties = new MethodProperties() { }
// };
//
// string json = JsonConvert.SerializeObject(modelRequest,
//     new JsonSerializerSettings
//     {
//         ContractResolver = new CamelCasePropertyNamesContractResolver(),
//         Formatting = Formatting.Indented 
//     });
//
// Console.WriteLine("---Json send NovaPoshta---");
// Console.WriteLine(json);
//
// HttpContent content =  new StringContent(json, Encoding.UTF8, "application/json");
// HttpResponseMessage response = await client.PostAsync(url, content);
//
// NovaPoshtaResponseData<NovaPoshtaArea> result = null;
// if (response.IsSuccessStatusCode)
// {
//     Console.WriteLine("Запит успішний :)");
//     string jsonNovaPoshta = await response.Content.ReadAsStringAsync();
//     //Console.WriteLine("--json NovaPoshta--");
//     //Console.WriteLine(jsonNovaPoshta);
//     result = JsonConvert.DeserializeObject<NovaPoshtaResponseData<NovaPoshtaArea>>(jsonNovaPoshta);
//     Console.WriteLine("Result novaposhta " + result.Success);
//     Console.WriteLine("Кількість областей "+ result.Data.Count());
//     foreach(var item in result.Data)
//     {
//         Console.WriteLine("--------------------------------");
//         Console.WriteLine("AreasCenter: " + item.AreasCenter);
//         Console.WriteLine("Ref: " + item.Ref);
//         Console.WriteLine("Description: " + item.Description);
//         Console.WriteLine("RegionType: " + item.RegionType);
//         Console.WriteLine("--------------------------------");
//     }
// }
// else
// {
//     Console.WriteLine("У нас проблеми Хючтон :(");
// }
//
// stopWatch.Stop();
// // Get the elapsed time as a TimeSpan value.
// TimeSpan ts = stopWatch.Elapsed;
//
// // Format and display the TimeSpan value.
// string elapsedTime = String.Format("{0:00}:{1:00}:{2:00}.{3:00}",
//     ts.Hours, ts.Minutes, ts.Seconds,
//     ts.Milliseconds / 10);
// Console.WriteLine("RunTime " + elapsedTime);
//
// NovaPoshtaDbContext novaPoshtaDb = new NovaPoshtaDbContext();
// novaPoshtaDb.Database.Migrate(); // Накатуємо міграції, якщо БД немає
// if(novaPoshtaDb.Areas.Any() == false)
// {
//     Console.WriteLine("Додаємо області");
//     foreach(var area in result.Data)
//     {
//         var entity = new AreaEntity
//         {
//            AreasCenter = area.AreasCenter,
//            Ref = area.Ref,
//            Description = area.Description,
//         };
//         novaPoshtaDb.Areas.Add(entity);
//         novaPoshtaDb.SaveChanges();
//     }
// }

Console.WriteLine("----------------GET CITIES--------------------");

NovaPoshtaDbContext novaPoshtaDb = new  NovaPoshtaDbContext();
novaPoshtaDb.Database.Migrate();
if (novaPoshtaDb.Cities.Any() == false)
{
    
var modelRequestCities = new AreaPostModel
{
    ApiKey = apiKey,
    ModelName = "Address",
    CalledMethod = "getCities",
    MethodProperties = new MethodProperties() { }
};

string jsonCities = JsonConvert.SerializeObject(modelRequestCities,
    new JsonSerializerSettings
    {
        ContractResolver = new CamelCasePropertyNamesContractResolver(),
        Formatting = Formatting.Indented
    });

Console.WriteLine("---Запит міст сформовано (apiKey приховано)---");

HttpContent contentCities = new StringContent(jsonCities, Encoding.UTF8, "application/json");
HttpResponseMessage responseCities = await client.PostAsync(url, contentCities);

if (responseCities.IsSuccessStatusCode)
{
    Console.WriteLine("Запит успішний :)");
    string jsonNovaPoshta = await responseCities.Content.ReadAsStringAsync();

    // Console.WriteLine("Json data "+ jsonNovaPoshta.Substring(0,1300));

    var resultCities = JsonConvert.DeserializeObject<NovaPoshtaResponseData<NovaPoshtaCity>>(jsonNovaPoshta);
    if (resultCities?.Data == null)
    {
        Console.Error.WriteLine("Не вдалося прочитати список міст з відповіді Нової Пошти.");
        return;
    }

    foreach (var city in resultCities.Data)
    {
        var area = novaPoshtaDb.Areas.SingleOrDefault(x => x.Description == city.AreaDescription);
        if (area != null)
        {
            Console.WriteLine("Область - " + area.Id);
            Console.WriteLine("Область - " + area.Description);
            Console.WriteLine("Місто - " + city.Description);   
            Console.ReadKey();
            var entity = new CityEntity
            {
                AreaId = area.Id,
                Description = city.Description,
                Ref = city.Ref,
            };
            novaPoshtaDb.Cities.Add(entity);
            novaPoshtaDb.SaveChanges();
        }
    }
    
    Console.WriteLine("Кількість  міст " + resultCities.Data.Count());

    if (resultCities.Data.Count() > 0)
    {
        Console.WriteLine("Description " + resultCities.Data[0].Description);
        Console.WriteLine("Ref " + resultCities.Data[0].Ref);
        Console.WriteLine("Area " + resultCities.Data[0].Area);
        Console.WriteLine("AreaDescription " + resultCities.Data[0].AreaDescription);
    }
}
else
{
    Console.WriteLine("У нас проблеми Хючтон :(");
}
 
}
