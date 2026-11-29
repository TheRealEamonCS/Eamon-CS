
// MagicComponent.cs

// Copyright (c) 2014+ by Michael Penner.  All rights reserved.

using System;
using System.Diagnostics;
using Eamon.Framework;
using Eamon.Framework.Primitive.Enums;
using Eamon.Game.Attributes;
using Eamon.Game.Extensions;
using Eamon.Game.Utilities;
using EamonRT.Framework.Commands;
using EamonRT.Framework.Components;
using EamonRT.Framework.Primitive.Enums;
using EamonRT.Framework.States;
using static TheZyphurRiverventure.Game.Plugin.Globals;

namespace TheZyphurRiverventure.Game.Components
{
	[ClassMappings]
	public class MagicComponent : EamonRT.Game.Components.MagicComponent, IMagicComponent
	{
		public override void AttackDobj()
		{
			if (ShouldShowBlastSpellAttack())
			{
				PrintZapDirectHit();

				// Rock monster

				if (DobjMonster?.Uid == 14)
				{
					gOut.Print("Chips fly from the rock...");
				}
			}
			else
			{
				OmitFinalNewLine = true;
			}

			RedirectCommand = gEngine.CreateInstance<IAttackCommand>(x =>
			{
				x.BlastSpell = true;
			});

			CopyCommandDataFunc(RedirectCommand);

			SetNextStateFunc(RedirectCommand);

			MagicState = MagicState.EndMagic;
		}

