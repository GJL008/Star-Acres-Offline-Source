using System;
using UnityEngine;

public class LevelController : DataClassBase
{
	[Serializable]
	public class InnerClass
	{
		[SerializeField]
		private int m_Level;

		[SerializeField]
		private int m_Experience;

		[SerializeField]
		private ItemList m_LevelUnLockItem_0;

		[SerializeField]
		private int m_LevelUnLockItemCount_0;

		[SerializeField]
		private ItemList m_LevelUnLockItem_1;

		[SerializeField]
		private int m_LevelUnLockItemCount_1;

		[SerializeField]
		private ItemList m_LevelUnLockItem_2;

		[SerializeField]
		private int m_LevelUnLockItemCount_2;

		[SerializeField]
		private ItemList m_LevelUnLockItem_3;

		[SerializeField]
		private int m_LevelUnLockItemCount_3;

		[SerializeField]
		private ItemList m_LevelUnLockItem_4;

		[SerializeField]
		private int m_LevelUnLockItemCount_4;

		[SerializeField]
		private ItemList m_LevelUnLockItem_5;

		[SerializeField]
		private int m_LevelUnLockItemCount_5;

		[SerializeField]
		private int m_PresentRubyCount;

		[SerializeField]
		private string m_CommentType = "COMMENT0";

		public int Level
		{
			get
			{
				return m_Level;
			}
			set
			{
				m_Level = value;
			}
		}

		public int Experience
		{
			get
			{
				return m_Experience;
			}
			set
			{
				m_Experience = value;
			}
		}

		public ItemList LevelUnLockItem_0
		{
			get
			{
				return m_LevelUnLockItem_0;
			}
			set
			{
				m_LevelUnLockItem_0 = value;
			}
		}

		public int LevelUnLockItemCount_0
		{
			get
			{
				return m_LevelUnLockItemCount_0;
			}
			set
			{
				m_LevelUnLockItemCount_0 = value;
			}
		}

		public ItemList LevelUnLockItem_1
		{
			get
			{
				return m_LevelUnLockItem_1;
			}
			set
			{
				m_LevelUnLockItem_1 = value;
			}
		}

		public int LevelUnLockItemCount_1
		{
			get
			{
				return m_LevelUnLockItemCount_1;
			}
			set
			{
				m_LevelUnLockItemCount_1 = value;
			}
		}

		public ItemList LevelUnLockItem_2
		{
			get
			{
				return m_LevelUnLockItem_2;
			}
			set
			{
				m_LevelUnLockItem_2 = value;
			}
		}

		public int LevelUnLockItemCount_2
		{
			get
			{
				return m_LevelUnLockItemCount_2;
			}
			set
			{
				m_LevelUnLockItemCount_2 = value;
			}
		}

		public ItemList LevelUnLockItem_3
		{
			get
			{
				return m_LevelUnLockItem_3;
			}
			set
			{
				m_LevelUnLockItem_3 = value;
			}
		}

		public int LevelUnLockItemCount_3
		{
			get
			{
				return m_LevelUnLockItemCount_3;
			}
			set
			{
				m_LevelUnLockItemCount_3 = value;
			}
		}

		public ItemList LevelUnLockItem_4
		{
			get
			{
				return m_LevelUnLockItem_4;
			}
			set
			{
				m_LevelUnLockItem_4 = value;
			}
		}

		public int LevelUnLockItemCount_4
		{
			get
			{
				return m_LevelUnLockItemCount_4;
			}
			set
			{
				m_LevelUnLockItemCount_4 = value;
			}
		}

		public ItemList LevelUnLockItem_5
		{
			get
			{
				return m_LevelUnLockItem_5;
			}
			set
			{
				m_LevelUnLockItem_5 = value;
			}
		}

		public int LevelUnLockItemCount_5
		{
			get
			{
				return m_LevelUnLockItemCount_5;
			}
			set
			{
				m_LevelUnLockItemCount_5 = value;
			}
		}

		public int PresentRubyCount
		{
			get
			{
				return m_PresentRubyCount;
			}
			set
			{
				m_PresentRubyCount = value;
			}
		}

		public string CommentType
		{
			get
			{
				return m_CommentType;
			}
			set
			{
				m_CommentType = value;
			}
		}
	}

	[SerializeField]
	private InnerClass[] m_Param;

	public InnerClass[] Param
	{
		get
		{
			return m_Param;
		}
	}
}
