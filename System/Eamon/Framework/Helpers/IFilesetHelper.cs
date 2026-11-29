
// IFilesetHelper.cs

// Copyright (c) 2014+ by Michael Penner.  All rights reserved.

using Eamon.Framework.Helpers.Generic;

namespace Eamon.Framework.Helpers
{
	/// <summary></summary>
	public interface IFilesetHelper : IHelper<IFileset>
	{
		/// <summary></summary>
		string Difficulty { get; set; }
	}
}
