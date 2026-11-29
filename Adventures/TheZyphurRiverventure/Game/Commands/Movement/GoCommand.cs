
// GoCommand.cs

// Copyright (c) 2014+ by Michael Penner.  All rights reserved.

using System.Diagnostics;
using Eamon.Game.Attributes;
using EamonRT.Framework.Commands;
using EamonRT.Framework.States;
using static TheZyphurRiverventure.Game.Plugin.Globals;

namespace TheZyphurRiverventure.Game.Commands
{
	[ClassMappings]
	public class GoCommand : EamonRT.Game.Commands.GoCommand, IGoCommand
	{
		public override void ExecuteForPlayer()
		{
			Debug.Assert(DobjArtifact != null);

			// Boat

			if (DobjArtifact.Uid == 22)
			{
				gOut.Print("Okay.");

				gGameState.BT = 1;

				NextState = gEngine.CreateInstance<IMonsterStartState>();
			}
			else
			{
				base.ExecuteForPlayer();
			}
		}

		public GoCommand()
		{
			IsPlayerEnabled = true;
		}
	}
}
