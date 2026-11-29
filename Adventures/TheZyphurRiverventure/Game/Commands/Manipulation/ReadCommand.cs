
// ReadCommand.cs

// Copyright (c) 2014+ by Michael Penner.  All rights reserved.

using System.Diagnostics;
using Eamon.Game.Attributes;
using EamonRT.Framework.Commands;
using EamonRT.Framework.States;
using static TheZyphurRiverventure.Game.Plugin.Globals;

namespace TheZyphurRiverventure.Game.Commands
{
	[ClassMappings]
	public class ReadCommand : EamonRT.Game.Commands.ReadCommand, IReadCommand
	{
		public virtual string[] BottleColors { get; set; }

		public virtual string[] BottleStats { get; set; }

		public override void ExecuteForPlayer()
		{
			Debug.Assert(DobjArtifact != null);

			var artUid = DobjArtifact.Uid;

			// Blue bottle / Red bottle / Clear bottle / Green bottle

			if (artUid == 8 || artUid == 9 || artUid == 10 || artUid == 38)
			{
				var idx = artUid <= 10 ? artUid - 8 : 3;

				gOut.Print("The label on the {0} bottle reads: {1}.", BottleColors[idx], BottleStats[idx]);

				NextState = gEngine.CreateInstance<IMonsterStartState>();
			}
			else
			{
				base.ExecuteForPlayer();
			}
		}

		public ReadCommand()
		{
			IsPlayerEnabled = true;

			BottleColors = new string[] { "blue", "red", "clear", "green" };

			BottleStats = new string[] { "HARDINESS", "AGILITY", "CHARISMA", "INTELLECT" };
		}
	}
}
