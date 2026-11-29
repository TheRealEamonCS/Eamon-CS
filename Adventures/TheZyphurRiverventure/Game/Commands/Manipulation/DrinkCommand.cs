
// DrinkCommand.cs

// Copyright (c) 2014+ by Michael Penner.  All rights reserved.

using System.Diagnostics;
using Eamon.Framework.Primitive.Enums;
using Eamon.Game.Attributes;
using Eamon.Game.Extensions;
using EamonRT.Framework.Commands;
using EamonRT.Framework.Primitive.Enums;
using EamonRT.Framework.States;
using static TheZyphurRiverventure.Game.Plugin.Globals;

namespace TheZyphurRiverventure.Game.Commands
{
	[ClassMappings]
	public class DrinkCommand : EamonRT.Game.Commands.DrinkCommand, IDrinkCommand
	{
		public override void ProcessEvents(EventType eventType)
		{
			base.ProcessEvents(eventType);

			if (eventType == EventType.AfterDrinkArtifact)
			{
				var artUid = DobjArtifact.Uid;

				// Blue bottle / Red bottle / Clear bottle / Green bottle

				if (artUid == 8 || artUid == 9 || artUid == 10 || artUid == 38)
				{
					var stat = gEngine.GetStat(artUid == 8 ? Stat.Hardiness : artUid == 9 ? Stat.Agility : artUid == 10 ? Stat.Charisma : Stat.Intellect);

					Debug.Assert(stat != null);

					var sn = gEngine.RollDice(1, 5, -3);   // -2..+2 uniform

					if (sn != 0)
					{
						gOut.Print("You feel your {0} {1}", stat.Name, sn > 0 ? "growing!" : "fading.");

						// Blue bottle

						if (artUid == 8)
						{
							ActorMonster.Hardiness += sn;

							ActorMonster.Hardiness = ActorMonster.Hardiness.Clamp(stat.MinValue, stat.MaxValue);

							if (ActorMonster.IsDead())
							{
								gOut.Print("You succumb to your injuries.");

								gGameState.Die = 1;

								NextState = gEngine.CreateInstance<IPlayerDeadState>(x =>
								{
									x.PrintLineSep = true;
								});

								GotoCleanup = true;
							}
						}

						// Red bottle

						else if (artUid == 9)
						{
							if (gGameState.Speed > 0)
							{
								ActorMonster.Agility /= 2;
							}

							ActorMonster.Agility += sn;

							ActorMonster.Agility = ActorMonster.Agility.Clamp(stat.MinValue, stat.MaxValue);

							if (gGameState.Speed > 0)
							{
								ActorMonster.Agility *= 2;
							}
						}

						// Clear bottle

						else if (artUid == 10)
						{
							var charisma = gCharacter.GetStat(Stat.Charisma);

							charisma += sn;

							charisma = charisma.Clamp(stat.MinValue, stat.MaxValue);

							gCharacter.SetStat(Stat.Charisma, charisma);
						}

						// Green bottle

						else
						{
							var intellect = gCharacter.GetStat(Stat.Intellect);

							intellect += sn;

							intellect = intellect.Clamp(stat.MinValue, stat.MaxValue);

							gCharacter.SetStat(Stat.Intellect, intellect);
						}
					}
					else
					{
						PrintNothingHappens();
					}
				}
			}
		}

		public DrinkCommand()
		{
			IsPlayerEnabled = true;
		}
	}
}
