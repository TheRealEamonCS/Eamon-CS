
// Engine.cs

// Copyright (c) 2014+ by Michael Penner.  All rights reserved.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Text;
using Eamon;
using Eamon.Framework;
using Eamon.Framework.Primitive.Enums;
using static TheZyphurRiverventure.Game.Plugin.Globals;

namespace TheZyphurRiverventure.Game.Plugin
{
	public class Engine : EamonRT.Game.Plugin.Engine, Framework.Plugin.IEngine
	{
		StringBuilder Framework.Plugin.IEngine.Buf { get; set; }

		StringBuilder Framework.Plugin.IEngine.Buf01 { get; set; }

		public override RetCode LoadPluginClassMappings()
		{
			RetCode rc;

			rc = base.LoadPluginClassMappings();

			if (rc != RetCode.Success)
			{
				goto Cleanup;
			}

			rc = LoadPluginClassMappings01(Assembly.GetExecutingAssembly());

		Cleanup:

			return rc;
		}

		public override void PrintMonsterEmotes(IMonster monster, bool friendSmile = true)
		{
			Debug.Assert(monster != null);

			var rl = RollDice(1, 100, 0);

			// Crab

			if (monster.Uid == 5)
			{
				Out.Write("{0}{1} {2} at you.", Environment.NewLine, monster.GetTheName(true), rl > 50 ? "hisses" : "clicks");
			}

			// Dragon

			else if (monster.Uid == 6)
			{
				Out.Write("{0}{1} {2} at you.", Environment.NewLine, monster.GetTheName(true), rl > 66 ? "roars" : rl > 33 ? "hisses" : "growls");
			}

			// Roc

			else if (monster.Uid == 8)
			{
				Out.Write("{0}{1} {2} at you.", Environment.NewLine, monster.GetTheName(true), rl > 50 ? "squawks" : "screeches");
			}

			// Dog

			else if (monster.Uid == 13 && monster.Reaction != Friendliness.Neutral)
			{
				Out.Write("{0}{1} {2} at you.", Environment.NewLine, monster.GetTheName(true), monster.Reaction == Friendliness.Friend ? "wags its tail" : "growls");
			}
			else
			{
				base.PrintMonsterEmotes(monster, friendSmile);
			}
		}

		public override void InitRooms()
		{
			base.InitRooms();

			MacroFuncs.Add(1, () =>
			{
				var result = gGameState != null && gGameState.BT == 1 ? " the boat, but you don't notice any damage" : " your feet";

				return result;
			});

			MacroFuncs.Add(2, () =>
			{
				var result = gGameState != null && gGameState.BT == 1 ? "Your boat " : "You ";

				return result;
			});

			MacroFuncs.Add(3, () =>
			{
				var result = gGameState != null && gGameState.BT == 1 ? " the boat" : " you";

				return result;
			});
		}

		public override void InitArtifacts()
		{
			base.InitArtifacts();

			MacroFuncs.Add(4, () =>
			{
				return GameState != null && GameState.Ls == 21 ? "a lit" : "an unlit";
			});

			var synonyms = new Dictionary<long, string[]>()
			{
				{ 1, new string[] { "sword" } },
				{ 6, new string[] { "ball + chain", "ball with chain", "ball", "chain" } },
				{ 7, new string[] { "odd shaped stone", "odd stone", "stone", "rock", "rock monster", "jewel" } },
				{ 8, new string[] { "blue potion", "bottle", "potion" } },
				{ 9, new string[] { "red potion", "bottle", "potion" } },
				{ 10, new string[] { "clear potion", "bottle", "potion" } },
				{ 12, new string[] { "chest" } },
				{ 13, new string[] { "ancient coins", "gold coins", "gold", "coins" } },
				{ 14, new string[] { "lamp" } },
				{ 17, new string[] { "herb" } },
				{ 18, new string[] { "robes" } },
				{ 19, new string[] { "leather sack", "bag", "sack" } },
				{ 20, new string[] { "necklace" } },
				{ 38, new string[] { "green potion", "bottle", "potion" } },
			};

			foreach (var synonym in synonyms)
			{
				CreateArtifactSynonyms(synonym.Key, synonym.Value);
			}
		}

		public override void InitMonsters()
		{
			base.InitMonsters();

			var synonyms = new Dictionary<long, string[]>()
			{
				{ 2, new string[] { "worshipper" } },
				{ 3, new string[] { "Cerebus" } },
				{ 8, new string[] { "bird" } },
				{ 9, new string[] { "Axom" } },
				{ 10, new string[] { "prisoner 13", "prisoner #13" } },
				{ 11, new string[] { "Warrior" } },
				{ 12, new string[] { "Warrior" } },
				{ 14, new string[] { "monster" } },
			};

			foreach (var synonym in synonyms)
			{
				CreateMonsterSynonyms(synonym.Key, synonym.Value);
			}

			// Force skilled wielder weapon damage adjustment

			foreach (var artifact in ADB.Records)
			{
				artifact.Location = artifact.Location;
			}
		}

		public Engine()
		{
			((Framework.Plugin.IEngine)this).Buf = new StringBuilder(BufSize);

			((Framework.Plugin.IEngine)this).Buf01 = new StringBuilder(BufSize);

			PushRulesetVersion(5);

			PoundCharPolicy = PoundCharPolicy.None;
		}
	}
}
