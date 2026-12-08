using GymManagementDAL.Data.Context;
using GymManagementDAL.Entities;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace GymManagementDAL.Data.DataSeeding
{
    public class GymDbContextDataSeeding
    {
        public static bool SeedData(GymDbContext dbContext)
        {
            try
            {
                var HasPlans = dbContext.Plans.Any();
                var HasCategories = dbContext.Categories.Any();
                if (HasPlans && HasCategories)
                {
                    return false;
                }
                if (!HasPlans)
                {
                    var Plans = LoadDatafromJsonFile<Plan>("plans.json");
                    if (Plans.Any()) dbContext.Plans.AddRange(Plans);
                }
                if (!HasCategories)
                {
                    var Categories = LoadDatafromJsonFile<Category>("categories.json");
                    if (Categories.Any()) dbContext.Categories.AddRange(Categories);
                }

                return dbContext.SaveChanges() > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Seedinf Failed : {ex}");
                return false;
            }
        }

        private static List<T> LoadDatafromJsonFile<T> (string fileName)
        {
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot//Files", fileName);
            if (!File.Exists(filePath)) throw new FileNotFoundException();

            string Data = File.ReadAllText(filePath);

            var Options = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true
            };

            return JsonSerializer.Deserialize<List<T>>(Data , Options)?? new List<T>();

        }
    }
}
