
// CombatComponent.cs

// Copyright (c) 2014+ by Michael Penner.  All rights reserved.

using Eamon.Framework.Primitive.Enums;
using Eamon.Game.Attributes;
using EamonRT.Framework.Components;
using EamonRT.Framework.Primitive.Enums;
using static TheZyphurRiverventure.Game.Plugin.Globals;

namespace TheZyphurRiverventure.Game.Components
{
	[ClassMappings]
	public class CombatComponent : EamonRT.Game.Components.CombatComponent, ICombatComponent
	{
		public override void AttackHit()
		{
			// Rock monster

			if (DobjMonster?.Uid == 14)
			{
				PrintStarPlus(DobjMonster);

				if (_rl >= 5)
				{
					PrintHit();
				}
				else
				{
					PrintCriticalHit();
				}

				// Weapons break

				if (ActorWeapon != null && ActorWeapon.GeneralWeapon.Field2 != (long)Weapon.Bow && !gGameState.InteractiveFiction)
				{
					AttackFumbleWeaponBroken();

					if (GotoCleanup)
					{
						goto Cleanup;
					}

					AttackFumbleBrokenWeaponHitsUser();

					if (GotoCleanup)
					{
						goto Cleanup;
					}
				}

				// Attack ineffective

				else
				{
					_d2 = 0;

					CombatState = CombatState.CheckArmor;
				}
			}
			else
			{
				base.AttackHit();
			}

		Cleanup:

			;
		}
	}
}
