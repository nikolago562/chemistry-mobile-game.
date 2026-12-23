using System;
using UnityEngine;
#if UNITY_ANDROID || UNITY_IOS
using Unity.Notifications;
#endif

namespace ChemistryGame
{
    /// <summary>One line on the phone when something has grown, only if the player asked for it (<see cref="SaltGrow.Ring"/> decides when).</summary>
    public static class PhoneAlert
    {
#if UNITY_ANDROID || UNITY_IOS
        private static bool Works
        {
            get
            {
                if (Application.isEditor) return false;
                var args = NotificationCenterArgs.Default;
                args.AndroidChannelId = "growing"; args.AndroidChannelName = "ლაბორატორია"; args.AndroidChannelDescription = "როცა კრისტალი გაიზრდება";
                NotificationCenter.Initialize(args);
                return true;
            }
        }
        /// <summary>The phone's own question; a no there simply means nothing rings.</summary>
        public static void Ask() { if (Works) NotificationCenter.RequestPermission(); }
        private static void Clear() { if (Works) { NotificationCenter.CancelAllScheduledNotifications(); NotificationCenter.CancelAllDeliveredNotifications(); } }
        private static void Set(long at)
        {
            if (Works) NotificationCenter.ScheduleNotification(new Notification { Title = "ჩემი ლაბორატორია", Text = "კრისტალი გაიზარდა! გელოდება." }, new NotificationDateTimeSchedule(DateTimeOffset.FromUnixTimeSeconds(at).LocalDateTime));
        }
#else
        public static void Ask() { }
        private static void Clear() { }
        private static void Set(long at) { }
#endif
        public static void Back(SaltGrow grow) { Clear(); grow.Back(SaltLabRoom.Now); }
        /// <summary>The player leaves: at most one alert waits. Save after this.</summary>
        public static void Leave(SaltGrow grow)
        {
            Back(grow);
            long at = grow.Ring(SaltLabRoom.Now, (int)DateTimeOffset.Now.Offset.TotalSeconds);
            if (at == 0) return;
            Set(at); grow.alertAt = at;
        }
    }
}
