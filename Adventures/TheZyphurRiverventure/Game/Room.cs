
// Room.cs

// Copyright (c) 2014+ by Michael Penner.  All rights reserved.

using System;
using System.Text;
using Eamon;
using Eamon.Framework;
using Eamon.Game.Attributes;
using Eamon.Game.Extensions;
using static TheZyphurRiverventure.Game.Plugin.Globals;

namespace TheZyphurRiverventure.Game
{
	[ClassMappings(typeof(IRoom))]
	public class Room : Eamon.Game.Room, Framework.IRoom
	{
		public override string GetObviousExits()
		{
			return IsWaterRoom() ? string.Format("{0}Obvious directions:  ", Environment.NewLine) : base.GetObviousExits();
		}

		public override RetCode BuildPrintedTooDarkToSeeDesc(StringBuilder buf)
		{
			RetCode rc;

			if (buf == null)
			{
				rc = RetCode.InvalidArg;

				// PrintError

				goto Cleanup;
			}

			rc = RetCode.Success;

			buf.SetPrint("It's too dark to see anything.");

		Cleanup:

			return rc;
		}

		public virtual bool IsWaterRoom()
		{
			return Uid >= 2 && Uid <= 20;
		}
	}
}
