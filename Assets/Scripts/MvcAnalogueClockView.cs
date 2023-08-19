using System;

using UnityEngine;

namespace MVC
{
    /// <summary>
    /// View class to display an analogue clock - implements ClockView, which is a MonoBehaviour.
    /// </summary>
    public class MvcAnalogueClockView : MvcClockView
    {
        /// <summary>
        /// Reference to our MVC clock model.
        /// </summary>
        [SerializeField] private MvcClockModel _clockModel;

        /// <summary>
        /// Hour, Minute and Second hands for the analogue clock.
        /// </summary>
        [SerializeField] private GameObject _hourHand;
        [SerializeField] private GameObject _minuteHand;
        [SerializeField] private GameObject _secondHand;

        /// <summary>
        /// Unity Start hook.
        /// </summary>
        private void Start()
        {
            if (!_clockModel)
            {
                Debug.LogWarning("MvcAnalogueClockView doesn't have the clock model set!");
                return;
            }

            // Listen to our clock model's event for updates
            _clockModel.ClockWasUpdated += UpdateClockDetails;
        }

        /// <summary>
        /// Unity OnDestroy hook.
        /// </summary>
        private void OnDestroy()
        {
            // Unbind the listener when this view gets destroyed
            _clockModel.ClockWasUpdated -= UpdateClockDetails;
        }

        // NOTE: We do not use Unity's `Update` hook in MVC - instead, the Model sends an event to update this View!

        /// <summary>
        /// Overriden version of the DisplayClock method suitable for a analogue clock view.
        /// </summary>
        protected override void UpdateClockDetails(DateTime dt)
        {
            // Note: In the MVC version we don't pull the time from the clock model via the controller - instead we
            // hold a reference to the clock model which invokes an invent that we listen for.

            // Work out the angle we need to rotate the hour hand..
            float hour = dt.Hour;
            if (hour > 12.0f) { hour -= 12.0f; }
            float minuteAddition = (dt.Minute / 60f / 12f);
            float hourPercentage = (hour / 12f) + minuteAddition;
            var hourDegs = hourPercentage * 360f;

            // ..minute hand..
            float minutePercentage = dt.Minute / 60f;
            float minuteDegs = minutePercentage * 360f;
            
            // ..and second hand.
            float secondPercentage = dt.Second / 60f;
            float secondDegs = secondPercentage * 360f;
            
            // Set the rotations we've calculated on the respective clock hands.
            _hourHand.transform.rotation   = Quaternion.AngleAxis(hourDegs,   Vector3.back);
            _minuteHand.transform.rotation = Quaternion.AngleAxis(minuteDegs, Vector3.back);
            _secondHand.transform.rotation = Quaternion.AngleAxis(secondDegs, Vector3.back);
        }
    }
}