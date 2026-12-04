using System;
using Beamable.Server;

namespace Beamable.RealmMicroService
{
	public partial class RealmMicroService : Microservice
	{
		
		/*
		[Callable] > publicly accessible, no authentication required
		[ClientCallable] > require authentication
		[AdminOnlyCallable] > only Beamable admins/developers can call it
		*/
		[ClientCallable]
		public EventStyleResponse GetEventStyle()
		{
			return new EventStyleResponse
			{
				Style = "Normal",
				AllowDownloadStyle = "Normal"
			};
		}

		[ClientCallable]
		public int Add(int a, int b)
		{
			return a + b;
		}
	}

	[Serializable]
	public class EventStyleResponse
	{
		public string Style;
		public string AllowDownloadStyle;
	}
}
