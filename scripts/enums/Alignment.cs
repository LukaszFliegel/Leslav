// Classic 9-point alignment grid
public enum Alignment
{
	LawfulGood,
	NeutralGood,
	ChaoticGood,
	LawfulNeutral,
	TrueNeutral,
	ChaoticNeutral,
	LawfulEvil,
	NeutralEvil,
	ChaoticEvil,
	Unaligned
}

public static class AlignmentExtensions
{
	public static string ToShortString(this Alignment a) => a switch
	{
		Alignment.LawfulGood => "LG",
		Alignment.NeutralGood => "NG",
		Alignment.ChaoticGood => "CG",
		Alignment.LawfulNeutral => "LN",
		Alignment.TrueNeutral => "N",
		Alignment.ChaoticNeutral => "CN",
		Alignment.LawfulEvil => "LE",
		Alignment.NeutralEvil => "NE",
		Alignment.ChaoticEvil => "CE",
		Alignment.Unaligned => "Unaligned",
		_ => "?"
	};
}
