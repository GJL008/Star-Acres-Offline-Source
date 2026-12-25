public class JingleClipPair
{
	public JingleClips main;

	public JingleClips fall_back;

	public bool is_builtin;

	public int version;

	public static JingleClipPair[] TABLE = new JingleClipPair[6]
	{
		new JingleClipPair(JingleClips.JIN000, JingleClips.JIN000, true),
		new JingleClipPair(JingleClips.JIN001, JingleClips.JIN001, true),
		new JingleClipPair(JingleClips.JIN002, JingleClips.JIN002, true),
		new JingleClipPair(JingleClips.JIN000_DL, JingleClips.JIN000_DL, false),
		new JingleClipPair(JingleClips.JIN001_DL, JingleClips.JIN001_DL, false),
		new JingleClipPair(JingleClips.JIN002_DL, JingleClips.JIN002_DL, false)
	};

	public JingleClipPair(JingleClips _main, JingleClips _fallback, bool builtin)
	{
		main = _main;
		fall_back = _fallback;
		is_builtin = builtin;
		version = 0;
	}
}
