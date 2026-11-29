using System;
using System.Collections.Generic;
using System.Text;

namespace JobApplicationTracker.Helpers
{
	public static class EventRaiser
	{
		public static void Raise<TEventargs>(object sender, EventHandler<TEventargs> eventHandler, TEventargs args)
		{
			if (eventHandler == null) //System.NullReferenceException: 'Object reference not set to an instance of an object.'eventHandler was null.
			{
				Console.WriteLine($"Event has No subscribers");
				return;
			}

			foreach (Delegate subscriber in eventHandler.GetInvocationList())
			{
				try
				{
					((EventHandler<TEventargs>)subscriber)(sender, args);
				}
				catch (Exception ex)
				{
					Console.WriteLine($"Event Subscriber Error: {ex.Message}");
				}
			}
		}
	}
}
