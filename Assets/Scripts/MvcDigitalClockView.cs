using System;
using UnityEngine;

using TMPro;

namespace MVC
{
    /// <summary>
    /// View class to display a digital clock - implements ClockView, which is a MonoBehaviour.
    /// </summary>
    public class MvcDigitalClockView : MvcClockView
    {
        /// <summary>
        /// Reference to our MVC Clock Model which provides events that we can listen for.
        /// </summary>
        [SerializeField] private MvcClockModel _clockModel;

        /// <summary>
        /// Time and date displays as text.
        /// </summary>
        [SerializeField] private TextMeshProUGUI _clockTimeDisplay;
        [SerializeField] private TextMeshProUGUI _clockDateDisplay;

        /// <summary>
        /// Unity Start hook.
        /// </summary>
        private void Start()
        {
            if (!_clockModel)
            {
                Debug.LogWarning("Clock model needs to be set to listen for updates!");
                return;
            }

            // Listen to our clock model's event for updates
            _clockModel.ClockWasUpdated += UpdateClockDetails;
        }

        // NOTE: We do not use Unity's `Update` hook in MVC - instead, the Model sends an event to update this View!

        /// <summary>
        /// Unity OnDestroy hook.
        /// </summary>
        private void OnDestroy()
        {
            // Unbind the listener when this view gets destroyed
            _clockModel.ClockWasUpdated -= UpdateClockDetails;
        }

        /// <summary>
        /// Overriden version of the DisplayClock method suitable for a digital clock view.
        /// </summary>
        protected override void UpdateClockDetails(DateTime dt)
        {
            // Note: In the MVC version we don't pull the time from the clock model via the controller - instead we
            // hold a reference to the clock model which invokes an invent that we listen for.

            _clockTimeDisplay.text = $"{dt.Hour.ToString("D2")}:{dt.Minute.ToString("D2")}:{dt.Second.ToString("D2")}";
            _clockDateDisplay.text = $"{dt.Day.ToString("D2")}/{dt.Month.ToString("D2")}/{dt.Year.ToString("D4")}";
        }
    }
}