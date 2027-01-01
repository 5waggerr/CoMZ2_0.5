public class NameId
{
	public class Name2Id
	{
		private static UI_WEAPON_ID m_weapId;

		// 0x147294
		public static UI_WEAPON_ID GetWeapId(string name)
		{
			if (name == "MP5")
			{
				m_weapId = UI_WEAPON_ID.ID_MP5;
			}
			else if (name == "M16")
			{
				m_weapId = UI_WEAPON_ID.ID_M16;
			}
			else if (name == "AK47")
			{
				m_weapId = UI_WEAPON_ID.ID_AK47;
			}
			else if (name == "Gatlin")
			{
				m_weapId = UI_WEAPON_ID.ID_GATLIN;
			}
			else if (name == "Winchester1200")
			{
				m_weapId = UI_WEAPON_ID.ID_WINCHE;
			}
			else if (name == "Xm1014")
			{
				m_weapId = UI_WEAPON_ID.ID_XM1014;
			}
			else if (name == "RPG")
			{
				m_weapId = UI_WEAPON_ID.ID_RPG;
			}
			else if (name == "M16")
			{
				m_weapId = UI_WEAPON_ID.ID_M16;
			}
			else if (name == "PGM")
			{
				m_weapId = UI_WEAPON_ID.ID_PGM;
			}
			else if (name == "44Magnum")
			{
				m_weapId = UI_WEAPON_ID.ID_44MAGNUM;
			}
			else if (name == "Baseball")
			{
				m_weapId = UI_WEAPON_ID.ID_BASEBALL;
			}
			else if (name == "Medicine")
			{
				m_weapId = UI_WEAPON_ID.ID_MEDICINE;
			}
			else if (name == "Shield")
			{
				m_weapId = UI_WEAPON_ID.ID_SHIELD;
			}
			else if (name == "Chainsaw")
			{
				m_weapId = UI_WEAPON_ID.ID_CHAINSAW;
			}
			return m_weapId;
		}
	}

	public class Id2Name
	{
		// 0x147644
		private static string m_weapNam = string.Empty;

		// 0x147690
		public static string GetWeapNam(UI_WEAPON_ID weap_id)
		{
			if (weap_id == UI_WEAPON_ID.ID_MP5)
			{
				m_weapNam = "MP5";
			}
			else if (weap_id == UI_WEAPON_ID.ID_M16)
			{
				m_weapNam = "M16";
			}
			else if (weap_id == UI_WEAPON_ID.ID_AK47)
			{
				m_weapNam = "AK47";
			}
			else if (weap_id == UI_WEAPON_ID.ID_GATLIN)
			{
				m_weapNam = "Gatlin";
			}
			else if (weap_id == UI_WEAPON_ID.ID_WINCHE)
			{
				m_weapNam = "Winchester1200";
			}
			else if (weap_id == UI_WEAPON_ID.ID_XM1014)
			{
				m_weapNam = "Xm1014";
			}
			else if (weap_id == UI_WEAPON_ID.ID_RPG)
			{
				m_weapNam = "RPG";
			}
			else if (weap_id == UI_WEAPON_ID.ID_M16)
			{
				m_weapNam = "M16";
			}
			else if (weap_id == UI_WEAPON_ID.ID_PGM)
			{
				m_weapNam = "PGM";
			}
			else if (weap_id == UI_WEAPON_ID.ID_44MAGNUM)
			{
				m_weapNam = "44Magnum";
			}
			else if (weap_id == UI_WEAPON_ID.ID_BASEBALL)
			{
				m_weapNam = "Baseball";
			}
			else if (weap_id == UI_WEAPON_ID.ID_MEDICINE)
			{
				m_weapNam = "Medicine";
			}
			else if (weap_id == UI_WEAPON_ID.ID_SHIELD)
			{
				m_weapNam = "Shield";
			}
			else if (weap_id == UI_WEAPON_ID.ID_CHAINSAW)
			{
				m_weapNam = "Chainsaw";
			}
			return m_weapNam;
		}
	}
}
