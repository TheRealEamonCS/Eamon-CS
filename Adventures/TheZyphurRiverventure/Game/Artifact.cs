
// Artifact.cs

// Copyright (c) 2014+ by Michael Penner.  All rights reserved.

using Eamon.Framework;
using Eamon.Game.Attributes;
using static TheZyphurRiverventure.Game.Plugin.Globals;

namespace TheZyphurRiverventure.Game
{
	[ClassMappings]
	public class Artifact : Eamon.Game.Artifact, IArtifact
	{
		public override long Location 
		{
			get
			{
				return base.Location;
			}

			set
			{
				base.Location = value;

				if (gEngine.EnableMutateProperties)
				{
					switch (Uid)
					{
						case 1:		// Bronze sword

							GeneralWeapon.Field4 = IsCarriedByMonsterUid(1) ? 9 : 6;

							break;

						case 2:		// Spear

							GeneralWeapon.Field4 = IsCarriedByMonsterUid(2) ? 5 : 4;

							break;

						case 3:		// Axe

							GeneralWeapon.Field4 = IsCarriedByMonsterUid(7) ? 5 : 3;

							break;

						case 4:		// Dagger

							GeneralWeapon.Field4 = IsCarriedByMonsterUid(9) ? 5 : 4;

							break;

						case 5:		// Sword

							if (IsCarriedByMonsterUid(11))
							{
								GeneralWeapon.Field3 = 2;

								GeneralWeapon.Field4 = 5;
							}
							else
							{
								GeneralWeapon.Field3 = 1;

								GeneralWeapon.Field4 = 6;
							}

							break;

						case 6:		// Ball and chain

							GeneralWeapon.Field4 = IsCarriedByMonsterUid(12) ? 4 : 3;

							break;
					}
				}
			}
		}

		public override bool ShouldShowContentsWhenOpened()
		{
			// Oak chest / Leather bag

			return Uid != 12 && Uid != 19 ? base.ShouldShowContentsWhenOpened() : false;
		}
	}
}
