using System.Collections.Generic;
using Koito.Common.Enum;
using Koito.GameConfig;
using UnityEditor.PackageManager.Requests;

namespace Koito.Manager
{
    public class ConfigManager : MonoSingleton<ConfigManager>
    {
        private ConfigHelper<ItemConfig> _itemConfigHelper;

        public ConfigHelper<ItemConfig> ItemConfigHelper
        {
            get
            {
                if (_itemConfigHelper == null)
                {
                    var rawItems = new List<ItemConfig>();
                    {
                        new ItemConfig(1, EnumItemType.Drink, "juice_orange", "Assets/Sprite/drink/juice_orange.png");
                        new ItemConfig(2, EnumItemType.Drink, "milk_carton", "Assets/Sprite/drink/milk_carton.png");
                        new ItemConfig(3, EnumItemType.Drink, "soda_bottle", "Assets/Sprite/drink/soda_bottle.png");
                        new ItemConfig(4, EnumItemType.Drink, "soda_can_apple",
                            "Assets/Sprite/drink/soda_can_apple.png");
                        new ItemConfig(5, EnumItemType.Drink, "soda_can_grape",
                            "Assets/Sprite/drink/soda_can_grape.png");
                        new ItemConfig(6, EnumItemType.Drink, "soda_can_orange",
                            "Assets/Sprite/drink/soda_can_orange.png");
                        new ItemConfig(7, EnumItemType.Drink, "soda_glass", "Assets/Sprite/drink/soda_glass.png");
                        new ItemConfig(8, EnumItemType.Drink, "strawberry_smoothie",
                            "Assets/Sprite/drink/strawberry_smoothie.png");
                        new ItemConfig(9, EnumItemType.Drink, "water_mug", "Assets/Sprite/drink/water_mug.png");
                    };
                    
                    _itemConfigHelper = new ConfigHelper<ItemConfig>(rawItems);
                }

                return _itemConfigHelper;
            }
        }
    }
}