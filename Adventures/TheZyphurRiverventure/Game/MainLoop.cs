
// MainLoop.cs

// Copyright (c) 2014+ by Michael Penner.  All rights reserved.

using System;
using System.Diagnostics;
using System.Text;
using Eamon;
using Eamon.Framework.Primitive.Enums;
using Eamon.Game.Attributes;
using EamonRT.Framework;
using static TheZyphurRiverventure.Game.Plugin.Globals;

namespace TheZyphurRiverventure.Game
{
	[ClassMappings]
	public class MainLoop : EamonRT.Game.MainLoop, IMainLoop
	{
		public override void Shutdown()
		{
			base.Shutdown();

			// Reward for rescue of Professor Axom

			var professorAxomMonster = gMDB[9];

			Debug.Assert(professorAxomMonster != null);

			if (professorAxomMonster.Location == gGameState.Ro && professorAxomMonster.Reaction > Friendliness.Enemy)
			{
				var reward = gEngine.RollDice(1, 500, 99);	// 100..599			/* gEngine.RollDice(1, 331, 84);	// 85..415 */

				gCharacter.HeldGold += reward;

				gOut.Print("{0}", gEngine.LineSep);

				gOut.Print("You also receive a reward of {0} gold piece{1} for the safe return of Professor Axom.", reward, reward != 1 ? "s" : "");

				gEngine.In.KeyPress(gEngine.Buf);
			}
		}

		public override void Execute()
		{
			RetCode rc;

			var buf = new StringBuilder(gEngine.BufSize);

			while (true)
			{
				gOut.Print("{0}", gEngine.LineSep);

				var boatPrice = gEngine.RollDice(1, 300, 199);		// 200..499 			/* gEngine.RollDice(1, 201, 149);	// 150..350 */

				if (gDatabase.GetFilesetCount() > 0 && boatPrice > gCharacter.HeldGold)
				{
					boatPrice = gCharacter.HeldGold;
				}

				gOut.Print("As you approach the dock, an old man stops you and says, \"If ye wants a boat, ye'll have to pay. I want {0} gold pieces for me boat.\"", boatPrice);

				gOut.Print("{0}", gEngine.LineSep);

				gOut.Write("{0}Do you give him the money (Y/N): ", Environment.NewLine);

				buf.Clear();

				rc = gEngine.In.ReadField(buf, gEngine.BufSize02, null, ' ', '\0', false, null, gEngine.ModifyCharToUpper, gEngine.IsCharYOrN, null);

				Debug.Assert(gEngine.IsSuccess(rc));

				gOut.Print("{0}", gEngine.LineSep);

				if (buf.Length > 0 && buf[0] == 'Y')
				{
					if (gCharacter.HeldGold >= boatPrice)
					{
						gCharacter.HeldGold -= boatPrice;

						gOut.Print("The old man says, \"Thank ye, and may the lords bless you.\"");
					}
					else
					{
						gOut.Print("He says, \"Hey, you trying to cheat me? You don't have that much.\"");

						GoBackToMainHall(buf);

						goto Cleanup;
					}
				}
				else
				{
					GoBackToMainHall(buf);

					goto Cleanup;
				}

				var rl = gEngine.RollDice(1, 100, 0);

				if (rl > 2)
				{
					gEngine.In.KeyPress(buf);

					break;
				}

				gOut.Print("As the old man leaves, you see the boat sink before your eyes. You'll have to buy another boat...");

				gEngine.In.KeyPress(buf);
			}

			base.Execute();

		Cleanup:

			;
		}

		public virtual void GoBackToMainHall(StringBuilder buf)
		{
			Debug.Assert(buf != null);

			gOut.Print("Okay, then you must go back to the Main Hall.");

			gEngine.In.KeyPress(buf);

			gEngine.ExitType = ExitType.FinishAdventure;

			gEngine.MainLoop.ShouldShutdown = true;
		}
	}
}
