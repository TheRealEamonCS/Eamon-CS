
// Monster.cs

// Copyright (c) 2014+ by Michael Penner.  All rights reserved.

using System;
using System.Diagnostics;
using System.Text;
using Eamon.Framework;
using Eamon.Game.Attributes;
using static TheZyphurRiverventure.Game.Plugin.Globals;

namespace TheZyphurRiverventure.Game
{
	[ClassMappings]
	public class Monster : Eamon.Game.Monster, IMonster
	{
		public override bool CanMoveToRoomUid(long roomUid, bool fleeing)
		{
			// Cetus

			if (Uid == 4)
			{
				return !fleeing || (roomUid >= 2 && roomUid <= 20) ? base.CanMoveToRoomUid(roomUid, fleeing) : false;
			}

			// Rock monster

			else
			{
				return !fleeing || Uid != 14 ? base.CanMoveToRoomUid(roomUid, fleeing) : false;
			}
		}

		public override void AddHealthStatus(StringBuilder buf, bool appendNewLine = true)
		{
			string result = null;

			if (buf == null)
			{
				// PrintError

				goto Cleanup;
			}

			// Rock monster

			if (Uid == 14)
			{
				var index = gEngine.GetMonsterHealthStatusIndex(Hardiness, DmgTaken);

				if (index > 5)
				{
					result = "pulverized to dust!";
				}
				else if (index == 5)
				{
					result = "disintegrating.";
				}
				else if (index == 4)
				{
					result = "crumbling.";
				}
				else if (index == 3)
				{
					result = "badly cracking.";
				}
				else if (index == 2)
				{
					result = "cracking.";
				}
				else if (index == 1)
				{
					result = "lightly chipped.";
				}
				else if (index < 1)
				{
					result = "in perfect shape.";
				}

				Debug.Assert(result != null);

				buf.AppendFormat("{0}{1}", result, appendNewLine ? Environment.NewLine : "");
			}
			else
			{
				base.AddHealthStatus(buf, appendNewLine);
			}

		Cleanup:

			;
		}

		public override string[] GetNaturalAttackDescs()
		{
			// Cetus

			return Uid == 4 ? new string[] { "bite{0} at", "dart{0} at", "lashes at" } :

				// Crab

				Uid == 5 ? new string[] { "bite{0} at", "snap{0} at", "lunge{0} at" } :

				// Roc

				Uid == 8 ? new string[] { "snap{0} at", "claw{0} at", "dive{0} at" } :

				// Rock monster

				Uid == 14 ? new string[] { "charge{0} at", "swing{0} at", "pummel{0} at", "bashes at" } :

				base.GetNaturalAttackDescs();
		}

		public override string GetArmorDescString()
		{
			var armorDesc = base.GetArmorDescString();

			if (IsInRoomLit())
			{
				// Cerberus

				if (Uid == 3)
				{
					armorDesc = "its coarse fur";
				}

				// Cetus

				else if (Uid == 4)
				{
					armorDesc = "its smooth skin";
				}

				// Crab

				else if (Uid == 5)
				{
					armorDesc = "its hard shell";
				}

				// Dragon

				else if (Uid == 6)
				{
					armorDesc = "its hard scales";
				}

				// Roc

				else if (Uid == 8)
				{
					armorDesc = "its thick feathers";
				}

				// Rock monster

				else if (Uid == 14)
				{
					armorDesc = "its stony skin";
				}
			}

			return armorDesc;
		}
	}
}
