
// IGameState.cs

// Copyright (c) 2014+ by Michael Penner.  All rights reserved.

using static TheZyphurRiverventure.Game.Plugin.Globals;

namespace TheZyphurRiverventure.Framework
{
	/// <inheritdoc />
	public interface IGameState : Eamon.Framework.IGameState
	{
		long BT { get; set; }
	}
}
