using System;
using System.IO;
using System.Collections.Generic;
using Newtonsoft.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json.Linq;

namespace Minecraft_Recipe_Change
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        //[STAThread]
        static void Main()
        {
            //Application.EnableVisualStyles();
            //Application.SetCompatibleTextRenderingDefault(false);
            //Application.Run(new Form1());
            MakeStairRecipes();
            MakeSlabRecipes();
            MakeFenceRecipes();
            MakeFenceGateRecipes();
            MakeWallRecipes();
            MakeCarpetRecipes();
            MakeDoorRecipes();
            MakePressurePlateRecipes();
            MakeCampfireRecipes();
            MakeButtonRecipes();
            MakeLeverRecipes();

            // does not add fireplace, button, lever, or pressure plate recipes

        }

        public static string recipes_location = @"C:\Users\mothp\AppData\Roaming\.minecraft\versions\26.3\26.3\data\minecraft\recipe";
        public static void MakeWallRecipes()
        {

            string[] files = Directory.GetFiles(recipes_location);

            List<string> recipe_file_names = new List<string>();
            foreach (string f in files)
            {
                if (!f.Contains("\\dye_") && f.Contains("_wall") && !f.Contains("_wall_"))
                    recipe_file_names.Add(f);
            }

            foreach (string f in recipe_file_names)
            {
                string name = f.Remove(0, f.LastIndexOf("\\")+1);
                name = name.Remove(name.IndexOf("."));
                string json = File.ReadAllText(f);
                JObject root = JObject.Parse(json);
                var pattern = (JArray)root["pattern"];
                pattern[0] = "#";
                pattern[1] = "#";
                var result = (JObject)root["result"];
                result["count"] = 2;

                File.WriteAllText(@"C:\CODING OUTPUT\minecraft\recipe\" + name + ".json", root.ToString()); //overrides mc
                shapeless_uncraft(name, root, 1); //
            }
        }


        public static void MakeFenceGateRecipes()
        {

            string[] files = Directory.GetFiles(recipes_location);

            List<string> recipe_file_names = new List<string>();
            foreach (string f in files)
            {
                if (!f.Contains("\\dye_") && f.Contains("_fence_gate") && !f.Contains("_fence_gate_"))
                    recipe_file_names.Add(f);
            }

            foreach (string f in recipe_file_names)
            {
                string name = f.Remove(0, f.LastIndexOf("\\")+1);
                name = name.Remove(name.IndexOf("."));
                string json = File.ReadAllText(f);
                JObject root = JObject.Parse(json);
                var pattern = (JArray)root["pattern"];
                pattern[0] = "#W";
                pattern[1] = "W#";
                var result = (JObject)root["result"];
                result["count"] = 1;

                File.WriteAllText(@"C:\CODING OUTPUT\minecraft\recipe\" + name + ".json", root.ToString()); 
                shapeless_uncraft(name, root, 1, 1, "", "W");
            }
        }
        public static void MakeFenceRecipes()
        {

            string[] files = Directory.GetFiles(recipes_location);

            List<string> recipe_file_names = new List<string>();
            foreach (string f in files)
            {
                if (!f.Contains("\\dye_") && f.Contains("_fence") && !f.Contains("_fence_"))
                    recipe_file_names.Add(f);
            }

            foreach (string f in recipe_file_names)
            {
                string name = f.Remove(0, f.LastIndexOf("\\")+1);
                name = name.Remove(name.IndexOf("."));
                string json = File.ReadAllText(f);
                JObject root = JObject.Parse(json);
                var pattern = (JArray)root["pattern"];
                pattern[0] = "W#";
                pattern[1] = "W#";
                var result = (JObject)root["result"];
                result["count"] = 4;

                File.WriteAllText(@"C:\CODING OUTPUT\minecraft\recipe\" + name + ".json", root.ToString());
                shapeless_uncraft(name, root, 1, 2,"","W");
            }
        }
        public static void MakeStairRecipes()
        {

            string[] files = Directory.GetFiles(recipes_location);

            List<string> recipe_file_names = new List<string>();
            foreach (string f in files)
            {
                if (!f.Contains("\\dye_") && f.Contains("_stairs") && !f.Contains("_stairs_"))
                    recipe_file_names.Add(f);
            }

            foreach (string f in recipe_file_names)
            {
                string name = f.Remove(0, f.LastIndexOf("\\")+1);
                name = name = name.Remove(name.IndexOf("."));
                string json = File.ReadAllText(f);
                JObject root = JObject.Parse(json);
                var pattern = (JArray)root["pattern"];
                pattern[0] = "# ";
                pattern[1] = "##";
                pattern.RemoveAt(2); //removes "x,x,x" final line
                var result = (JObject)root["result"];
                result["count"] = 3;

                File.WriteAllText(@"C:\CODING OUTPUT\minecraft\recipe\" + name + ".json", root.ToString());
                shapeless_uncraft(name, root, 1);
            }
        }
        public static void MakeSlabRecipes()
        {

            string[] files = Directory.GetFiles(recipes_location);

            List<string> recipe_file_names = new List<string>();
            foreach (string f in files)
            {
                if (!f.Contains("\\dye_") && f.Contains("_slab") && !f.Contains("_slab_"))
                    recipe_file_names.Add(f);
            }

            foreach (string f in recipe_file_names)
            {
                string name = f.Remove(0, f.LastIndexOf("\\")+1);
                name = name.Remove(name.IndexOf("."));
                string json = File.ReadAllText(f);
                JObject root = JObject.Parse(json);
                var pattern = (JArray)root["pattern"];
                pattern[0] = "##";
                var result = (JObject)root["result"];
                result["count"] = 4;

                File.WriteAllText(@"C:\CODING OUTPUT\minecraft\recipe\" + name + ".json", root.ToString());
                //Slabs already have uncraft in matcha/recipe/crafting
            }
        }

        public static void MakeCarpetRecipes()
        {

            string[] files = Directory.GetFiles(recipes_location);

            List<string> recipe_file_names = new List<string>();
            foreach (string f in files)
            {
                if (!f.Contains("\\dye_") && f.Contains("_carpet") && !f.Contains("_carpet_") && !f.Contains("moss_carpet"))
                    recipe_file_names.Add(f);
            }

            foreach (string f in recipe_file_names)
            {
                string name = f.Remove(0, f.LastIndexOf("\\")+1);
                name = name.Remove(name.IndexOf("."));
                string json = File.ReadAllText(f);
                JObject root = JObject.Parse(json);
                var key = (JObject)root["key"];
                string curMaterialId = (string)key["#"];
                key["#"] = curMaterialId + "_slab";
                var result = (JObject)root["result"];
                result["count"] = 4;

                File.WriteAllText(@"C:\CODING OUTPUT\matcha\recipe\crafting\" + name + ".json", root.ToString()); //override matchas recipes
                tall_uncraft(name, root, 1); //new 2 carpet to slab recipe

                var pattern = (JArray)root["pattern"];
                pattern[0] = "# ";
                pattern.Add("# ");

                string matName = curMaterialId.Remove(0, curMaterialId.IndexOf(":")+1);

                result["id"] = curMaterialId;
                result["count"] = 1;

                File.WriteAllText(@"C:\CODING OUTPUT\matcha\recipe\crafting\" + matName + "_from_"+ matName + "_slabs.json", root.ToString()); //replaces matchas slab to block (only for wool) to not be shapeless.


            }
        }
        public static void MakeDoorRecipes()
        {
            string[] files = Directory.GetFiles(recipes_location);

            List<string> recipe_file_names = new List<string>();
            foreach (string f in files)
            {
                if (!f.Contains("\\dye_") && f.Contains("_door") && !f.Contains("_door_") && !f.Contains("copper_") && !f.Contains("iron_") && !f.Contains("gold_") && !f.Contains("diamond_"))
                    recipe_file_names.Add(f);
            }

            foreach (string f in recipe_file_names)
            {
                string name = f.Remove(0, f.LastIndexOf("\\")+1);
                name = name.Remove(name.IndexOf("."));
                string json = File.ReadAllText(f);
                JObject root = JObject.Parse(json);
                var result = (JObject)root["result"];
                result["count"] = 1;

                File.WriteAllText(@"C:\CODING OUTPUT\minecraft\recipe\" + name + ".json", root.ToString());
                shapeless_uncraft(name, root, 2);
            }
        }

        public static void MakePressurePlateRecipes()
        {
            string[] files = Directory.GetFiles(recipes_location);

            List<string> recipe_file_names = new List<string>();
            foreach (string f in files)
            {
                if (!f.Contains("\\dye_") && f.Contains("_pressure_plate") && !f.Contains("_pressure_plate_"))
                    recipe_file_names.Add(f);
            }

            foreach (string f in recipe_file_names)
            {
                string name = f.Remove(0, f.LastIndexOf("\\")+1);
                name = name.Remove(name.IndexOf("."));
                string json = File.ReadAllText(f);
                JObject root = JObject.Parse(json);
                var key = (JObject)root["key"];
                key.Add(new JProperty("C"));
                key["C"] = "minecraft:redstone";
                var pattern = (JArray)root["pattern"];
                pattern.Add("C ");//""nameof(key.First);



                File.WriteAllText(@"C:\CODING OUTPUT\minecraft\recipe\" + name + ".json", root.ToString());
            }
        }

        public static void MakeCampfireRecipes()
        {
            string[] files = Directory.GetFiles(recipes_location);

            List<string> recipe_file_names = new List<string>();
            foreach (string f in files)
            {
                if (!f.Contains("\\dye_") && f.EndsWith("campfire.json") && !f.Contains("_campfire"))
                    recipe_file_names.Add(f);
            }

            foreach (string f in recipe_file_names)
            {
                string name = f.Remove(0, f.LastIndexOf("\\")+1);
                name = name.Remove(name.IndexOf("."));
                string json = File.ReadAllText(f);
                JObject root = JObject.Parse(json);
                var key = (JObject)root["key"];
                key.Remove("C");
                //root.Add("group", "campfire");
                //root["key"]["L"] = new JArray();
                JArray pattern = (JArray)root["pattern"];
                pattern[0] = "SS";
                pattern[1] = "LL";
                pattern.RemoveAt(2);
                //JArray L = (JArray)root["key"]["L"];
                //L.Add("#minecraft:logs");
                //L.Add("minecraft:dead_bush");

                File.WriteAllText(@"C:\CODING OUTPUT\matcha\recipe\crafting\" + name + ".json", root.ToString());

                root["key"]["L"] = "minecraft:dead_bush";

                File.WriteAllText(@"C:\CODING OUTPUT\matcha\recipe\crafting\" + name + "_from_deadbush.json", root.ToString());
            }
        }


        public static void MakeButtonRecipes()
        {
            string[] files = Directory.GetFiles(recipes_location);

            List<string> recipe_file_names = new List<string>();
            foreach (string f in files)
            {
                if (!f.Contains("\\dye_") && f.EndsWith("_button.json"))
                    recipe_file_names.Add(f);
            }

            foreach (string f in recipe_file_names)
            {
                string name = f.Remove(0, f.LastIndexOf("\\")+1);
                name = name.Remove(name.IndexOf("."));
                string json = File.ReadAllText(f);
                JObject root = JObject.Parse(json);
                var ingredients = (JArray)root["ingredients"];
                ingredients.Insert(0, "minecraft:redstone");

                File.WriteAllText(@"C:\CODING OUTPUT\minecraft\recipe\" + name + ".json", root.ToString());
            }
        }
        public static void MakeLeverRecipes()
        {
            string[] files = Directory.GetFiles(recipes_location);

            List<string> recipe_file_names = new List<string>();
            foreach (string f in files)
            {
                if (!f.Contains("\\dye_") && f.EndsWith("lever.json"))
                    recipe_file_names.Add(f);
            }

            foreach (string f in recipe_file_names)
            {
                string name = f.Remove(0, f.LastIndexOf("\\")+1);
                name = name.Remove(name.IndexOf("."));
                string json = File.ReadAllText(f);
                JObject root = JObject.Parse(json);
                var key = (JObject)root["key"];
                key.Add(new JProperty("C"));
                key["#"] = "minecraft:stone";
                key["C"] = "minecraft:redstone";
                var pattern = (JArray)root["pattern"];
                pattern[0] = " X";
                pattern[1] = "C#";
                File.WriteAllText(@"C:\CODING OUTPUT\minecraft\recipe\" + name + ".json", root.ToString());
            }
        }

        public static void shapeless_uncraft(string name, JObject root, int count, int ingredient_count = 1, string override_ingredient_key = "", string override_ingredient_index = "")
        {
            var result_id = (string)root["result"]["id"];
            string ingredientKey = "";
            var ik = (JToken)root["key"]["#"];
            var t = ik.Type;
            if(override_ingredient_key != "")
            {
                ingredientKey = override_ingredient_key;
            }
            else if (override_ingredient_index != "")
            {
                ingredientKey = (string)root["key"][override_ingredient_index];
            }
            else if (t == JTokenType.Array)
            {
                ingredientKey = (string)root["key"]["#"][0];
            }
            else {
                ingredientKey = (string)root["key"]["#"];
            }
            string group = (string)root["group"] + "_uncraft"; //not accually used dont worry
            shapeless_uncraft(name, group, result_id, ingredientKey, count, ingredient_count); //reversed result and ingrdient
        }
        public static void shapeless_uncraft(string name, string group, string ingredient_key, string result_id, int count, int ingredient_count = 1)
        {
            string json = File.ReadAllText(recipes_location + "\\bone_meal.json");
            JObject root = JObject.Parse(json);
            var ingredients = (JArray)root["ingredients"];
            for (int i = 0; i < ingredient_count; i++)
            {
                if (i > 0)
                {
                    ingredients.Add(ingredient_key);
                }
                else {
                    ingredients[i] = ingredient_key;
                }
            }
            //root["group"] = group; //nah
            root["group"] = result_id.Remove(0,result_id.IndexOf(":"));
            var result = (JObject)root["result"];
            result["count"] = count;
            result["id"] = result_id;

            File.WriteAllText(@"C:\CODING OUTPUT\matcha\recipe\crafting\" + name + "_uncraft.json", root.ToString());
        }
        public static void tall_uncraft(string name, JObject root, int count)
        {
            var result_id = (string)root["result"]["id"];
            string ingredientKey = (string)root["key"]["#"];
            string group = (string)root["group"] + "_uncraft";
            tall_uncraft(name, group, result_id, ingredientKey, count);  //reversed result and ingrdient
        }

        public static void tall_uncraft(string name, string group, string ingredient_key, string result_id, int count)
        {
            string json = File.ReadAllText(recipes_location + "\\stick.json");
            JObject root = JObject.Parse(json);
            var key = (JObject)root["key"];
            key["#"] = ingredient_key;
            //root["group"] = group; //nah
            root["group"] = result_id.Remove(0, result_id.IndexOf(":"));
            var result = (JObject)root["result"];
            result["count"] = count;
            result["id"] = result_id;

            File.WriteAllText(@"C:\CODING OUTPUT\matcha\recipe\crafting\" + name + "_uncraft.json", root.ToString());
        }
    }
}
