
// LookCommand.cs

// Copyright (c) 2014+ by Michael Penner.  All rights reserved.

using Eamon.Framework.Primitive.Enums;
using Eamon.Game.Attributes;
using EamonRT.Framework.Commands;
using EamonRT.Framework.States;
using static TheZyphurRiverventure.Game.Plugin.Globals;

namespace TheZyphurRiverventure.Game.Commands
{
	[ClassMappings]
	public class LookCommand : EamonRT.Game.Commands.LookCommand, ILookCommand
	{
		public override void ExecuteForPlayer()
		{
			ActorRoom.Seen = false;

			if (gGameState.GetNBTL(Friendliness.Enemy) <= 0)
			{
				// Black Warrior's lair

				if (ActorRoom.Uid == 48 && ActorRoom.GetDir(Direction.East) == 0)
				{
					gOut.Print("You see a hidden passage to the east!");

					ActorRoom.SetDir(Direction.East, 60);
				}
			}

			if (NextState == null)
			{
				NextState = gEngine.CreateInstance<IMonsterStartState>();
			}
		}
	}
}
