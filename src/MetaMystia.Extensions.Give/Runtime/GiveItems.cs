// SPDX-License-Identifier: AGPL-3.0-only
using GameData.Core.Collections;
using GameData.CoreLanguage.Collections;
using GameData.RunTime.Common;

using Il2CppInterop.Runtime.InteropTypes;

namespace MetaMystia.Extensions.Give;

internal readonly record struct GiveItem(string Category, int Id, string Name);

internal static class GiveItems
{
    internal static readonly string[] Categories = GiveArguments.Categories;

    internal static bool Ready => DataBaseCore.Ingredients != null && DataBaseCore.Beverages != null
        && DataBaseCore.Foods != null && DataBaseLanguage.Ingredients != null
        && DataBaseLanguage.Beverages != null && DataBaseLanguage.Foods != null;

    internal static bool StorageReady => RunTimeStorage.Ingredients != null
        && RunTimeStorage.Beverages != null && RunTimeStorage.Foods != null;

    internal static List<GiveItem> All(string? category = null)
    {
        var items = new List<GiveItem>();
        if (!Ready)
            return items;
        foreach (string kind in Categories)
        {
            if (category != null && !kind.Equals(category, StringComparison.OrdinalIgnoreCase))
                continue;
            var ids = kind switch
            {
                "ingredient" => DataBaseCore.GetAllEffectiveIngredients(),
                "beverage" => DataBaseCore.GetAllBeverages(),
                _ => DataBaseCore.GetAllFoods()
            };
            var idList = new Il2CppSystem.Collections.Generic.List<int>(ids);
            for (int index = 0; index < idList.Count; index++)
            {
                int id = idList[index];
                var language = kind switch
                {
                    "ingredient" => DataBaseLanguage.GetIngredientLang(id),
                    "beverage" => DataBaseLanguage.GetBeverageLang(id),
                    _ => DataBaseLanguage.GetFoodLang(id)
                };
                if (language != null && !string.IsNullOrWhiteSpace(language.Name))
                    items.Add(new GiveItem(kind, id, language.Name));
            }
        }
        return items.OrderBy(item => item.Id).ThenBy(item => item.Category).ToList();
    }

    internal static int Count(GiveItem item)
    {
        if (item.Category == "ingredient")
            return RunTimeStorage.GetIngredientCountById(item.Id);
        if (item.Category == "food")
            return RunTimeStorage.GetFoodCountById(item.Id);
        foreach (var beverage in RunTimeStorage.GetAllBeverages())
            if (beverage.Key != null && beverage.Key.Id == item.Id)
                return beverage.Value;
        return RunTimeStorage.GetBeverageCountById(item.Id);
    }

    internal static void Change(GiveItem item, int delta)
    {
        var ids = new Il2CppSystem.Collections.Generic.List<int>();
        for (int i = 0; i < Math.Abs(delta); i++)
            ids.Add(item.Id);
        var values = ids.Cast<Il2CppSystem.Collections.Generic.IEnumerable<int>>();
        if (delta > 0)
        {
            switch (item.Category)
            {
                case "ingredient":
                    RunTimeStorage.IngredientInRange(values, false);
                    break;
                case "beverage":
                    RunTimeStorage.BeverageInRange(values, false);
                    break;
                default:
                    RunTimeStorage.FoodInRange(values, false);
                    break;
            }
        }
        else if (delta < 0)
        {
            switch (item.Category)
            {
                case "ingredient":
                    RunTimeStorage.IngredientOutRange(values, false);
                    break;
                case "beverage":
                    RunTimeStorage.BeverageOutRange(values, false);
                    break;
                default:
                    RunTimeStorage.FoodOutRange(values, false);
                    break;
            }
        }
    }
}
