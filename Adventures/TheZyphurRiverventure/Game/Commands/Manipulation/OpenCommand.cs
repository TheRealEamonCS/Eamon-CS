
// OpenCommand.cs

// Copyright (c) 2014+ by Michael Penner.  All rights reserved.

using System.Diagnostics;
using Eamon.Game.Attributes;
using EamonRT.Framework.Commands;
using EamonRT.Framework.Primitive.Enums;
using static TheZyphurRiverventure.Game.Plugin.Globals;

namespace TheZyphurRiverventure.Game.Commands
{
	[ClassMappings]
	public class OpenCommand : EamonRT.Game.Commands.OpenCommand, IOpenCommand
	{
		public override void ProcessEvents(EventType eventType)
		{
			base.ProcessEvents(eventType);

			if (eventType == EventType.AfterOpenArtifact)
			{
				// Oak chest

				if (DobjArtifact.Uid == 12)
				{
					var ancientGoldCoinsArtifact = gADB[13];

					Debug.Assert(ancientGoldCoinsArtifact != null);

					gOut.Print("You see a bag of gold coins in the chest.");

					ancientGoldCoinsArtifact.SetInRoom(ActorRoom);
				}

				// Leather bag

				else if (DobjArtifact.Uid == 19)
				{
					var rubyNecklaceArtifact = gADB[20];

					Debug.Assert(rubyNecklaceArtifact != null);

					gOut.Print("You found a necklace in the bag.");

					rubyNecklaceArtifact.SetInRoom(ActorRoom);
				}
			}
		}

		public OpenCommand()
		{
			IsPlayerEnabled = true;
		}
	}
}
