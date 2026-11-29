
// AfterPlayerMoveState.cs

// Copyright (c) 2014+ by Michael Penner.  All rights reserved.

using System.Diagnostics;
using Eamon.Game.Attributes;
using EamonRT.Framework.Commands;
using EamonRT.Framework.Primitive.Enums;
using EamonRT.Framework.States;
using static TheZyphurRiverventure.Game.Plugin.Globals;

namespace TheZyphurRiverventure.Game.States
{
	[ClassMappings]
	public class AfterPlayerMoveState : EamonRT.Game.States.AfterPlayerMoveState, IAfterPlayerMoveState
	{
		public override void ProcessEvents(EventType eventType)
		{
			base.ProcessEvents(eventType);

			if (eventType == EventType.AfterExtinguishLightSourceCheck)
			{
				// Boat logic

				if (gGameState.BT == 1 && !(gEngine.LastCommand is IRestoreCommand))		// TODO: refactor ???
				{
					var oldRoom = gRDB[gGameState.R3] as Framework.IRoom;

					var boatArtifact = gADB[22];

					Debug.Assert(boatArtifact != null);

					if (oldRoom != null && gCharRoom != null)
					{
						if (oldRoom.IsWaterRoom() || gCharRoom.IsWaterRoom())
						{
							boatArtifact.SetInRoom(gCharRoom);
						}

						if (!gCharRoom.IsWaterRoom())
						{
							gGameState.BT = 0;
						}
					}
				}
			}
		}
	}
}
