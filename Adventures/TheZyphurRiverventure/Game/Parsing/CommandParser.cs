
// CommandParser.cs

// Copyright (c) 2014+ by Michael Penner.  All rights reserved.

using System;
using Eamon.Game.Attributes;
using EamonRT.Framework.Parsing;
using EamonRT.Framework.States;
using static TheZyphurRiverventure.Game.Plugin.Globals;

namespace TheZyphurRiverventure.Game.Parsing
{
	[ClassMappings]
	public class CommandParser : EamonRT.Game.Parsing.CommandParser, ICommandParser
	{
		public override void FinishParsingGoCommand()
		{
			ParseName();

			if (ObjData.Name.IndexOf("room", StringComparison.OrdinalIgnoreCase) >= 0 || ObjData.Name.IndexOf("area", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				gOut.Print("Just walk into the {0}.", ObjData.Name.IndexOf("room", StringComparison.OrdinalIgnoreCase) >= 0 ? "room" : "area");

				NextState = gEngine.CreateInstance<IMonsterStartState>();
			}
			else
			{
				ObjData.RecordWhereClauseList = GetRecordWhereClauseListGoCommand();

				ObjData.RecordNotFoundFunc = NextCommand.PrintNothingHereByThatName;

				ResolveRecord(false);
			}
		}
	}
}