		public override void CheckAfterCastPower()
		{
			Func<IArtifact, bool> findDeadBodiesFunc = a => a.Uid >= 23 && a.Uid <= 37 && (a.IsCarriedByMonster(ActorMonster) || a.IsInRoom(ActorRoom));

			var artifactList = gEngine.GetArtifactList(findDeadBodiesFunc);

			do
			{
				PowerEventRoll = gEngine.RollDice(1, 6, 0);
			}
			while (PowerEventRoll == 1 && artifactList.Count <= 0);

			var rl = gEngine.RollDice(1, 100, 0);

			switch (PowerEventRoll)
			{
				case 1:

					gEngine.ResurrectDeadBodies(ActorRoom, findDeadBodiesFunc);

					break;

				case 2:

					var processed = false;

					artifactList = ActorMonster.GetCarriedList();

					foreach (var artifact in artifactList)
					{
						if (rl > 80)
						{
							gOut.Print("{0} disappear{1}!", artifact.GetTheName(true), artifact.EvalPlural("s", ""));

							gOut.EnableOutput = false;

							var dropCommand = gEngine.CreateInstance<IDropCommand>(x =>
							{
								x.ActorMonster = ActorMonster;

								x.ActorRoom = ActorRoom;

								x.Dobj = artifact;
							});

							dropCommand.Execute();

							gOut.EnableOutput = true;

							artifact.SetInLimbo();

							processed = true;

							break;
						}

						rl = gEngine.RollDice(1, 100, 0);
					}

					if (!processed)
					{
						for (var i = 0; i < gGameState.ImportedArtUids.Count; i++)
						{
							var artifact = gADB[gGameState.ImportedArtUids[i]];

							Debug.Assert(artifact != null);

							if ((artifact.IsCarriedByMonster(ActorMonster) || artifact.IsInRoom(ActorRoom)) && artifact.GeneralWeapon != null)
							{
								if (rl > 50)
								{
									gOut.Print("{0} complexity goes down!", artifact.GetTheName(true).AddPossessiveSuffix());

									var dec = gEngine.RollDice(1, 5, 4);

									artifact.GeneralWeapon.Field1 -= dec;

									if (artifact.GeneralWeapon.Field1 < gEngine.MinWeaponComplexity)
									{
										artifact.GeneralWeapon.Field1 = gEngine.MinWeaponComplexity;
									}

									processed = true;

									break;
								}

								rl = gEngine.RollDice(1, 100, 0);
							}
						}
					}

					if (!processed)
					{
						var weaponValues = EnumUtil.GetValues<Weapon>();

						foreach (var wv in weaponValues)
						{
							var weapon = gEngine.GetWeapon(wv);

							Debug.Assert(weapon != null);

							if (rl > 50)
							{
								gOut.Print("Your {0} ability went down!", weapon.Name);

								var dec = gEngine.RollDice(1, 5, 4);

								gCharacter.ModWeaponAbility(wv, -dec);

								if (gCharacter.GetWeaponAbility(wv) < weapon.MinValue)
								{
									gCharacter.SetWeaponAbility(wv, weapon.MinValue);
								}

								processed = true;

								break;
							}

							rl = gEngine.RollDice(1, 100, 0);
						}
					}

					if (!processed)
					{
						gOut.Print("A large flame erupts from nowhere, which burns you badly.");

						var combatComponent = gEngine.CreateInstance<ICombatComponent>(x =>
						{
							x.SetNextStateFunc = SetNextStateFunc;

							x.ActorRoom = ActorRoom;

							x.Dobj = ActorMonster;

							x.OmitArmor = true;
						});

						combatComponent.ExecuteCalculateDamage(1, 6);
					}

					break;

				case 3:

					if (rl > 90)
					{
						gOut.Print("You have been healed!");

						ActorMonster.DmgTaken = 0;
					}
					else
					{
						rl = gEngine.RollDice(1, 100, 0);

						if (rl > 50)
						{
							gOut.Print("You have been teleported somewhere!");

							var newRoomUid = 0L;

							do
							{
								newRoomUid = gEngine.RollDice(1, 83, 0);
							}
							while (newRoomUid == 16 || newRoomUid == ActorRoom.Uid);

							var newRoom = gRDB[newRoomUid];

							Debug.Assert(newRoom != null);

							gGameState.R2 = newRoomUid;

							var monsterList = gEngine.GetMonsterList(m => !m.IsCharacterMonster() && m.Seen && m.Location == ActorRoom.Uid && m.Reaction == Friendliness.Friend);

							foreach (var monster in monsterList)
							{
								monster.SetInRoom(newRoom);
							}

							SetNextStateFunc(gEngine.CreateInstance<IAfterPlayerMoveState>(x =>
							{
								x.MoveMonsters = false;
							}));

							// Reveal secret door if in Black Warrior's lair

							if (newRoomUid >= 60 && newRoomUid <= 66)
							{
								var secretDoorRoom = gRDB[48];

								Debug.Assert(secretDoorRoom != null);

								secretDoorRoom.SetDir(Direction.East, 60);
							}
						}
						else
						{
							gOut.Print("You are {0} by a strong gust of wind.", !ActorRoom.Cast<Framework.IRoom>().IsWaterRoom() || gGameState.BT == 1 ? "knocked to the ground" : "battered");

							var combatComponent = gEngine.CreateInstance<ICombatComponent>(x =>
							{
								x.SetNextStateFunc = SetNextStateFunc;

								x.ActorRoom = ActorRoom;

								x.Dobj = ActorMonster;

								x.OmitArmor = true;
							});

							combatComponent.ExecuteCalculateDamage(1, 5);
						}
					}

					break;

				case 4:

					if (rl > 30 && gGameState.BT == 1)
					{
						var boatArtifact = gADB[22];

						Debug.Assert(boatArtifact != null);

						gOut.Print("The boat disappears from beneath you!");

						boatArtifact.SetInLimbo();

						gGameState.BT = 0;
					}
					else
					{
						rl = gEngine.RollDice(1, 100, 0);

						if (rl > 80 && ActorRoom.Cast<Framework.IRoom>().IsWaterRoom())
						{
							gOut.Print("A large wave rises from the water and drowns you.");

							gGameState.Die = 1;

							SetNextStateFunc(gEngine.CreateInstance<IPlayerDeadState>(x =>
							{
								x.PrintLineSep = true;
							}));
						}
						else
						{
							gOut.Print("You feel a small gust of wind hit your face, but nothing else.");
						}
					}

					break;

				case 5:

					if (rl > 80)
					{
						gOut.Print("All your weapon abilities went up!");

						var weaponValues = EnumUtil.GetValues<Weapon>();

						foreach (var wv in weaponValues)
						{
							var weapon = gEngine.GetWeapon(wv);

							Debug.Assert(weapon != null);

							var inc = gEngine.RollDice(1, 5, 0);

							gCharacter.ModWeaponAbility(wv, inc);

							if (gCharacter.GetWeaponAbility(wv) > weapon.MaxValue)
							{
								gCharacter.SetWeaponAbility(wv, weapon.MaxValue);
							}
						}
					}
					else
					{
						gOut.Print("A flash of light appears in the distance but nothing happens.");
					}

					break;

				default:

					if (rl > 90)
					{
						gOut.Print("You just forgot all of your spells!");

						var spellValues = EnumUtil.GetValues<Spell>();

						foreach (var sv in spellValues)
						{
							gCharacter.SetSpellAbility(sv, 0);

							gGameState.SetSa(sv, 0);
						}
					}
					else
					{
						gOut.Print("A puff of smoke rises from nowhere.");
					}

					break;
			}

			MagicState = MagicState.EndMagic;
		}
	}
}
