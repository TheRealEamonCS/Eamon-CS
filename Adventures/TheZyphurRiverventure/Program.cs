
// Program.cs

// Copyright (c) 2014+ by Michael Penner.  All rights reserved.

/*
 1  REM     EAMON ADVENTURE #4
 2  REM -> ZYPHUR RIVERVENTURE <-
 3  REM 
 4  REM     BY JIM JACOBSON
 5  REM 
 8  REM 
*/

using Eamon.Framework.Portability;

namespace TheZyphurRiverventure
{
	public class Program : EamonRT.Program, IProgram
	{
		public Program()
		{
			ProgramName = "TheZyphurRiverventure";

			EngineType = typeof(Game.Plugin.Engine);
		}
	}
}
