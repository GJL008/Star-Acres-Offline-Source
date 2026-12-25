public static class AccessoryPartUtil
{
	public static AccessoryPart GetMainPart(AccessoryPart parts)
	{
		if (IsHeadContain(parts))
		{
			return AccessoryPart.HEAD;
		}
		if (IsEyeContain(parts))
		{
			return AccessoryPart.EYE;
		}
		if (IsMouthContain(parts))
		{
			return AccessoryPart.MOUTH;
		}
		if (IsBodyUpContain(parts))
		{
			return AccessoryPart.BODYUP;
		}
		if (IsBodyDownContain(parts))
		{
			return AccessoryPart.BODYDOWN;
		}
		return AccessoryPart.NONE;
	}

	public static bool IsHeadContain(AccessoryPart part)
	{
		return (part & AccessoryPart.HEAD) == AccessoryPart.HEAD;
	}

	public static bool IsEyeContain(AccessoryPart part)
	{
		return (part & AccessoryPart.EYE) == AccessoryPart.EYE;
	}

	public static bool IsMouthContain(AccessoryPart part)
	{
		return (part & AccessoryPart.MOUTH) == AccessoryPart.MOUTH;
	}

	public static bool IsBodyUpContain(AccessoryPart part)
	{
		return (part & AccessoryPart.BODYUP) == AccessoryPart.BODYUP;
	}

	public static bool IsBodyDownContain(AccessoryPart part)
	{
		return (part & AccessoryPart.BODYDOWN) == AccessoryPart.BODYDOWN;
	}
}
