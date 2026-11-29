
// GetCommand.cs

// Copyright (c) 2014+ by Michael Penner.  All rights reserved.

using System;
using System.Diagnostics;
using Eamon.Framework;
using Eamon.Framework.Primitive.Classes;
using Eamon.Game.Attributes;
using EamonRT.Framework.Commands;
using static TheZyphurRiverventure.Game.Plugin.Globals;

namespace TheZyphurRiverventure.Game.Commands
{
	[ClassMappings]
	public class GetCommand : EamonRT.Game.Commands.GetCommand, IGetCommand
	{
		public override void ProcessArtifact(IArtifact artifact, IArtifactCategory ac, ref bool nlFlag)
		{
			Debug.Assert(artifact != null);

			Debug.Assert(ac != null);

			// Odd-shaped stone (jewel)

			if (artifact.Uid == 7)
			{
				var rockMonsterMonster = gMDB[14];

				Debug.Assert(rockMonsterMonster != null);

				ProcessAction(100, () => gOut.Print("As you reach for the jewel, the rock comes alive and attacks you!"), ref nlFlag);

				artifact.SetInLimbo();

				rockMonsterMonster.SetInRoom(ActorRoom);
			}

			// Shemlock

			else if (artifact.Uid == 17)
			{
				ProcessAction(101, () => gOut.Print("As you touch the herb, some of your wounds seem to clear up.{0}{0}The shemlock then vanishes!", Environment.NewLine), ref nlFlag);

				var heal = gEngine.RollDice(1, 7, 1);   // 2..8

				ActorMonster.DmgTaken -= heal;

				if (ActorMonster.DmgTaken < 0)
				{
					ActorMonster.DmgTaken = 0;
				}

				artifact.SetInLimbo();
			}
			else
			{
				base.ProcessArtifact(artifact, ac, ref nlFlag);
			}
		}
	}
}
