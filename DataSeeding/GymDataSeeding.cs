using MVC02.Contexts;
using MVC02.Entities;
using System.Text.Json;

namespace MVC02.DataSeeding
{
    public static class GymDataSeeding
    {
        public static async Task SeedAsync(GymDbContext dbContext, string seedPath, CancellationToken ct = default)
        {
            //Check if table is empty
            if(!dbContext.Plans.Any())
            {
                try
                {
                    //Load data from json file =>> table DB
                    //Load data from json
                    var plans = LoadDataFromJson<Plan>("plans.json", seedPath);

                    dbContext.AddRange(plans);
                    await dbContext.SaveChangesAsync(ct);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }    
        }

        public static IEnumerable<T> LoadDataFromJson<T>(string fileName, string folderPath)
        {
            var filePath = Path.Combine(folderPath, fileName);
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException("Seeding Failed");
            }

            //Read file
            var jsonData = File.ReadAllText(filePath);
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            //Convert from json => collection 
            return JsonSerializer.Deserialize<IEnumerable<T>>(jsonData) ?? [];
        }
    }
}
