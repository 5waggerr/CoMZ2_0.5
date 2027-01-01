namespace CoMZ2
{
	public class GameDefine
	{
		public const string GAME_SAVE_FILE = "CoMZ2.save";

		public const string GAME_SAVE_DAILY_FILE = "CoMZ2Daily.save";

		public const int EQUIPMENT_NUM = 1;

		public const float CAMERA_ZOOM_SPEED = 120f;

		public const float MAX_SENSITIVITY_MOBILE = 1f;

		public const float MAX_SENSITIVITY_STANDLONE = 50f;

		public const string TAG_PLAYER_SPAWN = "Player_Spawn";

		public const string TAG_WAY_POINT = "WayPoint";

		public const string TAG_ZOMBIE_NEST = "Zombie_Nest";

		public const string TAG_ZOMBIE_GRAVE = "Zombie_Grave";

		public const string TAG_MAP_MISSION_TAG = "Map_Mission_Tag";

		public const string TAG_NPC_CONVOY_SPAWN = "Npc_Convoy_Spawn";

		public const string TAG_NPC_CONVOY_HOME = "Npc_Convoy_Home";

		public const string TAG_NPC_RES_SPAWN = "Npc_Res_Spawn";

		public const string TAG_NPC_RES_RESOURCE = "Npc_Res_Resource";

		public const string TAG_NPC_RES_HOME = "Npc_Res_Home";

		public const string TAG_ZOMBIE_BOSS = "Zombie_Boss";

		public const string TAG_WOOD_BOX = "Wood_Box";

		public const int MISSION_ENEMY_LIMIT = 8;

		public const int DAILY_MISSION_FREE_LIMIT = 1;

		public const int DAILY_MISSION_COUNT_LIMIT = 2;

		public const int WEAPON_BULLET_COUNT_LIMIT = 9999;

		public const int USER_MONEY_LIMIT = 99999999;

		public static bool IS_EDITOR_MODE;
	}
}
