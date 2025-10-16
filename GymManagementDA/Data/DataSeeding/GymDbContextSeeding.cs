using GymManagementDA.Data.Context;
using GymManagementDA.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace GymManagementDA.Data.DataSeeding
{
    public static class GymDbContextSeeding
    {
        public static bool IsSeeded(GymMagementDbContext _dbContext)
        {
            var hasPlan=_dbContext.Plans.Any();
            var hasCategory = _dbContext.Categories.Any();
            if (hasPlan && hasCategory) return false;
            if(!hasPlan)
            {
                var plans = loadingData<Plan>("plans.json");
                _dbContext.Plans.AddRange(plans);
            }
            if(!hasCategory)
            {
                var categories = loadingData<Category>("categories.json");
                _dbContext.Categories.AddRange(categories);
            }
             return _dbContext.SaveChanges()>0;


        }



        private static List<T> loadingData<T>(string fileName)
        {
            var FilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Data", fileName);
            if (!File.Exists(FilePath))
            {
                throw new FileNotFoundException("The specified file was not found.", FilePath);
            }
            var jsonData = File.ReadAllText(FilePath);
            var option = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
            };
            return JsonSerializer.Deserialize<List<T>>(jsonData, option) ?? new List<T>();
        } 
    }
}
