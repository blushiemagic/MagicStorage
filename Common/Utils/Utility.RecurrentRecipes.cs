using MagicStorage.Common.Systems.RecurrentRecipes;
using Terraria;
using Terraria.ModLoader;

namespace MagicStorage {
	partial class Utility {
		public static bool HasRecursiveRecipe(this Recipe recipe) => recipe.TryGetRecursiveRecipe(out _);

		public static RecursiveRecipe GetRecursiveRecipe(this Recipe recipe) => recipe.TryGetRecursiveRecipe(out RecursiveRecipe recursive) ? recursive : null;

		public static bool TryGetRecursiveRecipe(this Recipe recipe, out RecursiveRecipe recursive)
		{
			// Recipes which consume their own result (for example
			// "1 Soul of Fright + 3 Essence of Darkness -> 3 Soul of Fright") must not
			// run through the recursive simulation.  The simulation puts each craft's
			// output back into the available inventory, so recipes like A -> A or
			// A + D -> 2A can loop until the 9999 craft limit and report phantom stock.
			// Treat these recipes as non-recursive: all top-level callers then fall back
			// to the ordinary single-batch availability, count and crafting paths.
			if (RequiresOwnResult(recipe)) {
				recursive = null;
				return false;
			}

			return RecursiveRecipe.recipeToRecursiveRecipe.TryGetValue(recipe, out recursive);
		}

		internal static bool RequiresOwnResult(Recipe recipe)
		{
			int resultType = recipe.createItem.type;

			foreach (Item ingredient in recipe.requiredItem)
			{
				if (ingredient.type == resultType)
					return true;

				// Match the recipe-group semantics used by vanilla: any item in the same group is interchangeable.
				foreach (int groupId in recipe.acceptedGroups)
				{
					RecipeGroup group = RecipeGroup.recipeGroups[groupId];
					if (group.ContainsItem(resultType) && group.ContainsItem(ingredient.type))
						return true;
				}
			}

			return false;
		}
	}
}
