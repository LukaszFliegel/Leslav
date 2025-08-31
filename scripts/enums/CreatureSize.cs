// Enum for creature size categories
public enum CreatureSize
{
	Tiny,
	Small,
	Medium,
	Large,
	Huge,
	Gargantuan
}

public static class CreatureSizeExtensions
{
	// Returns squares per side (Tiny treated as 1 for footprint simplicity)
	public static int SquaresPerSide(this CreatureSize size) => size switch
	{
		CreatureSize.Large => 2,
		CreatureSize.Huge => 3,
		CreatureSize.Gargantuan => 4,
		_ => 1
	};

	public static float FootprintSquares(this CreatureSize size) => size.SquaresPerSide();
}
