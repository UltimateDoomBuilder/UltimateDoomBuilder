namespace CodeImp.DoomBuilder.Rendering
{
	public enum ModelRenderMode
	{
		NONE,
		SELECTION,
		ACTIVE_THINGS_FILTER,
		ALL,
	}

	public enum LightRenderMode
	{
		NONE,
		ALL,
		ALL_ANIMATED,
	}

	public enum ThingRenderMode
	{
		NORMAL,
		MODEL,
		VOXEL,
		WALLSPRITE,
		FLATSPRITE,
	}

	public enum EventLinesRenderMode //Adding new enum to define the three states for showing event lines
	{
		NONE = 0,
		HIGHLIGHT = 1,
		SELECTION = 2,
	}

	// is it ok for it to be here?
	public enum ThingRenderStyle
	{
		DEFAULT = 0,
		SHADED = 1,
		SHADOW = 2,
		FUZZY = 3,
		SUBTRACTIVE = 4,
		COLORADD = 5,
		COLORBLEND = 6,
		MULTIPLY = 7,
		INVERSEMULTIPLY = 8
	}
}
