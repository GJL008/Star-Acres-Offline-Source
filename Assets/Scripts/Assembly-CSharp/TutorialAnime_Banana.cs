public class TutorialAnime_Banana : TutorialAnimeBase
{
	private void Action()
	{
		EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.Seeding);
	}
}
