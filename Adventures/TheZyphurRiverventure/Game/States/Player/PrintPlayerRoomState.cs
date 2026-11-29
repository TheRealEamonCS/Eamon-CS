
// PrintPlayerRoomState.cs

// Copyright (c) 2014+ by Michael Penner.  All rights reserved.

using System.Diagnostics;
using Eamon.Game.Attributes;
using EamonRT.Framework.Primitive.Enums;
using EamonRT.Framework.States;
using static TheZyphurRiverventure.Game.Plugin.Globals;

namespace TheZyphurRiverventure.Game.States
{
	[ClassMappings]
	public class PrintPlayerRoomState : EamonRT.Game.States.PrintPlayerRoomState, IPrintPlayerRoomState
	{
		public override void ProcessEvents(EventType eventType)
		{
			base.ProcessEvents(eventType);

			if (eventType == EventType.BeforePrintPlayerRoom)
			{
				var rockMonsterMonster = gMDB[14];

				Debug.Assert(rockMonsterMonster != null);

				// Ensure rock monster in Room 58

				if (!rockMonsterMonster.IsInLimbo() && !rockMonsterMonster.IsInRoomUid(58))
				{
					rockMonsterMonster.SetInRoomUid(58);
				}

				var cetusMonster = gMDB[4];

				Debug.Assert(cetusMonster != null);

				var cetusRoom = (Framework.IRoom)cetusMonster.GetInRoom();

				// Ensure Cetus in water Room

				if (cetusRoom != null && !cetusRoom.IsWaterRoom())
				{
					var roomUid = gEngine.RollDice(1, 19, 1);			// TODO: exclude Room 16 ???

					cetusMonster.SetInRoomUid(roomUid);
				}

				if (gCharRoom != null && gCharRoom.IsWaterRoom() && gGameState.BT == 0)
				{
					var rl = gEngine.RollDice(1, 100, 0);

					if (rl > 90 && gEngine.ShouldPreTurnProcess)
					{
						PrintSwimmingInRiver();

						gOut.Print("Gurgle! You just drowned.");

						gGameState.Die = 1;

						NextState = gEngine.CreateInstance<IPlayerDeadState>(x =>
						{
							x.PrintLineSep = true;
						});

						GotoCleanup = true;

						goto Cleanup;
					}
					else if (gSentenceParser.IsInputExhausted)
					{
						PrintSwimmingInRiver();
					}
				}
			}
			else if (eventType == EventType.AfterPrintPlayerRoom)
			{
				// Waterfall room

				if (gGameState.Ro == 16)
				{
					gOut.Print("Ahhhhhhhhhh!!!! You have fallen over the waterfall and have been killed!!!");

					gGameState.Die = 1;

					NextState = gEngine.CreateInstance<IPlayerDeadState>(x =>
					{
						x.PrintLineSep = true;
					});

					GotoCleanup = true;

					goto Cleanup;
				}

				// In boat message

				if (gGameState.BT == 1 && gSentenceParser.IsInputExhausted)
				{
					gOut.Print("You are in the boat.");
				}
			}

		Cleanup:

			;
		}

		public virtual void PrintSwimmingInRiver()
		{
			gOut.Print("You are swimming in the river.");
		}
	}
}
